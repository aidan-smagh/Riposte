using UnityEngine;

public class GroundedAttackState : IFighterState
{
    MoveData move;
    int startupFrames;
    int activeFrames;
    int endLagFrames;
    int currentFrameCount = 0;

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

        foreach (int i in move.hitboxIndices)
        {
            fc.hitboxes[i].Activate(move);
        }
        fc.fighter.ClearHitTargets();
        fc.animator.Play(move.moveName, 0, 0f);
        fc.clearVelocity();
    }

    public void Tick(FighterController fc)
    {
        Debug.Log("here");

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

    }
}