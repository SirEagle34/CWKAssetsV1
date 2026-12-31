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

        ApplyStatus(Message.Creature, StatusEnum.ManaBleed, base.Val1);
        ApplyStatus(Message.Creature, StatusEnum.FortifyDEF, base.Val2);
        return true;
    }
}
