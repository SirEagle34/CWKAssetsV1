using System.Collections.Generic;

public class Passive_FrostcrownAvalancheetah : AbilityState
{
    // Positive: turns until the next freeze.
    // Negative: turns remaining in the current freeze.
    // Zero: not deployed yet.
    private const int FreezeDuration = 2;
    private const int CooldownDuration = 2;

    public override bool ProcessMessage(GameMessage Message)
    {
        if (Owner == null || Owner.Owner == null || Message == null)
        {
            return false;
        }

        if (Message.Action == GameEvent.CREATURE_DEPLOYED && Message.Creature == Owner)
        {
            StoredValue = CooldownDuration;
            return true;
        }

        if (Message.Action != GameEvent.START_TURN || StoredValue == 0)
        {
            return false;
        }

        if (StoredValue > 0)
        {
            StoredValue--;
            if (StoredValue == 0)
            {
                StoredValue = -FreezeDuration;
            }
        }
        else
        {
            StoredValue++;
            if (StoredValue == 0)
            {
                StoredValue = CooldownDuration;
            }
        }

        return true;
    }

    public static bool IsHandFrozen(PlayerState player)
    {
        return IsEffectActiveFor(player, freezeOpponentHand: true);
    }

    public static bool IsDrawBlocked(PlayerState player)
    {
        return IsEffectActiveFor(player, freezeOpponentHand: false);
    }

    private static bool IsEffectActiveFor(PlayerState affectedPlayer, bool freezeOpponentHand)
    {
        if (affectedPlayer == null)
        {
            return false;
        }

        DWGame game = Singleton<DWGame>.Instance;
        if (game == null || game.CurrentBoardState == null)
        {
            return false;
        }

        BoardState board = game.CurrentBoardState;
        PlayerState[] owners =
        {
            board.GetPlayerState(PlayerType.User),
            board.GetPlayerState(PlayerType.Opponent)
        };

        foreach (PlayerState owner in owners)
        {
            if (owner == null)
            {
                continue;
            }

            foreach (LaneState lane in owner.Lanes)
            {
                CreatureState creature = lane.Creature;
                if (creature == null)
                {
                    continue;
                }

                foreach (AbilityState ability in creature.Abilities)
                {
                    Passive_FrostcrownAvalancheetah passive = ability as Passive_FrostcrownAvalancheetah;
                    if (passive == null || passive.StoredValue >= 0 || passive.Owner == null || passive.Owner.Owner == null)
                    {
                        continue;
                    }

                    PlayerState targetPlayer = freezeOpponentHand ? passive.Owner.Owner.Opponent : passive.Owner.Owner;
                    if (targetPlayer == affectedPlayer)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }
}
