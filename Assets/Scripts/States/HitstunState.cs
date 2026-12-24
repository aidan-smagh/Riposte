using UnityEngine;

public class HitstunState : IFighterState
{
    public void Enter(FighterController fc)
    {
        fc.DebugColor(Color.red);
        fc.canTurn = false;
    }

    public void Tick(FighterController fc)
    {
        HandleMove(fc);

        if (fc.fighter.hitstunFramesRemaining <= 0) 
        {
            fc.ChangeState(new AirborneState(fc.facingRight));
            return;
        }

        fc.fighter.hitstunFramesRemaining--;

        fc.ApplyKnockbackDecay();
        
        if (fc.IsGrounded && fc.velocity.y + fc.fighter.knockbackVelocity.y <= 0f)
        {
            fc.ChangeState(new GroundedState());
            return;
        }
    }

    public void Exit(FighterController fc)
    {
        fc.fighter.hitstunFramesRemaining = 0;
    }

    private void HandleMove(FighterController fc)
    {
        fc.velocity.y += fc.fighter.gravity * fc.fighter.moveSet.fallSpeed * Time.deltaTime;

        Vector3 knockback = fc.fighter.knockbackVelocity;
        fc.Controller.Move((fc.velocity + knockback) * Time.deltaTime);
    }
}