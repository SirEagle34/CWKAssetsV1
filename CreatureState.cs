using System;
using System.Collections.Generic;
using System.Linq;
using CodeStage.AntiCheat.ObscuredTypes;
using UnityEngine;

public class CreatureState
{
	private ObscuredInt _MaxHP;

	private ObscuredFloat _STR;

	private ObscuredFloat _DEF;

	private ObscuredFloat _INT;

	private ObscuredFloat _RES;

	private ObscuredFloat _DEX;

	private ObscuredInt _Damage;

	private float[] mBaseStats = new float[6];

	private int mCloneAttackCostBase;

	private bool mHasCloneAttackCostBase;

	public List<CardData> DrawPile = new List<CardData>();

	public List<int> WeightList = new List<int>();

	public List<CardData> DrawQueue = new List<CardData>();

	public List<CardData> DiscardPile = new List<CardData>();

	public int TotalWeight;

	public List<CardData> OverrideDrawPile;

	public List<AbilityState> Abilities = new List<AbilityState>();

	public List<GemState> GemStates = new List<GemState>();

	public List<StatusState> StatusEffects = new List<StatusState>();

	public List<CreatureState> graveyardStates;

	public List<CreatureItem> graveyardItems;

	public CreatureItem SourceItem;

	// Identity survives revival and board copies, but not reuse of a pooled creature.
	internal object PassiveTrackingId { get; private set; }

	internal readonly HashSet<object> ShieldCleanseRegenTriggeredCreatures = new HashSet<object>();

	public bool IsInGraveyard;

	public readonly List<CreatureState> NeighborsAtDeath = new List<CreatureState>();

	public PlayerType Owner01;

	public CreatureItem Data { get; set; }

	public CreaturePassiveData PassiveData { get; set; }

	public CreatureData Data2 { get; set; }

	public PlayerState Owner { get; set; }

	public string BuildPassiveDescriptionString(bool isBattle)
	{
		PassiveSkillAbilitySource passiveSource = null;
		foreach (AbilityState ability in Abilities)
		{
			passiveSource = ability.Source as PassiveSkillAbilitySource;
			if (passiveSource != null)
			{
				break;
			}
		}
		if (passiveSource == null || passiveSource.Data == null)
		{
			return string.Empty;
		}

		string description = passiveSource.Data.BuildDescriptionString(passiveSource.Level);
		if (!isBattle)
		{
			return description;
		}

		return "[" + Color.yellow.ToHexString() + "]" +
			KFFLocalization.Get("!!SKILLLEVEL_X").Replace("<val1>", passiveSource.Level.ToString()) +
			": [FFFFFF]" + description;
	}

	public bool IsClone { get; private set; }

	public LaneState Lane { get; set; }

	public CreatureState Opponent => Lane.Opponent;

	public int MaxHP
	{
		get
		{
			return _MaxHP;
		}
		set
		{
			_MaxHP = Math.Max(0, value);
		}
	}

	public int Damage
	{
		get
		{
			return _Damage;
		}
		set
		{
			_Damage = Math.Max(0, value);
		}
	}

	public int HP => Math.Max(MaxHP - Damage, 0);

	public float HPPct => (float)HP / (float)MaxHP;

	public float STR
	{
		get
		{
			return _STR;
		}
		set
		{
			_STR = Math.Max(0f, value);
		}
	}

	public float DEF
	{
		get
		{
			return _DEF;
		}
		set
		{
			_DEF = Math.Max(0f, value);
		}
	}

	public float INT
	{
		get
		{
			return _INT;
		}
		set
		{
			_INT = Math.Max(0f, value);
		}
	}

	public float RES
	{
		get
		{
			return _RES;
		}
		set
		{
			_RES = Math.Max(0f, value);
		}
	}

	public float DEX
	{
		get
		{
			return _DEX;
		}
		set
		{
			_DEX = Math.Max(0f, value);
		}
	}

	public bool AutoMiss { get; set; }

	public int DrawIndex { get; set; }

	public int DragAttacksThisTurn { get; set; }

	public int AttackCount { get; set; }

	public int DamageDealt { get; set; }

	public int AttackCost
	{
		get
		{
			int num = (mHasCloneAttackCostBase ? mCloneAttackCostBase : ((!DetachedSingleton<CustomAIManager>.Instance.CheckOverrideDragAttackCostForPlayer(Owner.Type)) ? ((int)Data.Form.AttackCost) : DetachedSingleton<CustomAIManager>.Instance.OverrideDragAttackCost));
			int num2 = 0;
			foreach (StatusState statusEffect in StatusEffects)
			{
				if (!statusEffect.IsSuspended)
				{
					num2 += statusEffect.AttackDiscount();
				}
			}
			num2 += ((Data.QuestLoadoutEntryData != null) ? Data.QuestLoadoutEntryData.AttackCostFactor : 0);
			return Mathf.Max(1, num - num2);
		}
	}

	public ObscuredBool IgnoreDEF { get; set; }

	public ObscuredBool BreakDEF { get; set; }

	public ObscuredBool IgnoreRES { get; set; }

	public ObscuredBool BreakRES { get; set; }

	public ObscuredBool HasBravery { get; set; }

	public ObscuredBool HasImmunity { get; set; }

	public ObscuredBool HasMultiImmunity { get; set; }

	public ObscuredBool HasStealth { get; set; }

	public ObscuredBool HasInvisible { get; set; }

	public ObscuredBool IsFrozen { get; set; }

	public ObscuredBool IsMindless { get; set; }

	public ObscuredBool IsParalyzed { get; set; }

