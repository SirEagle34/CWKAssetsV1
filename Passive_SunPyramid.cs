public class Passive_SunPyramid : AbilityState
{
    public override bool ProcessMessage(GameMessage Message)
    {
        if (Owner == null || Message == null ||
            Message.Action != GameEvent.CREATURE_DEPLOYED || Message.Creature != Owner)
        {
            return false;
        }

        ApplyStatus(Owner, StatusEnum.Madness, base.Val1);
        ApplyStatus(Owner, StatusEnum.Heroic, base.Val2);
        return true;
    }
}
