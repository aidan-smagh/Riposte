using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class GrabbingState : IFighterState
{
    FighterController grabbedFighter;

    Vector2 throwThreshold = new Vector2(0.6f, 0.6f);
    private enum Throws { UpThrow, DownThrow, ForwardThrow, BackThrow }
    public void Enter(FighterController fc)
    {
        fc.DebugColor(Color.purple);
        grabbedFighter = fc.grabbedFighter;
        fc.canTurn = false;
    }

    public void Tick(FighterController fc)
    {
        if (fc.Input.AttackPressed)
        {
            //pummel
            fc.fighter.CalculateMoveHit(grabbedFighter.fighter, fc.fighter.moveSet.pummel, false);
        }

        if (Mathf.Abs(fc.Input.Move.x) > throwThreshold.x || Mathf.Abs(fc.Input.Move.y) > throwThreshold.y)
        {
            MoveData move = fc.fighter.moveSet.throws[(int)AttackLookup(fc.Input.Move, fc)];
            fc.fighter.CalculateMoveHit(grabbedFighter.fighter, move, false);
            fc.ChangeState(new GroundedState());

            //CHANGE THIS TO THE APPRORIATE STATE ONCE ITS ALL FIGURED OUT
            grabbedFighter.ChangeState(new AirborneState(grabbedFighter.facingRight));
            return;
        }
    }

    public void Exit(FighterController fc)
    {
        
    }

    private Throws AttackLookup(Vector2 attackInput, FighterController fc)
    {
        float relX = attackInput.x * (fc.facingRight ? 1f : -1f);

        const float threshold = 0.6f;

        if (Mathf.Abs(attackInput.y) > Mathf.Abs(attackInput.x))
        {
            return attackInput.y > threshold ? Throws.UpThrow : Throws.DownThrow;
        }
        return relX > threshold ? Throws.ForwardThrow : Throws.BackThrow;
    }
}