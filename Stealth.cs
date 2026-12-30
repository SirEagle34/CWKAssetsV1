public class Stealth : StatusState
{
    private bool mInvisible;

    protected override void OnEnable()
    {
        mInvisible = false;
        base.Target.HasStealth = true;
    }

    public override void ProcessMessage(GameMessage Message)
    {
        if (base.Target == null || mInvisible ||
            Message.Action != GameEvent.DAMAGE_CREATURE ||
            Message.Creature != base.Target || Message.Amount <= 0)
        {
            return;
        }

        // The first successful damage hit each turn makes the creature invisible.
        mInvisible = true;
        ReportStatusAction(GameEvent.STATUS_ACTION_STEALTH);
    }

    public override bool Dodge(AttackCause attackCause)
    {
        return Dodge(attackCause, AttackBase.STR);
    }

    public override bool Dodge(AttackCause attackCause, AttackBase attackBase)
    {
        if (base.Target == null || IsSuspended)
        {
            return false;
        }

        // Drag attacks and counters cancel Stealth instead of being dodged.
        if (attackCause == AttackCause.Drag || attackCause == AttackCause.Counter)
        {
            Disable();
            return false;
        }

        // While invisible, magic attacks can still deal damage.
        if (mInvisible && attackBase == AttackBase.INT)
        {
            return false;
        }

        // Once the first hit has landed this turn, block further non-magic hits.
        if (mInvisible)
        {
            ReportStatusAction(GameEvent.STATUS_ACTION_STEALTH);
            return true;
        }

        return false;
    }

    protected override void OnStartTurn(PlayerState WhichPlayer)
    {
        if (base.Target != null && WhichPlayer == base.Target.Owner)
        {
            // Stealth becomes vulnerable again at the start of its owner's turn.
            mInvisible = false;
        }
    }

    protected override void OnDisable()
    {
        if (base.Target != null)
        {
            base.Target.HasStealth = false;
        }
        mInvisible = false;
    }

    public override void Clean()
    {
        base.Clean();
        mInvisible = false;
    }
}
