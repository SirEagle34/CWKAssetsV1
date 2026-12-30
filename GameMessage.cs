using System;
using System.Collections.Generic;

public class GameMessage
{
	private Action mAfterProcessing;

	public List<GameMessage> Children = new List<GameMessage>();

	public List<CreatureState> Targets;

	public GameMessage Parent { get; set; }

	public GameEvent Action { get; set; }

	public PlayerState WhichPlayer { get; set; }

	public LaneState Lane { get; set; }

	public LaneState SecondTarget { get; set; }

	public CreatureState Creature { get; set; }

	public CreatureState SecondCreature { get; set; }

	public CreatureState KillingAttacker { get; set; }

	public CreatureData CreatureData { get; set; }

	public CardData Card { get; set; }

	public CardItem CardItem { get; set; }

	public float RawAmount { get; set; }

	public float RawMagicAmount { get; set; }

	public int DamageDealtToTarget { get; set; }

	public float Amount { get; set; }

	public float AmountChange { get; set; }

	public bool IsCritical { get; set; }

	public bool AttackerHadBurstSTR { get; set; }

	public bool AttackerHadPinpoint { get; set; }

	public bool IsMiss { get; set; }

	public bool IsShield { get; set; }

	public bool PhysicalDamage { get; set; }

	public bool MagicDamage { get; set; }

	public bool Presented { get; set; }

	public bool IsDirect { get; set; }

	public bool IsCounter { get; set; }

	public bool IsDrag { get; set; }

	public bool IsFirstDragHit { get; set; }

	public bool AttackerHasPierce { get; set; }

	public float TargetHPPctAfterAttack { get; set; }

	public bool TargetHadBravery { get; set; }

	public StatusData Status { get; set; }

	public int Index { get; set; }

	public AttackBase AttackType { get; set; }

	public bool AutoReviveDeath { get; set; }

	public bool AutoRareReviveDeath { get; set; }

	public AbilityState CausedByPassive { get; set; }

	public void AfterProcessing(Action action)
	{
		mAfterProcessing += action;
	}

	public void ProcessDeferredActions()
	{
		Action actions = mAfterProcessing;
		mAfterProcessing = null;
		if (actions != null)
		{
			actions();
		}
	}

	public override string ToString()
	{
		return Action.ToString();
	}
}
