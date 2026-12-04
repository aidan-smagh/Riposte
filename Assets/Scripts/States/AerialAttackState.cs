using UnityEngine;

public class AerialAttackState : IFighterState
{
    MoveData move;
    int startupFrames;
    int activeFrames;
    int endLagFrames;
    int currentFrameCount = 0;
    private float horizontalInputDampening = 0.75f;

    public AerialAttackState(MoveData move)
    {
        this.move = move;
        this.startupFrames = move.startupTime;
        this.activeFrames = move.activeTime;
        this.endLagFrames = move.endLag;
    }

    public void Enter(FighterController fc)
    {
        fc.DebugColor(Color.white);
        fc.canTurn = false;

        fc.fighter.ClearHitTargets();
        fc.animator.Play(move.moveName, 0, 0f);
        fc.clearVelocity();
    }

    public void Tick(FighterController fc)
    {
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

        if (currentFrameCount < startupFrames) 
        {
            currentFrameCount++;
            return;
        }
        else if (currentFrameCount == startupFrames)
        {
            foreach (int i in move.hitboxIndices)
            {
                Debug.Log("activating hitboxes");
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
            fc.ChangeState(new AirborneState(fc.facingRight));
            return;
        }

        if (fc.IsGrounded && fc.velocity.y <= 0f)
        {
            fc.ChangeState(new GroundedState());
            return;
        }

        currentFrameCount++;
    }

    public void Exit(FighterController fc)
    {
        fc.velocity.x = 0f;
        fc.velocity.y = -5f;
        fc.currentJumps = fc.fighter.moveSet.numJumps;
        fc.canTurn = true;
        foreach (int i in move.hitboxIndices)
        {
            fc.hitboxes[i].Deactivate(move);
        }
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