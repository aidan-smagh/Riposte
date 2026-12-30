using UnityEngine;

public class AerialAttackState : IFighterState
{
    MoveData move;
    int phaseFrame = 0;
    private float horizontalInputDampening = 0.75f;

    private enum AttackPhase { Startup, Active, Endlag }
    private AttackPhase phase;

    public AerialAttackState(MoveData move)
    {
        this.move = move;
    }

    public void Enter(FighterController fc)
    {
        //fc.DebugColor(Color.white);
        fc.canTurn = false;

        fc.fighter.ClearHitTargets();
        fc.animator.Play(move.moveName, 0, 0f);
        //fc.clearVelocity();

        SetPhase(fc, AttackPhase.Startup);
    }

    public void Tick(FighterController fc)
    {
        fc.ApplyKnockbackDecay();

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

        switch(phase)
        {
            case AttackPhase.Startup:
                if (phaseFrame >= move.startupTime)
                {
                    fc.DebugColor(Color.white);
                    foreach (int i in move.hitboxIndices)
                    {
                        fc.hitboxes[i].Activate(move);
                    }

                    if (move.velocityX != 0f || move.velocityY != 0f)
                    {
                        float dir = fc.facingRight ? 1f : -1f;
                        fc.velocity = new Vector3(move.velocityX * dir, move.velocityY, 0f);
                    }

                    SetPhase(fc, AttackPhase.Active);
                }
                break;
            
            case AttackPhase.Active:
                if (phaseFrame >= move.activeTime)
                {
                    fc.DebugColor(Color.magenta);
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
                    if (move.sendToFreefall)
                        fc.ChangeState(new FreefallState());
                    else
                        fc.ChangeState(new AirborneState(fc.facingRight));
                    return;
                }
                break;
        }
        phaseFrame++;

        if (fc.IsGrounded && fc.velocity.y <= 0f)
        {
            fc.ChangeState(new GroundedState());
            return;
        }

    }

    public void Exit(FighterController fc)
    {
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

    private void SetPhase(FighterController fc, AttackPhase newPhase)
    {
        phase = newPhase;
        phaseFrame = 0;
    }
}