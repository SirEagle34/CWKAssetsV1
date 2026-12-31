public class Passive_HotVolcano : AbilityState
{
    public override bool ProcessMessage(GameMessage Message)
    {
        if (Owner == null || Owner.Owner == null || Message == null ||
            Message.Action != GameEvent.CREATURE_DEPLOYED || Message.Creature != Owner)
        {
            return false;
        }

        foreach (LaneState lane in Owner.Owner.Opponent.Lanes)
        {
            if (lane.Creature == null)
            {
                continue;
            }

            ApplyStatus(lane.Creature, StatusEnum.Napalm, base.Val1);
            ApplyStatus(lane.Creature, StatusEnum.Burned, base.Val2Pct);
        }

        return true;
    }
}
