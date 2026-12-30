public class Madness : InflictStatus
{
    public override void ProcessMessage(GameMessage Message)
    {
        if (base.Target == null || base.Target.HP <= 0 ||
            Message.Action != GameEvent.CREATURE_ATTACKED ||
            Message.SecondCreature != base.Target ||
            Message.Creature == null ||
            Message.Creature.Owner == base.Target.Owner)
        {
            return;
        }

        // Grant Berserk only when the creature does not already have it.
        // Repeated hits must not refresh or increase an existing cooldown.
        if (!base.Target.StatusEffects.Exists(
            (StatusState status) => status.Target == base.Target && status is Berserk))
        {
            StatusData berserkData = StatusDataManager.Instance.GetData("Berserk");
            if (berserkData != null)
            {
                base.Target.ApplyStatus(berserkData, 1f, null);
            }
        }
    }
}
