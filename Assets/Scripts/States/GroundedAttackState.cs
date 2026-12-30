using UnityEngine;

public class GroundedAttackState : IFighterState
{
    MoveData move;
    int startupFrames;
    int activeFrames;
    int endLagFrames;
    int phaseFrame = 0;
    
    int maxChargeFrames = 60;
    int currentChargeFrames = 0;

    private enum AttackPhase { Startup, Active, Endlag }
    private AttackPhase phase;

    public GroundedAttackState(MoveData move)
    {
        this.move = move;
        this.startupFrames = move.startupTime;
        this.activeFrames = move.activeTime;
        this.endLagFrames = move.endLag;
    }

    public void Enter(FighterController fc)
    {
        //fc.DebugColor(Color.black);
        fc.canMove = false;

        fc.fighter.ClearHitTargets();
        fc.animator.Play(move.moveName, 0, 0f);
        fc.clearVelocity();

        SetPhase(fc, AttackPhase.Startup);
    }

    public void Tick(FighterController fc)
    {
        if (fc.Input.SmashHeld && currentChargeFrames < maxChargeFrames && move.moveType == MoveData.MoveType.Smash)
        {
            fc.animator.speed = 0;
            //other logic for scaling damage goes here
            float percentCharged = (float)currentChargeFrames / (float)maxChargeFrames;
            fc.fighter.smashAttackIncrease = Mathf.Lerp(1f, 1.4f, percentCharged);
            
            currentChargeFrames++;
            return;
        }
        else fc.animator.speed = 1;

        switch(phase)
        {
            case AttackPhase.Startup:
                if (phaseFrame >= move.startupTime)
                {
                    foreach (int i in move.hitboxIndices)
                    {
                        fc.hitboxes[i].Activate(move);
                    }
                    SetPhase(fc, AttackPhase.Active);
                }
                break;

            case AttackPhase.Active:
                if (phaseFrame >= move.activeTime)
                {
                    fc.DebugColor(Color.white);
                    foreach (int i in move.hitboxIndices)
                    {
                        fc.hitboxes[i].Deactivate(move);
                    }
                    SetPhase(fc, AttackPhase.Endlag);
                }
                break;

            case AttackPhase.Endlag:
                if (phaseFrame >= move.endLag)
                {
                    fc.ChangeState(new GroundedState());
                }
                break;
        }

        phaseFrame++;
    }

    public void Exit(FighterController fc)
    {
        fc.fighter.smashAttackIncrease = 1f;
        fc.animator.speed = 1;
    }

    private void SetPhase(FighterController fc, AttackPhase newPhase)
    {
        phase = newPhase;
        phaseFrame = 0;
    }
}