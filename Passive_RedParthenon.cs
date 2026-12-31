using System.Collections.Generic;

public class Passive_RedParthenon : AbilityState
{
    private const int TurnInterval = 2;

    public override bool ProcessMessage(GameMessage Message)
    {
        if (Owner == null || Owner.Owner == null || Message == null)
        {
            return false;
        }

        if (Message.Action != GameEvent.START_TURN || Message.WhichPlayer != Owner.Owner)
        {
            return false;
        }

        StoredValue++;
        if (StoredValue < TurnInterval)
        {
            return true;
        }

        StoredValue = 0;

        foreach (LaneState lane in Owner.Owner.Lanes)
        {
            CreatureState creature = lane.Creature;
            if (creature == null || creature.Data == null || creature.Data.Form == null)
            {
                continue;
            }

            if (creature.Data.Form.Faction == CreatureFaction.Red)
            {
                ApplyStatus(creature, StatusEnum.PermBurstSTR, base.Val1);
            }
        }

        return true;
    }
}