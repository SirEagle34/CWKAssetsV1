public class Passive_CyanParthenon : AbilityState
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
            if (lane.Creature != null)
            {
                ApplyStatus(lane.Creature, StatusEnum.BreakDEF, base.Val1);
            }
        }

        ApplyStatus(Owner, StatusEnum.FortifyRES, base.Val2);
        return true;
    }
}
