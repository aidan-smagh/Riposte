using UnityEngine;

public class GroundedAttackState : IFighterState
{
    MoveData move;
    int startupFrames;
    int activeFrames;
    int endLagFrames;
    int currentFrameCount = 0;
    
    int maxChargeFrames = 60;
    int currentChargeFrames = 0;

    public GroundedAttackState(MoveData move)
    {
        this.move = move;
        this.startupFrames = move.startupTime;
        this.activeFrames = move.activeTime;
        this.endLagFrames = move.endLag;
    }

    public void Enter(FighterController fc)
    {
        fc.DebugColor(Color.black);
        fc.canMove = false;

        fc.fighter.ClearHitTargets();
        fc.animator.Play(move.moveName, 0, 0f);
        fc.clearVelocity();
    }

    public void Tick(FighterController fc)
    {
        if (fc.Input.SmashHeld && currentChargeFrames < maxChargeFrames && move.moveType == MoveData.MoveType.Smash)
        {
            fc.animator.speed = 0;
            //other logic for scaling damage goes here
            float percentCharged = (float)currentChargeFrames / (float)maxChargeFrames;
            fc.fighter.smashAttackIncrease = Mathf.Lerp(1f, 1.4f, percentCharged);
            Debug.Log(fc.fighter.smashAttackIncrease);
            
            currentChargeFrames++;
            return;
        }
        else fc.animator.speed = 1;

        if (currentFrameCount < startupFrames) 
        {
            currentFrameCount++;
            return;
        }
        else if (currentFrameCount == startupFrames)
        {
            foreach (int i in move.hitboxIndices)
            {
                fc.hitboxes[i].Activate(move);
            }
        }
        else if (currentFrameCount == activeFrames)
        {
            foreach (int i in move.hitboxIndices)
            {
                fc.hitboxes[i].Deactivate(move);
            }
        }
        else if (currentFrameCount >= endLagFrames)
        {
            fc.ChangeState(new GroundedState());
            return;
        }

        currentFrameCount++;
    }

    public void Exit(FighterController fc)
    {
        fc.fighter.smashAttackIncrease = 0f;
        fc.animator.speed = 1;
    }
}