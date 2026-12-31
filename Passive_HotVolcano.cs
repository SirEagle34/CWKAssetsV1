public class Passive_HotVolcano : AbilityState
{
    public override bool ProcessMessage(GameMessage Message)
    {
        if (Owner == null || Owner.Owner == null || Message == null ||
            Message.Action != GameEvent.CREATURE_DEPLOYED || Message.Creature != Owner)
        {
            return false;
        }

        ApplyTimedStatusByName(Owner, "Napalm", 1f, Val1);

        foreach (LaneState lane in Owner.Owner.Opponent.Lanes)
        {
            if (lane.Creature != null)
            {
                ApplyStatusByName(lane.Creature, "Burned", Val2Pct);
            }
        }

        return true;
    }
}
