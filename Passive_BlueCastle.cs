public class Passive_BlueCastle : AbilityState
{
    public override bool ProcessMessage(GameMessage Message)
    {
        if (Owner == null || Owner.Owner == null || Message == null)
        {
            return false;
        }

        if (Message.Action == GameEvent.CREATURE_DEPLOYED && Message.Creature == Owner)
        {
            ApplyTimedStatusByName(Owner, "Brilliant", 1f, Val1);
            return true;
        }

        if (Message.Action != GameEvent.CREATURE_DEPLOYED || Message.Creature == null ||
            Message.Creature.Owner != Owner.Owner || Message.Creature.Data == null ||
            Message.Creature.Data.Form == null)
        {
            return false;
        }

        CreatureFaction faction = Message.Creature.Data.Form.Faction;
        if (faction != CreatureFaction.Red && faction != CreatureFaction.Blue)
        {
            return false;
        }

        ApplyTimedStatusByName(Message.Creature, "Brilliant", 1f, Val2);
        ApplyTimedStatusByName(Message.Creature, "FortifyRES", 1f, Val3);
        return true;
    }
}