	public bool HasArmor
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is InflictStatus) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasSTRCounter
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is StrengthCounter) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasINTCounter
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is MagicCounter) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasTransmogrify
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is Transmogrify) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsBlind
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is Blind && !s.IsSuspended) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsTransfmogrified
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is Transmogrify) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasShield
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is Shield) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsPoisoned
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is Poison && !s.IsSuspended) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsOiled
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is Oiled && !s.IsSuspended) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsPlagued => StatusEffects.Contains((StatusState s) => s is Plague && !s.IsSuspended);

	public bool IsMarked
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is Marked && !s.IsSuspended) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasPinpoint
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is Pinpoint) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasAutoRevive
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is AutoRevive) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasRevenge => StatusEffects.Contains((StatusState m) => m is Revenge);

	public bool HasThorns
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is Thorns) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsBurned
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is Burned && !s.IsSuspended) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasRegen
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is Regen) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasCardBlock
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is CardBlock && !s.IsSuspended) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasSiphon => StatusEffects.Contains((StatusState s) => s is APSiphon);

	public bool HasMagicSpike => StatusEffects.Contains((StatusState s) => s is BurstINT);

	public bool HasBuff
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s.Data.StatusType == StatusType.Buff) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasDebuff
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s.Data.StatusType == StatusType.Debuff) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasCripple => StatusEffects.Contains((StatusState s) => s is Cripple && !s.IsSuspended);

	public bool IsDDImmune => StatusEffects.Contains((StatusState s) => s is DirectDamageImmune);

	public bool IsPoisonImmune => StatusEffects.Contains((StatusState s) => s is PoisonImmune);

	public bool AtFullHealth => HP >= MaxHP;

	public bool HasAdrenaline
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is Adrenaline) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsBurnImmune => StatusEffects.Contains((StatusState s) => s is BurnImmune);

	public bool IsWeakenSTR
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is WeakenSTR && !s.IsSuspended) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsWeakenINT
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is WeakenINT && !s.IsSuspended) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasBurstSTR
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is BurstSTR) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasBurstINT
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is BurstINT) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasEnhanceSTR
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is EnhanceSTR) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasAPFlower => StatusEffects.Contains((StatusState s) => s is APFlower);

	public bool IsBerserk
	{
		get
		{
			if (StatusEffects.Find((StatusState s) => s is Berserk && !s.IsSuspended) != null)
			{
				return true;
			}
			return false;
		}
	}

	public bool HasEnhanceVGR => StatusEffects.Any((StatusState s) => s is EnhanceVGR);

	public CreatureState()
	{
	}

	public CreatureState(CreatureData data)
	{
		Data2 = data;
	}

	public void RefreshControlFlags(StatusState ending)
	{
		IsFrozen = StatusEffects.Exists((StatusState s) => s != ending && !s.IsSuspended && s.Target != null && (s is Frozen || (s is DataStatus && ((DataStatus)s).Freezes)));
		IsParalyzed = StatusEffects.Exists((StatusState s) => s != ending && !s.IsSuspended && s.Target != null && (s is Paralyze || s is Fear || s is LandSpooky || (s is DataStatus && ((DataStatus)s).DisablesPassive)));
	}

	public float GetStat(CreatureStat stat)
	{
		return stat switch
		{
			CreatureStat.STR => STR, 
			CreatureStat.INT => INT, 
			CreatureStat.DEX => DEX, 
			CreatureStat.DEF => DEF, 
			CreatureStat.RES => RES, 
			CreatureStat.HP => HP, 
			_ => 0f, 
		};
	}

	public static CreatureState Create(PlayerState Player, CreatureItem Item)
	{
		CreatureState obj = DetachedSingleton<KFFPoolManager>.Instance.GetObject(typeof(CreatureState)) as CreatureState;
		obj.PassiveTrackingId = new object();
		obj.ShieldCleanseRegenTriggeredCreatures.Clear();
		obj.Init(Player, Item);
		return obj;
	}

	private static CreatureState Create(CreatureState Source)
	{
		CreatureState obj = DetachedSingleton<KFFPoolManager>.Instance.GetObject(typeof(CreatureState)) as CreatureState;
		obj.Init(Source);
		return obj;
	}

	public static void Destroy(CreatureState State)
	{
		State.Clean();
		State.PassiveTrackingId = null;
		State.ShieldCleanseRegenTriggeredCreatures.Clear();
		DetachedSingleton<KFFPoolManager>.Instance.ReleaseObject(State);
	}

	private void CreateAbilities(CreatureItem Item)
	{
		if (Item.PassiveSkillAbility != null && Item.PassiveSkillAbility.ScriptName != string.Empty)
		{
			AbilityState abilityState = AbilityState.Create(Item.PassiveSkillAbility);
			abilityState.Owner = this;
			Abilities.Add(abilityState);
		}
		BattleRules.AddTo(this, Abilities);
		CreateGemStates(Item);
	}

	private void CreateGemStates(CreatureItem item)
	{
		if (!GemDataManager.IsEnabledForCurrentMode)
		{
			return;
		}

		GemState headGem = GemState.Create(this, item.HeadGem);
		if (headGem != null)
		{
			GemStates.Add(headGem);
		}

		for (int i = 0; i < item.SmallGems.Length; i++)
		{
			GemState smallGem = GemState.Create(this, item.SmallGems[i]);
			if (smallGem != null)
			{
				GemStates.Add(smallGem);
			}
		}
	}

	private void InitStats(CreatureItem Item)
	{
		MaxHP = (int)((float)Data.HP * ((Item.QuestLoadoutEntryData == null) ? 1f : Item.QuestLoadoutEntryData.HPFactor));
		STR = (int)((float)Data.STR * ((Item.QuestLoadoutEntryData == null) ? 1f : Item.QuestLoadoutEntryData.STRFactor));
		INT = (int)((float)Data.INT * ((Item.QuestLoadoutEntryData == null) ? 1f : Item.QuestLoadoutEntryData.INTFactor));
		DEF = Data.DEF + ((Item.QuestLoadoutEntryData != null) ? Item.QuestLoadoutEntryData.DEFFactor : 0);
		RES = Data.RES + ((Item.QuestLoadoutEntryData != null) ? Item.QuestLoadoutEntryData.RESFactor : 0);
		DEX = Data.DEX + ((Item.QuestLoadoutEntryData != null) ? Item.QuestLoadoutEntryData.DEXFactor : 0);
		for (int i = 0; i < 6; i++)
		{
			mBaseStats[i] = GetStat((CreatureStat)i);
		}
	}

	public void Init(PlayerState Player, CreatureItem Item)
	{
		Data = Item;
		IsClone = false;
		InitStats(Item);
		CreateAbilities(Item);
		List<string> currentCardOverrides = Singleton<TutorialController>.Instance.GetCurrentCardOverrides(Player.Type, Item.Form.Faction);
		if (currentCardOverrides != null)
		{
			for (int i = 0; i < currentCardOverrides.Count; i++)
			{
				CardData data = CardDataManager.Instance.GetData(currentCardOverrides[i]);
				int num = 1;
				TotalWeight += num;
				DrawPile.Add(data);
				WeightList.Add(TotalWeight);
			}
		}
		else
		{
			for (int j = 0; j < Item.ActionCards.Count; j++)
			{
				CardData item = Item.ActionCards[j];
				int num2 = Item.Form.ActionCardWeights[j];
				TotalWeight += num2;
				DrawPile.Add(item);
				WeightList.Add(TotalWeight);
			}
			for (int k = 0; k < Item.ExCards.Length; k++)
			{
				InventorySlotItem inventorySlotItem = Item.ExCards[k];
				if (inventorySlotItem != null)
				{
					TotalWeight += MiscParams.ExtensionCardWeight;
					DrawPile.Add(inventorySlotItem.Card.Form);
					WeightList.Add(TotalWeight);
				}
			}
		}
		Owner = Player;
		DrawIndex = 0;
		PopulateDrawQueue(firstDeal: true);
		PopulateDrawQueue();
	}

	public void Init(CreatureState Source)
	{
		PassiveTrackingId = Source.PassiveTrackingId;
		ShieldCleanseRegenTriggeredCreatures.Clear();
		ShieldCleanseRegenTriggeredCreatures.UnionWith(Source.ShieldCleanseRegenTriggeredCreatures);
		Data = Source.Data;
		IsClone = Source.IsClone;
		MaxHP = Source.MaxHP;
		Damage = Source.Damage;
		STR = Source.STR;
		DEF = Source.DEF;
		INT = Source.INT;
		RES = Source.RES;
		DEX = Source.DEX;
		mCloneAttackCostBase = Source.mCloneAttackCostBase;
		mHasCloneAttackCostBase = Source.mHasCloneAttackCostBase;
		DrawPile.AddRange(Source.DrawPile);
		WeightList.AddRange(Source.WeightList);
		TotalWeight = Source.TotalWeight;
		DrawQueue.AddRange(Source.DrawQueue);
		DiscardPile.AddRange(Source.DiscardPile);
		DrawIndex = Source.DrawIndex;
		AttackCount = Source.AttackCount;
		DamageDealt = Source.DamageDealt;
		IgnoreDEF = Source.IgnoreDEF;
		IgnoreRES = Source.IgnoreRES;
		BreakDEF = Source.BreakDEF;
		BreakRES = Source.BreakRES;
		HasBravery = Source.HasBravery;
		HasImmunity = Source.HasImmunity;
		HasMultiImmunity = Source.HasMultiImmunity;
		HasStealth = Source.HasStealth;
		HasInvisible = Source.HasInvisible;
		IsFrozen = Source.IsFrozen;
		IsMindless = Source.IsMindless;
		IsParalyzed = Source.IsParalyzed;
		foreach (StatusState statusEffect in Source.StatusEffects)
		{
			StatusState statusState = statusEffect.DeepCopy();
			statusState.Target = this;
			StatusEffects.Add(statusState);
		}
		foreach (AbilityState ability in Source.Abilities)
		{
			AbilityState abilityState = ability.DeepCopy();
			abilityState.Owner = this;
			Abilities.Add(abilityState);
		}
		foreach (GemState gem in Source.GemStates)
		{
			GemState gemState = gem.DeepCopy(this);
			if (gemState != null)
			{
				GemStates.Add(gemState);
			}
		}
	}

	public void CopyCloneStateFrom(CreatureState source, bool copyStats, bool copyEffects, int statsReductionPercent)
	{
		if (source == null)
		{
			throw new ArgumentNullException(nameof(source));
		}

		IsClone = true;

		if (copyStats)
		{
			float statsMultiplier = (100 - Mathf.Clamp(statsReductionPercent, 0, 100)) / 100f;
			float sourceSTR = source.STR;
			float sourceINT = source.INT;
			int sourceMaxHP = source.MaxHP;
			int sourceDamage = source.Damage;
			SwapStrength swapStrength = source.StatusEffects.Find((StatusState status) => status is SwapStrength) as SwapStrength;
			if (swapStrength != null)
			{
				sourceSTR = swapStrength.OriginalSTR;
				sourceMaxHP = swapStrength.OriginalMaxHP;
				sourceDamage = (int)(sourceMaxHP * (1f - (float)source.HP / source.MaxHP));
			}

			foreach (StatusState statusEffect in source.StatusEffects)
			{
				float strengthChange = source.Data.STR * statusEffect.Intensity;
				float intelligenceChange = source.Data.INT * statusEffect.Intensity;
				if (statusEffect is BurstSTR || statusEffect is EnhanceSTR)
				{
					sourceSTR -= strengthChange;
				}
				else if (statusEffect is WeakenSTR)
				{
					sourceSTR += strengthChange;
				}
				else if (statusEffect is BurstINT || statusEffect is EnhanceINT)
				{
					sourceINT -= intelligenceChange;
				}
				else if (statusEffect is WeakenINT)
				{
					sourceINT += intelligenceChange;
				}
				else if (statusEffect is MultiImmunity)
				{
					sourceSTR -= strengthChange;
					sourceINT -= source.Data.INT * statusEffect.Intensity2;
				}
			}

			MaxHP = (int)(sourceMaxHP * statsMultiplier);
			Damage = (int)(sourceDamage * statsMultiplier);
			STR = sourceSTR * statsMultiplier;
			INT = sourceINT * statsMultiplier;
			DEX = source.DEX * statsMultiplier;
			for (int i = 0; i < mBaseStats.Length; i++)
			{
				CreatureStat stat = (CreatureStat)i;
				mBaseStats[i] = source.mBaseStats[i] *
					((stat == CreatureStat.STR || stat == CreatureStat.INT ||
					  stat == CreatureStat.DEX || stat == CreatureStat.HP)
						? statsMultiplier
						: 1f);
			}
		}

		if (copyEffects)
		{
			IgnoreDEF = source.IgnoreDEF;
			IgnoreRES = source.IgnoreRES;
			BreakDEF = source.BreakDEF;
			BreakRES = source.BreakRES;
			HasBravery = source.HasBravery;
			HasImmunity = source.HasImmunity;
			HasMultiImmunity = source.HasMultiImmunity && !source.StatusEffects.Exists((StatusState status) => status is MultiImmunity);
			HasStealth = source.HasStealth;
			HasInvisible = source.HasInvisible;
			IsFrozen = source.IsFrozen;
			IsMindless = source.IsMindless;
			IsParalyzed = source.IsParalyzed;

			foreach (StatusState statusEffect in source.StatusEffects)
			{
				if (statusEffect is BurstSTR || statusEffect is EnhanceSTR || statusEffect is BurstINT ||
					statusEffect is EnhanceINT || statusEffect is WeakenSTR || statusEffect is WeakenINT ||
					statusEffect is MultiImmunity || statusEffect is SwapStrength)
				{
					continue;
				}

				StatusState copiedStatus = statusEffect.DeepCopy();
				copiedStatus.Target = this;
				StatusEffects.Add(copiedStatus);
			}

			if (source.Data != null && Data != null && source.Data.Form == Data.Form)
			{
				foreach (AbilityState ability in Abilities)
				{
					AbilityState.Destroy(ability);
				}
				Abilities.Clear();
				foreach (GemState gem in GemStates)
				{
					gem.Clean();
				}
				GemStates.Clear();
				foreach (AbilityState ability in source.Abilities)
				{
					AbilityState copiedAbility = ability.DeepCopy();
					copiedAbility.Owner = this;
					Abilities.Add(copiedAbility);
				}
				foreach (GemState gem in source.GemStates)
				{
					GemState copiedGem = gem.DeepCopy(this);
					if (copiedGem != null)
					{
						GemStates.Add(copiedGem);
					}
				}
			}

			RefreshControlFlags(null);
		}

		if (copyStats)
		{
			int attackDiscount = 0;
			foreach (StatusState statusEffect in StatusEffects)
			{
				if (!statusEffect.IsSuspended)
				{
					attackDiscount += statusEffect.AttackDiscount();
				}
			}
			int questAttackCostFactor = (Data.QuestLoadoutEntryData != null)
				? Data.QuestLoadoutEntryData.AttackCostFactor
				: 0;
			mCloneAttackCostBase = source.AttackCost + attackDiscount + questAttackCostFactor;
			mHasCloneAttackCostBase = true;
		}
	}

	public void Clean()
	{
		Data = null;
		Owner = null;
		IsClone = false;
		Lane = null;
		NeighborsAtDeath.Clear();
		MaxHP = 0;
		Damage = 0;
		DrawIndex = 0;
		AttackCount = 0;
		DamageDealt = 0;
		TotalWeight = 0;
		STR = 0f;
		DEF = 0f;
		INT = 0f;
		RES = 0f;
		DEX = 0f;
		mCloneAttackCostBase = 0;
		mHasCloneAttackCostBase = false;
		DrawPile.Clear();
		WeightList.Clear();
		DrawQueue.Clear();
		DiscardPile.Clear();
		IgnoreDEF = false;
		IgnoreRES = false;
		BreakDEF = false;
		BreakRES = false;
		HasBravery = false;
		HasStealth = false;
		HasInvisible = false;
		HasImmunity = false;
		HasMultiImmunity = false;
		IsFrozen = false;
		IsMindless = false;
		IsParalyzed = false;
		AutoMiss = false;
		foreach (StatusState statusEffect in StatusEffects)
		{
			StatusState.Destroy(statusEffect);
		}
		StatusEffects.Clear();
		foreach (AbilityState ability in Abilities)
		{
			AbilityState.Destroy(ability);
		}
		Abilities.Clear();
		foreach (GemState gem in GemStates)
		{
			gem.Clean();
		}
		GemStates.Clear();
	}

	public CreatureState DeepCopy()
	{
		return Create(this);
	}

	public float AssessThreat(CreatureState Attacker, AttackBase Base)
	{
		return (float)Attacker.PredictDamage(this, Base, IgnoreShield: true) / (float)HP * (float)AttackCount;
	}

	public float GetAttackOutput()
	{
		return GetExpectedDamagePerAttack(AttackBase.STR) * (float)(MiscParams.MaxActionPoints / (int)Data.Form.AttackCost);
	}

	public float GetExpectedDamagePerAttack(AttackBase attackBase)
	{
		float num = 0f;
		if (attackBase != AttackBase.INT && DetachedSingleton<CustomAIManager>.Instance.CheckOnlyMagicAttacksDamageForPlayer(Owner.Type))
		{
			num = 1f;
		}
		else if (attackBase == AttackBase.Both)
		{
			num = STR + INT;
		}
		else if (DetachedSingleton<CustomAIManager>.Instance.CheckSwapAttackStatsForPlayer(Owner.Type))
		{
			switch (attackBase)
			{
			case AttackBase.STR:
				num = INT;
				break;
			case AttackBase.INT:
				num = STR;
				break;
			}
		}
		else
		{
			switch (attackBase)
			{
			case AttackBase.STR:
				num = STR;
				break;
			case AttackBase.INT:
				num = INT;
				break;
			}
		}
		float num2 = DEX / 100f;
		float num3 = 1f - num2;
		float num4 = CriticalDamageMult();
		float num5 = NonCriticalDamageMult();
		return num * (num3 * num5 + num2 * num4);
	}

	private float CriticalDamageMult()
	{
		return 1f + (float)MiscParams.CriticalPercent / 100f;
	}

	private float NonCriticalDamageMult()
	{
		if (DetachedSingleton<CustomAIManager>.Instance.CheckOnlyCritsDamageForPlayer(Owner.Type))
		{
			return 0f;
		}
		return 1f;
	}

	public float ScoreThreat()
	{
		float attackOutput = GetAttackOutput();
		attackOutput *= (float)AttackCount;
		if (IsBlind)
		{
			StatusState statusState = StatusEffects.Find((StatusState s) => s is Blind && !s.IsSuspended);
			attackOutput -= attackOutput * (float)statusState.Count;
		}
		if ((bool)IsFrozen)
		{
			StatusState statusState2 = StatusEffects.Find((StatusState s) => s is Frozen);
			attackOutput -= attackOutput * (float)statusState2.Duration;
		}
		if ((bool)IsParalyzed && Abilities != null && Abilities.Exists((AbilityState a) => !BattleRules.IsRule(a)))
		{
			StatusState statusState3 = StatusEffects.Find((StatusState s) => s is Paralyze);
			if (statusState3 != null)
			{
				attackOutput -= attackOutput * (float)statusState3.Duration;
			}
		}
		return attackOutput;
	}

	public int GetExpectedDamage()
	{
		int num = 0;
		foreach (LaneState lane in Owner.Opponent.Lanes)
		{
			if (lane.Creature != null && Owner.Opponent.GetAutoTarget(lane.Creature, AttackBase.STR, AttackRange.Single) == this)
			{
				int num2 = (int)lane.Creature.GetAttackOutput();
				if (num2 > num)
				{
					num = num2;
				}
			}
		}
		return (int)((float)num * (1f - HPPct));
	}

	private void GetTotalEnemyAttackValues(out float attack, out float magic)
	{
		attack = 0f;
		magic = 0f;
		foreach (LaneState lane in Owner.Opponent.Lanes)
		{
			if (lane.Creature != null)
			{
				attack += lane.Creature.STR;
				magic += lane.Creature.INT;
			}
		}
		if (attack == 0f)
		{
			attack = 1f;
		}
		if (magic == 0f)
		{
			magic = 1f;
		}
	}

	public int Score()
	{
		GetTotalEnemyAttackValues(out var attack, out var magic);
		float num = attack + magic;
		float num2 = DEF * (attack / num) + RES * (magic / num);
		num2 /= 100f;
		float num3 = 0f;
		num3 = ScoreThreat();
		float num4 = (float)HP * num2;
		if ((bool)HasBravery)
		{
			num4 *= 3f;
		}
		num3 += num4;
		if (HasAutoRevive)
		{
			num3 += (float)Damage / (float)MaxHP * (float)AttackCount;
		}
		if (HasShield)
		{
			StatusState statusState = StatusEffects.Find((StatusState s) => s is Shield);
			num3 += (float)Damage / (float)MaxHP * (float)statusState.Count * (float)AttackCount;
		}
		if (HasSTRCounter)
		{
			StatusState statusState2 = StatusEffects.Find((StatusState s) => s is StrengthCounter);
			num3 += STR * (float)statusState2.Count;
		}
		if (HasINTCounter)
		{
			StatusState statusState3 = StatusEffects.Find((StatusState s) => s is MagicCounter);
			num3 += INT * (float)statusState3.Count;
		}
		if (HasRegen)
		{
			StatusState statusState4 = StatusEffects.Find((StatusState s) => s is Regen);
			num3 += (float)Damage / (float)MaxHP * (float)statusState4.Count * (float)AttackCount;
		}
		if (HasThorns)
		{
			StatusState statusState5 = StatusEffects.Find((StatusState s) => s is Thorns);
			int expectedDamage = GetExpectedDamage();
			num3 += (float)expectedDamage * statusState5.Intensity * (float)statusState5.Duration;
		}
		if ((bool)HasStealth)
		{
			StatusState statusState6 = StatusEffects.Find((StatusState s) => s is Stealth);
			int expectedDamage2 = GetExpectedDamage();
			num3 += (float)expectedDamage2 * statusState6.Intensity * (float)statusState6.Duration;
		}
		if (HasArmor)
		{
			int num5 = GetExpectedDamage();
			if ((bool)HasBravery)
			{
				num5 *= 2;
			}
			num3 += (float)num5;
		}
		if (IsPoisoned)
		{
			StatusState statusState7 = StatusEffects.Find((StatusState s) => s is Poison && !s.IsSuspended);
			num3 -= (float)MaxHP * statusState7.Intensity * (float)statusState7.Count * (float)AttackCount;
		}
		if (IsPlagued)
		{
			StatusState statusState8 = StatusEffects.Find((StatusState s) => s is Plague && !s.IsSuspended);
			num3 -= (float)MaxHP * statusState8.Intensity * (float)AttackCount;
		}
		if (IsBurned)
		{
			StatusState statusState9 = StatusEffects.Find((StatusState s) => s is Burned && !s.IsSuspended);
			CreatureState autoTarget = Owner.GetAutoTarget(this, AttackBase.STR, AttackRange.Single);
			if (autoTarget != null)
			{
				int num6 = PredictDamage(autoTarget, AttackBase.STR);
				num3 -= (float)num6 * statusState9.Intensity * (float)statusState9.Duration * (float)AttackCount;
			}
		}
		if (HasCardBlock)
		{
			StatusState statusState10 = StatusEffects.Find((StatusState s) => s is CardBlock && !s.IsSuspended);
			int num7 = 0;
			if (DrawPile != null)
			{
				foreach (CardData item in DrawPile)
				{
					if (item != null)
					{
						num7 += (int)item.Cost;
					}
				}
				if (DrawPile.Count > 0)
				{
					num7 /= DrawPile.Count;
				}
			}
			if (statusState10 != null)
			{
				num3 -= (float)(num7 * statusState10.Duration * AttackCount);
			}
			else
			{
				Debug.LogWarning("[AI SCORE] HasCardBlock=true but CardBlock status is NULL");
			}
		}
		if (IsOiled)
		{
			StatusState statusState11 = StatusEffects.Find((StatusState s) => s is Oiled && !s.IsSuspended);
			num3 -= (float)MaxHP * statusState11.Intensity * (float)statusState11.Count * (float)AttackCount;
		}
		if ((bool)HasInvisible)
		{
			StatusState statusState12 = StatusEffects.Find((StatusState s) => s is Invisible);
			int expectedDamage3 = GetExpectedDamage();
			num3 += (float)expectedDamage3 * statusState12.Intensity * (float)statusState12.Duration;
		}
		num3 += (float)DamageDealt;
		return (int)num3;
	}

	public void Reset(float HPPct)
	{
		RemoveStatusEffects(StatusType.Buff);
		RemoveStatusEffects(StatusType.Debuff);
		InitStats(Data);
		int hP = (int)((float)MaxHP * HPPct);
		SetHP(hP);
		DrawIndex = 0;
		IgnoreDEF = false;
		IgnoreRES = false;
		BreakDEF = false;
		BreakRES = false;
		HasImmunity = false;
		HasMultiImmunity = false;
		HasStealth = false;
		HasInvisible = false;
		HasBravery = false;
		AutoMiss = false;
		foreach (StatusState statusEffect in StatusEffects)
		{
			StatusState.Destroy(statusEffect);
		}
		StatusEffects.Clear();
		foreach (AbilityState ability in Abilities)
		{
			AbilityState.Destroy(ability);
		}
		Abilities.Clear();
		CreateAbilities(Data);
	}

	public void ApplyStatus(StatusData status, float varValue, CardData Card, AbilityState CausedByPassive = null, StatusRemovalData removalData = null)
	{
		TryApplyStatus(status, varValue, Card, CausedByPassive, removalData);
	}

	public void MorphInto(CreatureState source)
	{
		if (source == null)
		{
			return;
		}

		float hpPct = HPPct;
		foreach (AbilityState ability in Abilities)
		{
			AbilityState.Destroy(ability);
		}
		Abilities.Clear();
		foreach (GemState gem in GemStates)
		{
			gem.Clean();
		}
		GemStates.Clear();
		Data = source.Data;
		PassiveData = source.PassiveData;
		InitStats(Data);
		MaxHP = source.MaxHP;
		STR = source.STR;
		INT = source.INT;
		DEF = source.DEF;
		RES = source.RES;
		DEX = source.DEX;
		SetHP((int)(MaxHP * hpPct));
		CreateAbilities(Data);
	}

	public void RestoreMorph(CreatureItem originalData, float hpPct)
	{
		if (originalData == null)
		{
			return;
		}

		foreach (AbilityState ability in Abilities)
		{
			AbilityState.Destroy(ability);
		}
		Abilities.Clear();
		foreach (GemState gem in GemStates)
		{
			gem.Clean();
		}
		GemStates.Clear();
		Data = originalData;
		PassiveData = originalData.Form.PassiveData;
		InitStats(originalData);
		SetHP((int)(MaxHP * Mathf.Clamp01(hpPct)));
		CreateAbilities(originalData);
	}

	public bool TryApplyStatus(StatusData status, float varValue, CardData Card, AbilityState CausedByPassive = null, StatusRemovalData removalData = null)
	{
		if (varValue == 0f || (status.StatusType == StatusType.Debuff && (bool)HasImmunity && !status.Instant) || (status.StatusType == StatusType.Debuff && (bool)HasMultiImmunity && !status.Instant) || ((status.EnableMessage == GameEvent.ENABLE_PLAGUE || status.EnableMessage == GameEvent.ENABLE_POISON || status.EnableMessage == GameEvent.ENABLE_APVEBA) && IsPoisonImmune))
		{
			return false;
		}
		if (Card != null && status.EnableMessage == GameEvent.ENABLE_BURNED &&
			Sandbacho_PassiveConvertBurnToChill.TryConvert(this))
		{
			return false;
		}
		if (status.EnableMessage == GameEvent.ENABLE_BURNED && IsBurnImmune)
		{
			return false;
		}
		foreach (string statusCancel in status.StatusCancels)
		{
			CancelStatusEffect(statusCancel);
		}
		StatusState statusState = StatusEffects.Find((StatusState s) => s.Data == status);
		if (statusState != null && statusState.Target != null)
		{
			if (StatusEffects.Exists((StatusState effect) => effect.Target == this && effect is Reversal))
			{
				statusState.SourceCard = Card;
			}
			statusState.Stack(varValue, CausedByPassive);
			return true;
		}
		statusState = StatusState.Create(status, varValue);
		statusState.SourceCard = Card;
		statusState.RemovalData = removalData;
		statusState.Apply(this, CausedByPassive);
		if (!status.Instant)
		{
			StatusEffects.Add(statusState);
		}
		else
		{
			StatusState.Destroy(statusState);
		}
		return true;
	}

	public void CancelStatusEffect(string statusName)
	{
		StatusData data = StatusDataManager.Instance.GetData(statusName);
		if (data != null)
		{
			CancelStatusEffect(data);
		}
	}

	public void CancelStatusEffect(StatusData status)
	{
		StatusState statusState = StatusEffects.Find((StatusState s) => s.Data == status);
		if (statusState is FloopMeterLink link && link.TryRemoveOnePairForStatusRemoval())
		{
			return;
		}
		if (statusState != null)
		{
			statusState.Disable();
			CleanStatusEffects();
			GameMessage gameMessage = new GameMessage();
			gameMessage.Action = ((status.StatusType != StatusType.Buff) ? GameEvent.REMOVE_DEBUFF : GameEvent.REMOVE_BUFF);
			gameMessage.WhichPlayer = Owner;
			gameMessage.Creature = this;
			Owner.Game.AddMessage(gameMessage);
		}
	}

	public void ProcessMessage(GameMessage Message)
	{
		int i = 0;
		bool flag = IsParalyzed;
		for (; i < StatusEffects.Count; i++)
		{
			if (!StatusEffects[i].IsSuspended)
			{
				StatusEffects[i].ProcessMessage(Message);
			}
		}
		CleanStatusEffects();
		if (flag)
		{
			return;
		}
		foreach (AbilityState ability in Abilities)
		{
			SecondWind.ProcessPassive(ability, Message);
		}
		foreach (GemState gem in GemStates)
		{
			GameMessage trigger = new GameMessage
			{
				Action = GameEvent.PASSIVE_TRIGGERED,
				Creature = this
			};
			Owner.Game.AddMessage(trigger);
			bool triggered = gem.ProcessMessage(Message);
			if (!triggered)
			{
				Owner.Game.RemoveMessage(trigger);
			}
		}
	}

	public void CleanStatusEffects()
	{
		int num = 0;
		while (num < StatusEffects.Count)
		{
			StatusState statusState = StatusEffects[num];
			if (statusState.Target == null)
			{
				StatusState.Destroy(statusState);
				StatusEffects.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
	}

	public void RemoveStatusEffects(StatusType statusType)
	{
		foreach (StatusState statusEffect in StatusEffects)
		{
			if (statusEffect.Target != null && statusEffect.Data.StatusType == statusType)
			{
				statusEffect.Disable();
			}
		}
	}

	public void RemoveStatusEffect(StatusType statusType)
	{
		StatusState statusEffect = StatusEffects.Find((StatusState s) => s.Data.StatusType == statusType && s.Target != null);
		if (statusEffect is FloopMeterLink link && link.TryRemoveOnePairForStatusRemoval())
		{
			return;
		}
		statusEffect?.Disable();
		CleanStatusEffects();
	}

	public void DealDamage(int amount, AttackBase DamageType, bool IsDirect, CardData Card, StatusState causedByStatus, int preDefenseAmount = -1, bool isExecution = false, CreatureState attackingCreature = null, bool isTetheredDamage = false)
	{
		bool flag = HP <= 0;
		GameMessage gameMessage = new GameMessage();
		if (!isExecution && amount > 1)
		{
			if (DamageType != AttackBase.INT && DetachedSingleton<CustomAIManager>.Instance.CheckOnlyMagicAttacksDamageForPlayer(Owner.Opponent.Type))
			{
				amount = 1;
			}
			else if (DamageType == AttackBase.None && DetachedSingleton<CustomAIManager>.Instance.CheckOnlyCritsDamageForPlayer(Owner.Opponent.Type))
			{
				amount = 1;
			}
		}
		if (preDefenseAmount == -1)
		{
			preDefenseAmount = amount;
		}
		gameMessage.AmountChange = preDefenseAmount;
		if (!isExecution && amount > 0)
		{
			foreach (StatusState statusEffect in StatusEffects)
			{
				if (statusEffect.IsSuspended)
				{
					continue;
				}
				if (attackingCreature != null &&
					attackingCreature.StatusEffects.Exists((StatusState status) => status is Pierce) &&
					(statusEffect is Shield || statusEffect is FortifyDEF || statusEffect is FortifyRES ||
					 statusEffect is Tethering || statusEffect is Thorns))
				{
					continue;
				}
				amount = (int)statusEffect.InteruptDamageTaken(amount);
				if (amount == 0)
				{
					gameMessage.IsShield = true;
					break;
				}
			}
		}
		if (!isExecution && !Singleton<PlayerInfoScript>.Instance.StateData.MultiplayerMode && Owner.Type == PlayerType.Opponent && Owner.Opponent.GetCreatureCount() == 0)
		{
			amount = 0;
		}
		gameMessage.RawAmount = amount;
		if (amount > HP)
		{
			amount = HP;
		}
		if (!isExecution && amount == HP && Singleton<TutorialController>.Instance.DisallowPlayerLoss() && Owner.Type == PlayerType.User && Owner.GetCreatureCount() <= 1)
		{
			amount = HP - 1;
		}
		Owner.Opponent.DamageDealt += amount;
		Damage += amount;
		gameMessage.Action = GameEvent.DAMAGE_CREATURE;
		gameMessage.Lane = Lane;
		gameMessage.WhichPlayer = Owner;
		gameMessage.Creature = this;
		gameMessage.Amount = amount;
		gameMessage.Status = causedByStatus?.Data;
		gameMessage.IsDirect = IsDirect;
		gameMessage.Card = Card;
		if (DamageType == AttackBase.STR || DamageType == AttackBase.Both)
		{
			gameMessage.PhysicalDamage = true;
		}
		if (DamageType == AttackBase.INT || DamageType == AttackBase.Both)
		{
			gameMessage.MagicDamage = true;
		}
		Owner.Game.AddMessage(gameMessage);
		if (!flag && !isTetheredDamage && amount > 0 &&
			!(attackingCreature != null && attackingCreature.StatusEffects.Exists((StatusState status) => status is Pierce)))
		{
			FloopMeterLink.PropagateTetherDamage(this, (int)gameMessage.RawAmount, DamageType, IsDirect, Card, causedByStatus, attackingCreature);
		}
		if (flag || HP > 0)
		{
			return;
		}
		gameMessage = new GameMessage();
		gameMessage.Action = GameEvent.CREATURE_DIED;
		gameMessage.Lane = Lane;
		gameMessage.WhichPlayer = Owner;
		gameMessage.Creature = this;
		gameMessage.KillingAttacker = attackingCreature;
		gameMessage.AutoReviveDeath = HasAutoRevive;
		if (causedByStatus != null)
		{
			gameMessage.Status = causedByStatus.Data;
		}
		Owner.Game.AddMessage(gameMessage);
		NeighborsAtDeath.Clear();
		if (Lane != null)
		{
			foreach (LaneState adjacentLane in Lane.AdjacentLanes)
			{
				if (adjacentLane.Creature != null && adjacentLane.Creature != this)
				{
					NeighborsAtDeath.Add(adjacentLane.Creature);
				}
			}
		}
		if (!gameMessage.AutoReviveDeath)
		{
			Owner.RemoveCreature(Lane);
		}
		Owner.PlaceCreatureInGraveyard(this);
		Owner.Opponent.Statistics.mCreaturesKilledThisTurn++;
	}

	public void Heal(float pct, StatusState causedByStatus = null)
	{
		int num = (int)((float)MaxHP * pct);
		if (num < 1)
		{
			num = 1;
		}
		Heal(num, causedByStatus);
	}

	public void Heal(int amount, StatusState causedByStatus = null)
	{
		if (amount > 0)
		{
			StatusState healBlock = StatusEffects.Find((StatusState status) => status.Target == this && status is HealBlock);
			if (healBlock != null)
			{
				return;
			}
			StatusState reverseHealing = StatusEffects.Find((StatusState status) => status.Target == this && status is ReverseHealing);
			if (reverseHealing != null)
			{
				DealDamage(amount, AttackBase.None, true, null, reverseHealing);
				return;
			}
		}
		if (Damage > 0)
		{
			GameMessage gameMessage = new GameMessage();
			gameMessage.RawAmount = amount;
			if (amount > Damage)
			{
				amount = Damage;
			}
			Damage -= amount;
			gameMessage.Action = GameEvent.HEAL_CREATURE;
			gameMessage.WhichPlayer = Owner;
			gameMessage.Creature = this;
			gameMessage.Amount = amount;
			gameMessage.Status = causedByStatus?.Data;
			Owner.Game.AddMessage(gameMessage);
		}
	}

	public void SetHP(int value)
	{
		Damage = Math.Max(0, MaxHP - value);
		GameMessage gameMessage = new GameMessage();
		gameMessage.Action = GameEvent.SET_CREATURE_HP;
		gameMessage.WhichPlayer = Owner;
		gameMessage.Creature = this;
		gameMessage.Amount = HP;
		Owner.Game.AddMessage(gameMessage);
	}

	private void PopulateDrawQueue(bool firstDeal = false)
	{
		List<CardData> list = DrawPile.Copy();
		list.RemoveAll((CardData m) => m == null);
		if (!firstDeal || IsClone)
		{
			list.RemoveAll((CardData m) => m.OneShot);
		}
		while (list.Count > 0)
		{
			int index = KFFRandom.RandomIndex(list.Count);
			DrawQueue.Add(list[index]);
			list.RemoveAt(index);
		}
	}

	public void StartTurn()
	{
		DamageDealt = 0;
		DragAttacksThisTurn = 0;
	}

	public void TickStatusDuration(PlayerState WhichPlayer)
	{
		List<StatusState> statusEffects = new List<StatusState>(StatusEffects);
		foreach (StatusState statusEffect in statusEffects)
		{
			if (StatusEffects.Contains(statusEffect) && statusEffect.Target == this)
			{
				statusEffect.StartTurn(WhichPlayer);
			}
		}
		CleanStatusEffects();
	}

	public void EndTurn()
	{
	}

	private int PredictDamage(CreatureState Target, AttackBase Base, bool IgnoreShield = false)
	{
		float num = 0f;
		float num2 = 0f;
		if (IsBlind)
		{
			return 0;
		}
		if (Target.HasShield && !IgnoreShield)
		{
			return 0;
		}
		float num3 = ((!HasPinpoint) ? NonCriticalDamageMult() : CriticalDamageMult());
		if (Base != AttackBase.INT && DetachedSingleton<CustomAIManager>.Instance.CheckOnlyMagicAttacksDamageForPlayer(Owner.Type))
		{
			num = 1f;
		}
		else if (Base != AttackBase.Both)
		{
			num = ((!DetachedSingleton<CustomAIManager>.Instance.CheckSwapAttackStatsForPlayer(Owner.Type)) ? ((Base != AttackBase.STR) ? (INT * num3 * (1f - ((!IgnoreRES && !Target.BreakRES) ? (Target.RES / 100f) : 0f))) : (STR * num3 * (1f - ((!IgnoreDEF && !Target.BreakDEF) ? (Target.DEF / 100f) : 0f)))) : ((Base != AttackBase.STR) ? (STR * num3 * (1f - ((!IgnoreDEF && !Target.BreakDEF) ? (Target.DEF / 100f) : 0f))) : (INT * num3 * (1f - ((!IgnoreRES && !Target.BreakRES) ? (Target.RES / 100f) : 0f)))));
		}
		else
		{
			num = (STR + INT) * num3;
			num2 = ((!IgnoreDEF && !Target.BreakDEF) ? (Target.DEF / 100f) : 0f);
			num2 += ((!IgnoreRES && !Target.BreakRES) ? (Target.RES / 100f) : 0f);
			num2 /= 2f;
			num *= 1f - num2;
		}
		// BreakDEF: increase physical damage by 25%.
		if ((bool)Target.BreakDEF &&
			(Base == AttackBase.STR || Base == AttackBase.Both))
		{
			num *= 1.25f;
		}
		if (num < 1f)
		{
			num = 1f;
		}
		return (int)num;
	}

	public List<int> PredictDamage(CreatureState Target, AttackBase Base, AttackRange EnemyGroup)
	{
		List<int> list = new List<int>(Owner.Opponent.Lanes.Count);
		for (int i = 0; i < Owner.Opponent.Lanes.Count; i++)
		{
			list.Add(0);
		}
		if (Target != null && Base != AttackBase.None && EnemyGroup != AttackRange.None)
		{
			foreach (CreatureState item in PlayerState.GetCreatureRange(Target.Owner, Target, EnemyGroup))
			{
				list[item.Lane.Index] = PredictDamage(Target, Base);
			}
			return list;
		}
		return list;
	}

	public List<int> PredictDragAttackDamage(CreatureState Target)
	{
		return PredictDamage(Target, AttackBase.STR, AttackRange.Single);
	}

	public List<int> PredictCardDamage(CardData Card)
	{
		CreatureState target = Owner.GetTarget(this, Card.AttackBase, Card.Target2Group);
		return PredictDamage(target, Card.AttackBase, Card.Target2Group);
	}

	public void DrawCard(bool initialDraw = false, bool oneShotOnly = false)
	{
		DrawCard(Owner, initialDraw, oneShotOnly);
	}

	public void DrawCard(PlayerState recipient, bool initialDraw = false, bool oneShotOnly = false)
	{
		if (recipient == Owner && StatusEffects.Exists((StatusState status) => status.Target == this && status is Snatch))
		{
			recipient = Owner.Opponent;
		}
		if (recipient == null || Passive_FrostcrownAvalancheetah.IsDrawBlocked(recipient) ||
			(!initialDraw && DetachedSingleton<CustomAIManager>.Instance.CheckNoCardDrawForPlayer(recipient.Type)))
		{
			return;
		}
		List<CardData> list = ((OverrideDrawPile == null) ? DrawPile : OverrideDrawPile);
		if (oneShotOnly)
		{
			list = list.FindAll((CardData card) => card != null && card.OneShot);
		}
		else if (IsClone)
		{
			list = list.FindAll((CardData card) => card != null && !card.OneShot);
			DrawQueue.RemoveAll((CardData card) => card == null || card.OneShot);
		}
		if (list.Count <= 0)
		{
			return;
		}
		int index = DrawIndex;
		if (oneShotOnly || Data.QuestLoadoutEntryData == null || !Data.QuestLoadoutEntryData.InOrderDraw)
		{
			index = KFFRandom.RandomIndex(list.Count);
		}
		CardData cardData = null;
		if (oneShotOnly)
		{
			cardData = list[index];
		}
		else if (OverrideDrawPile != null || (Data.QuestLoadoutEntryData != null && Data.QuestLoadoutEntryData.InOrderDraw))
		{
			cardData = list[index];
		}
		else
		{
			if (DrawQueue.Count == 0)
			{
				PopulateDrawQueue();
			}
			if (DrawQueue.Count == 0)
			{
				return;
			}
			cardData = DrawQueue[0];
			DrawQueue.RemoveAt(0);
			if (DrawQueue.Count <= DrawPile.Count)
			{
				PopulateDrawQueue();
			}
		}
		DrawIndex++;
		if (DrawIndex >= list.Count)
		{
			DrawIndex = 0;
		}
		GameMessage gameMessage = new GameMessage();
		gameMessage.Action = ((!initialDraw) ? GameEvent.DRAW_CARD : GameEvent.INITIAL_DRAW_CARD);
		gameMessage.WhichPlayer = recipient;
		gameMessage.Creature = this;
		gameMessage.Card = cardData;
		recipient.Game.AddMessage(gameMessage);
		recipient.PlaceCardInHand(cardData);
	}

	public bool Attack(CreatureState Target, AttackBase Base, AttackCause cause, CardData causedByCard = null, float damageOverride = -1f, bool isFirstDragHit = true)
	{
		bool attackerHasPierce = StatusEffects.Exists((StatusState status) => status is Pierce && status.Target == this);
		if (cause == AttackCause.Drag)
		{
			List<CreatureState> observers = new List<CreatureState>();
			foreach (LaneState lane in Owner.Lanes.Concat(Owner.Opponent.Lanes))
			{
				if (lane.Creature != null)
				{
					observers.Add(lane.Creature);
				}
			}
			foreach (CreatureState observer in observers)
			{
				if (observer.HP <= 0 || observer.IsParalyzed || observer.Lane == null || observer.Lane.Creature != observer)
				{
					continue;
				}
				foreach (AbilityState ability in observer.Abilities.ToArray())
				{
					SecondWind.ProcessBeforeAttack(ability, this, Target, cause);
				}
			}
		}
		float num = 0f;
		int num2 = (int)DEX;
		if (cause == AttackCause.Counter || cause == AttackCause.Berserk || cause == AttackCause.Revenge)
		{
			num2 = 0;
		}
		else
		{
			foreach (StatusState statusEffect in Target.StatusEffects)
			{
				if (!statusEffect.IsSuspended)
				{
					num2 = statusEffect.AdjustCritChance(num2);
				}
			}
			num2 += Singleton<TutorialController>.Instance.GetTutorialCritRateAdjust(Owner.Type, num2);
		}
		bool flag;
		if (Singleton<TutorialController>.Instance.ForceCrit())
		{
			flag = true;
		}
		else
		{
			flag = KFFRandom.Percent(num2);
			bool flag2 = false;
			if (!Singleton<PlayerInfoScript>.Instance.StateData.MultiplayerMode)
			{
				flag2 = Owner.Type == PlayerType.Opponent;
			}
			if (!Singleton<AIManager>.Instance.IsPlanning() && flag2 && flag && !Target.HasBravery)
			{
				int num3 = Owner.AICritComp(num2);
				flag = KFFRandom.Range(1, 101) <= num3;
			}
		}
		bool attackerHadBurstSTR = StatusEffects.Exists((StatusState s) => s is BurstSTR && s.Target == this);
		bool attackerHadPinpoint = StatusEffects.Exists((StatusState s) => s is Pinpoint && s.Target == this);
		foreach (StatusState statusEffect2 in StatusEffects)
		{
			if (!statusEffect2.IsSuspended && statusEffect2.GuaranteeCrit())
			{
				flag = true;
			}
		}
		foreach (StatusState statusEffect3 in Target.StatusEffects)
		{
			if (!statusEffect3.IsSuspended && statusEffect3.GuaranteeCritAgainst())
			{
				flag = true;
			}
		}
		float num4 = 0f;
		if (damageOverride != -1f)
		{
			num4 = damageOverride;
		}
		else if (Base == AttackBase.Both)
		{
			num4 = STR + INT;
		}
		else if (DetachedSingleton<CustomAIManager>.Instance.CheckSwapAttackStatsForPlayer(Owner.Type))
		{
			switch (Base)
			{
			case AttackBase.STR:
				num4 = INT;
				break;
			case AttackBase.INT:
				num4 = STR;
				break;
			}
		}
		else
		{
			switch (Base)
			{
			case AttackBase.STR:
				num4 = STR;
				break;
			case AttackBase.INT:
				num4 = INT;
				break;
			}
		}
		float num5 = ((!flag) ? NonCriticalDamageMult() : CriticalDamageMult());
		num4 *= num5;
		float num6 = 0f;
		switch (Base)
		{
		case AttackBase.STR:
			num6 = ((!IgnoreDEF && !Target.BreakDEF) ? (Target.DEF / 100f) : 0f);
			if (Target.StatusEffects.Find((StatusState s) => s.Data.ID == "Deranged") != null && StatusEffects.Find((StatusState s) => s.Data.ID == "WeakenSTR") == null && Target.StatusEffects.Find((StatusState s) => s.Data.ID == "FortifyDEF") == null)
			{
				num6 = Math.Min(1f, num6 + 0.35f);
			}
			break;
		case AttackBase.INT:
			num6 = ((!IgnoreRES && !Target.BreakRES) ? (Target.RES / 100f) : 0f);
			break;
		case AttackBase.Both:
			num6 += ((!IgnoreDEF && !Target.BreakDEF) ? (Target.DEF / 100f) : 0f);
			if (Target.StatusEffects.Find((StatusState s) => s.Data.ID == "Deranged") != null && StatusEffects.Find((StatusState s) => s.Data.ID == "WeakenSTR") == null && Target.StatusEffects.Find((StatusState s) => s.Data.ID == "FortifyDEF") == null)
			{
				num6 = Math.Min(1f, num6 + 0.35f);
			}
			num6 += ((!IgnoreRES && !Target.BreakRES) ? (Target.RES / 100f) : 0f);
			num6 /= 2f;
			break;
		}
		if (attackerHasPierce)
		{
			num6 = 0f;
		}
		num = num4 * (1f - num6);

		if ((bool)Target.BreakDEF && Target != this)
		{
			num *= 1.25f;
		}

		if (num < 1f)
		{
			num = 1f;
		}
		else if (Base != AttackBase.INT &&
				DetachedSingleton<CustomAIManager>.Instance
					.CheckOnlyMagicAttacksDamageForPlayer(Owner.Type))
		{
			num = 1f;
		}
		GameMessage gameMessage = new GameMessage();
		gameMessage.Action = GameEvent.CREATURE_ATTACKED;
		gameMessage.AttackType = Base;
		gameMessage.Lane = Target.Lane;
		gameMessage.Creature = this;
		gameMessage.WhichPlayer = Owner;
		gameMessage.SecondCreature = Target;
		gameMessage.AttackerHadBurstSTR = attackerHadBurstSTR;
		gameMessage.AttackerHadPinpoint = attackerHadPinpoint;
		gameMessage.IsCounter = cause == AttackCause.Counter;
		gameMessage.IsDrag = cause == AttackCause.Drag;
		gameMessage.IsFirstDragHit = gameMessage.IsDrag && isFirstDragHit;
		gameMessage.AttackerHasPierce = attackerHasPierce;
		gameMessage.TargetHadBravery = Target.HasBravery;
		gameMessage.RawAmount = num4;
		if (Base == AttackBase.INT)
		{
			gameMessage.RawMagicAmount = num4;
		}
		else if (Base == AttackBase.Both && STR + INT > 0f)
		{
			gameMessage.RawMagicAmount = num4 * INT / (STR + INT);
		}
		if (AutoMiss)
		{
			num = 0f;
			gameMessage.IsMiss = true;
		}
		if (Target.HasShield)
		{
			gameMessage.Amount = 0f;
			gameMessage.IsShield = true;
		}
		else
		{
			gameMessage.Amount = num;
		}
		if (gameMessage.IsMiss)
		{
			flag = false;
		}
		gameMessage.IsCritical = flag;
		Owner.Game.AddMessage(gameMessage);
		ManaBleed manaBleed = StatusEffects.Find((StatusState status) => status.Target == this && status is ManaBleed) as ManaBleed;
		if (manaBleed != null)
		{
			manaBleed.TransferOnAttack();
		}
		DamageDealt += (int)num;
		int targetHPBeforeDamage = Target.HP;
		Target.DealDamage((int)num, Base, IsDirect: false, null, null, (int)num4, attackingCreature: this);
		gameMessage.DamageDealtToTarget = targetHPBeforeDamage - Target.HP;
		gameMessage.TargetHPPctAfterAttack = Target.HPPct;
		AttackCount++;
		if (cause == AttackCause.Drag)
		{
			DragAttacksThisTurn++;
		}
		return flag;
	}

	public int GetStatusEffectCount()
	{
		int count = 0;
		foreach (StatusState statusEffect in StatusEffects)
		{
			if (statusEffect.Target != null &&
				(statusEffect.Data.StatusType == StatusType.Buff || statusEffect.Data.StatusType == StatusType.Debuff))
			{
				count++;
			}
		}
		return count;
	}

	public int GetStatusTypeCount(StatusType statusType)
	{
		int num = 0;
		foreach (StatusState statusEffect in StatusEffects)
		{
			if (statusEffect.Data.StatusType == statusType)
			{
				num++;
			}
		}
		return num;
	}

	private void MessageStatChange(GameEvent Action, int amount)
	{
		GameMessage gameMessage = new GameMessage();
		gameMessage.Action = Action;
		gameMessage.WhichPlayer = Owner;
		gameMessage.Creature = this;
		gameMessage.Lane = Lane;
		gameMessage.Amount = amount;
		Owner.Game.AddMessage(gameMessage);
	}

	public void GainMaxHP(int amount)
	{
		MaxHP += amount;
		MessageStatChange(GameEvent.GAIN_MAX_HP, amount);
	}

	public void GainSTR(int amount)
	{
		STR += amount;
		MessageStatChange(GameEvent.GAIN_STR, amount);
	}

	public void LoseSTR(int amount)
	{
		STR -= amount;
		MessageStatChange(GameEvent.LOSE_STR, amount);
	}

	public void GainINT(int amount)
	{
		INT += amount;
		MessageStatChange(GameEvent.GAIN_INT, amount);
	}

	public void LoseINT(int amount)
	{
		INT -= amount;
		MessageStatChange(GameEvent.LOSE_INT, amount);
	}

	public void GainDEF(int amount)
	{
		DEF += amount;
		MessageStatChange(GameEvent.GAIN_DEF, amount);
	}

	public void LoseDEF(int amount)
	{
		DEF -= amount;
		MessageStatChange(GameEvent.LOSE_DEF, amount);
	}

	public void GainRES(int amount)
	{
		RES += amount;
		MessageStatChange(GameEvent.GAIN_RES, amount);
	}

	public void LoseRES(int amount)
	{
		RES -= amount;
		MessageStatChange(GameEvent.LOSE_RES, amount);
	}

	public void GainDEX(int amount)
	{
		DEX += amount;
		MessageStatChange(GameEvent.GAIN_DEX, amount);
	}

	public void LoseDEX(int amount)
	{
		DEX -= amount;
		MessageStatChange(GameEvent.LOSE_DEX, amount);
	}

	public void GetStatString(CreatureStat stat, out string result, out int boost)
	{
		boost = 0;
		if (stat == CreatureStat.HP)
		{
			result = HP + "/" + MaxHP;
			float num = mBaseStats[(int)stat];
			if (num != 0f)
			{
				boost = (int)(100f * ((float)MaxHP / num - 1f));
				if (boost > 0)
				{
					result = result + " (+" + boost + "%)";
				}
				else if (boost < 0)
				{
					result = result + " (" + boost + "%)";
				}
			}
			return;
		}
		float stat2 = GetStat(stat);
		result = ((int)stat2).ToString();
		if (stat.IsPercent())
		{
			result += "%";
		}
		float num2 = mBaseStats[(int)stat];
		if (num2 != 0f)
		{
			if (stat.IsPercent())
			{
				boost = (int)(stat2 - num2);
			}
			else
			{
				boost = (int)(100f * (stat2 / num2 - 1f));
			}
			if (boost > 0)
			{
				result = result + " (+" + boost + "%)";
			}
			else if (boost < 0)
			{
				result = result + " (" + boost + "%)";
			}
		}
	}

	public override string ToString()
	{
		if (Data != null)
		{
			if (Owner != null)
			{
				return Data.ToString() + ", " + Owner.Type.ToString();
			}
			return Data.ToString() + ", null owner";
		}
		return "null data";
	}

	public void Init(CreatureData data)
	{
		Data2 = data;
	}
}
