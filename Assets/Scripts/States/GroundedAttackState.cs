using UnityEngine;

public class GroundedAttackState : IFighterState
{
    MoveData move;

    public GroundedAttackState(MoveData move)
    {
        this.move = move;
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