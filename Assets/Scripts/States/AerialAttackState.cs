using UnityEngine;

public class AerialAttackState : IFighterState
{
    MoveData move;
    private float horizontalInputDampening = 0.75f;

    public AerialAttackState(MoveData move)
    {
        this.move = move;
    }

    public void Enter(FighterController fc)
    {
        fc.DebugColor(Color.white);
        fc.canTurn = false;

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
        Debug.Log(move);

        if (fc.IsGrounded && fc.velocity.y <= 0f)
        {
            fc.ChangeState(new GroundedState());
            return;
        }

        if (fc.Input.FastFallPressed)
        {  
            float currentGravity = fc.velocity.y < 0 ? fc.fighter.gravity * fc.fighter.moveSet.fallMultiplier : fc.fighter.gravity;
            fc.velocity.y += currentGravity * Time.deltaTime;
        } 
        else
        {
            fc.velocity.y += fc.fighter.gravity * fc.fighter.moveSet.fallSpeed * Time.deltaTime;
        }

        HandleMove(fc);
    }

    public void Exit(FighterController fc)
    {
        fc.velocity.x = 0f;
        fc.velocity.y = -5f;
        fc.currentJumps = fc.fighter.moveSet.numJumps;
        fc.canTurn = true;
    }

    private void HandleMove(FighterController fc)
    {
        float target = fc.HorizontalInput * horizontalInputDampening * fc.fighter.moveSet.airSpeed;
        if (Mathf.Abs(fc.HorizontalInput) > 0.2f)
            fc.velocity.x = Mathf.MoveTowards(fc.velocity.x, target, fc.fighter.moveSet.airAccel * Time.deltaTime);
        Vector3 knockback = new Vector3(fc.fighter.knockbackVelocity.x, fc.fighter.knockbackVelocity.y, 0f);
        fc.Controller.Move((fc.velocity + knockback) * Time.deltaTime);
    }
}