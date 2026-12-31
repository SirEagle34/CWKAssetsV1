public class Passive_Tomb : AbilityState
{
    public override bool ProcessMessage(GameMessage Message)
    {
        if (Owner == null || Owner.Owner == null || Message == null ||
            Message.Action != GameEvent.CREATURE_DEPLOYED || Message.Creature == null ||
            Message.Creature.Owner != Owner.Owner || Message.Creature.Data == null ||
            Message.Creature.Data.Form == null)
        {
            return false;
        }

        CreatureFaction faction = Message.Creature.Data.Form.Faction;
        if (faction != CreatureFaction.Light && faction != CreatureFaction.Blue)
        {
            return false;
        }

        ApplyTimedStatusByName(Message.Creature, "ManaBleed", 1f, Val1);
        ApplyTimedStatusByName(Message.Creature, "FortifyDEF", 1f, Val2);
        return true;
    }
}
