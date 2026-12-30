using System;
using System.Collections.Generic;

public class AbilityState
{
	public bool IsActive;

	public int StoredValue;

	public Dictionary<CreatureState, int> StoredCreatures = new Dictionary<CreatureState, int>();

	protected Dictionary<object, int> TrackedCreatureValues = new Dictionary<object, int>();

	public IAbilitySource Source { get; set; }

	public CreatureState Owner { get; set; }

	private bool IsEnhanced => Owner != null && Owner.SourceItem != null && Owner.SourceItem.EnhancePassive;

	// OTOMATİK DÖNÜŞÜM: Artık Val1 istendiğinde Enhance varsa onu, yoksa normali döndürür.
	public int Val1 => ApplyVigor(Source.Val1);
	public int Val2 => ApplyVigor(Source.Val2);
	public int Val3 => ApplyVigor(Source.Val3);
	public int Val4 => ApplyVigor(Source.Val4);

	private int ApplyVigor(int value)
	{
		if (Source is PassiveSkillAbilitySource && Owner != null && Owner.StatusEffects.Exists((StatusState status) => status is Vigor))
		{
			return Vigor.EnhanceValue(value);
		}
		return value;
	}

	// EnhanceVal property'leri aynı kalmalı (özel durumlar için)
	public int EnhanceVal1 => Source.EnhanceVal1;
	public int EnhanceVal2 => Source.EnhanceVal2;
	public int EnhanceVal3 => Source.EnhanceVal3;
	public int EnhanceVal4 => Source.EnhanceVal4;

	// ValPct'ler de otomatik güncellenmiş Val property'lerini kullanır
	public float Val1Pct => (float)Val1 / 100f;
	public float Val2Pct => (float)Val2 / 100f;
	public float Val3Pct => (float)Val3 / 100f;
	public float Val4Pct => (float)Val4 / 100f;

	public string ScriptName
	{
		get
		{
			return Source.ScriptName;
		}
	}

	public bool Val1Chance
	{
		get
		{
			return KFFRandom.Percent(Val1);
		}
	}

	public string ValID
	{
		get
		{
			return Source.ValID;
		}
	}

	public static Type GetScriptClass(string ScriptName)
	{
		Type type = Type.GetType(ScriptName);
		if (type == null)
		{
			type = Type.GetType("AbilityState");
		}
		return type;
	}

	public static AbilityState Create(IAbilitySource Source)
	{
		Type scriptClass = GetScriptClass(Source.ScriptName);
		AbilityState abilityState = DetachedSingleton<KFFPoolManager>.Instance.GetObject(scriptClass) as AbilityState;
		abilityState.Init(Source);
		return abilityState;
	}

	private static AbilityState Create(AbilityState Source)
	{
		AbilityState abilityState = Create(Source.Source);
		abilityState.Init(Source);
		return abilityState;
	}

	public static void Destroy(AbilityState State)
	{
		State.Clean();
		DetachedSingleton<KFFPoolManager>.Instance.ReleaseObject(State);
	}

	public void Init(IAbilitySource abilitySource)
	{
		Source = abilitySource;
	}

	public void Init(AbilityState State)
	{
		IsActive = State.IsActive;
		StoredValue = State.StoredValue;
		StoredCreatures = State.StoredCreatures;
		TrackedCreatureValues.Clear();
		foreach (KeyValuePair<object, int> entry in State.TrackedCreatureValues)
		{
			TrackedCreatureValues.Add(entry.Key, entry.Value);
		}
	}

	public void Clean()
	{
		Source = null;
		Owner = null;
		IsActive = false;
		StoredValue = 0;
		StoredCreatures.Clear();
		TrackedCreatureValues.Clear();
	}

	public AbilityState DeepCopy()
	{
		return Create(this);
	}

	protected void ApplyStatus(CreatureState Target,StatusEnum statusName,float varValue,StatusRemovalData removalData = null)
	{
		StatusData data = StatusDataManager.Instance.GetData(statusName.Name());
		if (data != null)
		{
			Target.ApplyStatus(data, varValue, null, this, removalData);
		}
	}

	protected bool WasAppliedBySamePassiveInChain(GameMessage message, CreatureState target)
	{
		for (GameMessage current = message; current != null; current = current.Parent)
		{
			if (current.Creature == target && current.CausedByPassive != null &&
				current.CausedByPassive.GetType() == GetType())
			{
				return true;
			}
		}
		return false;
	}

	protected void ApplyStatusByName(CreatureState target, string statusName, float value)
	{
		if (target == null || value == 0f)
		{
			return;
		}

		StatusData data = StatusDataManager.Instance.GetData(statusName);
		if (data == null)
		{
			UnityEngine.Debug.LogError("Missing status data: " + statusName);
			return;
		}

		target.ApplyStatus(data, value, null, this);
	}

	protected void ApplyTimedStatus(CreatureState target, StatusEnum statusName, float value, int duration)
	{
		ApplyStatus(target, statusName, value);
		StatusData data = StatusDataManager.Instance.GetData(statusName.Name());
		StatusState status = target?.StatusEffects.Find((StatusState effect) => effect.Data == data);
		if (status != null)
		{
			status.Duration = duration;
		}
	}

	protected void ApplyTimedStatusByName(CreatureState target, string statusName, float value, int duration)
	{
		ApplyStatusByName(target, statusName, value);
		StatusData data = StatusDataManager.Instance.GetData(statusName);
		StatusState status = target?.StatusEffects.Find((StatusState effect) => effect.Data == data);
		if (status != null)
		{
			status.Duration = duration;
		}
	}


	protected void CancelStatus(CreatureState Target, StatusEnum statusName)
	{
		Target.CancelStatusEffect(statusName.Name());
	}

	public virtual bool OnEnable()
	{
		return false;
	}

	public virtual void OnDisable()
	{
	}

	public virtual bool ProcessMessage(GameMessage Message)
	{
		return false;
	}

	public virtual bool BeforeAttack(CreatureState attacker, CreatureState target, AttackCause cause)
	{
		return false;
	}

	public virtual int GetCardCostReduction(CardData Card)
	{
		return 0;
	}
}
