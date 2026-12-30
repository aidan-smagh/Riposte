using UnityEngine;

public class FreefallState : IFighterState
{
    private const float horizontalInputDampening = 0.5f;
    private const float fallSpeedDampening = 0.5f;


    public void Enter(FighterController fc)
    {
        fc.DebugColor(Color.cyan);
    }

    public void Tick(FighterController fc)
    {
        if (fc.Input.FastFallPressed)
        {  
            float currentGravity = fc.velocity.y < 0 ? fc.fighter.gravity * fc.fighter.moveSet.fallMultiplier : fc.fighter.gravity;
            currentGravity *= fallSpeedDampening;
            fc.velocity.y += currentGravity * Time.deltaTime;
        } 
        else
        {
            fc.velocity.y += fc.fighter.gravity * fc.fighter.moveSet.fallSpeed * Time.deltaTime * fallSpeedDampening;
        }

        HandleMove(fc);

        if (fc.IsGrounded && fc.velocity.y <= 0f)
        {
            fc.ChangeState(new GroundedState());
            return;
        }
    }

    public void Exit(FighterController fc)
    {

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