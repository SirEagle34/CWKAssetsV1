public class Passive_CaveOfSolitude : AbilityState
{
    public override bool ProcessMessage(GameMessage Message)
    {
        if (Owner == null || Owner.Owner == null || Message == null)
        {
            return false;
        }

        // On deployment, this creature inflicts Paralyze on itself.
        if (Message.Action == GameEvent.CREATURE_DEPLOYED && Message.Creature == Owner)
        {
            ApplyStatusByName(Owner, "Paralyze", Val1);
            return true;
        }

        // At the start of its owner's turn, grant the owner Energy (AP).
        if (Message.Action == GameEvent.START_TURN && Message.WhichPlayer == Owner.Owner)
        {
            Owner.Owner.AddActionPoints(Val2);
            return true;
        }

        return false;
    }
}
