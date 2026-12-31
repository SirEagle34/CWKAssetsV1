public class Passive_SunPyramid : AbilityState
{
    public override bool ProcessMessage(GameMessage Message)
    {
        if (Owner == null || Message == null ||
            Message.Action != GameEvent.CREATURE_DEPLOYED || Message.Creature != Owner)
        {
            return false;
        }

        ApplyTimedStatusByName(Owner, "Madness", 1f, Val1);
        ApplyTimedStatusByName(Owner, "Heroic", 1f, Val2);
        return true;
    }
}
