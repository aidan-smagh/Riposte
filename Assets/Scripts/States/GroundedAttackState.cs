using UnityEngine;

public class GroundedAttackState : IFighterState
{
    MoveData move;
    int startupFrames;
    int activeFrames;
    int endLagFrames;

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
    }

    public void Exit(FighterController fc)
    {

    }
}