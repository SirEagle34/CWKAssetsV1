public class Passive_SunPyramid : AbilityState
{
    private const int Duration = 4;

    public override bool ProcessMessage(GameMessage Message)
    {
        if (Owner == null || Message == null)
        {
            return false;
        }

        if (Message.Action != GameEvent.CREATURE_DEPLOYED || Message.Creature != Owner)
        {
            return false;
        }

        ApplyTimedStatusByName(Owner, "Madness", 1f, Duration);
        ApplyTimedStatusByName(Owner, "Bravery", 1f, Duration);

        return true;
    }
}
