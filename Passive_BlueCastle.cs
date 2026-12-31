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
            ApplyStatus(Owner, StatusEnum.Brilliant, base.Val1);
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

        ApplyStatus(Message.Creature, StatusEnum.Brilliant, base.Val2);
        ApplyStatus(Message.Creature, StatusEnum.FortifyRES, base.Val3);
        return true;
    }
}
