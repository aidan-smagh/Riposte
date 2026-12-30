using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class GroundedState : IFighterState
{
    private enum LocomotionState { Idle, Walking, Running, TurnAround, None }
    private LocomotionState currentLocomotion = LocomotionState.Idle;

    private enum GroundAttack { ForwardSmash, DownSmash, UpSmash, ForwardTilt, UpTilt, DownTilt, Jab, DashAttack }

    private const float walkThreshold = 0.01f;
    private const float runThreshold = 0.5f;

    private bool isFacingRight = true;

    private bool jumpQueued;
    private int jumpQueueFrames;
    private const int shortHopWindow = 8;

    private const int blockCooldown = 30;
    private int currentBlockCooldown = 0;

    private const int rollEndlag = 12;

    LocomotionState targetLocomotion;

    public void Enter(FighterController fc)
    {
        fc.DebugColor(Color.green);
        currentLocomotion = LocomotionState.None;
        fc.fighter.moveSet.numJumps = 1;
        fc.fighter.knockbackVelocity = Vector2.zero;
        fc.canTurn = true;
        fc.canMove = true;

        fc.velocity.y = -5f;
        fc.velocity.x = 0f;
        fc.currentJumps = fc.fighter.moveSet.numJumps;
    }

    public void Tick(FighterController fc)
    {
        HandleMove(fc);

        float horizontalInput = Mathf.Abs(fc.HorizontalInput);

        bool turnedAround = fc.facingRight != isFacingRight;
        isFacingRight = fc.facingRight;

        if (turnedAround)
        {
            targetLocomotion = LocomotionState.TurnAround;
        }
        else if (horizontalInput <= walkThreshold)
        {
            targetLocomotion = LocomotionState.Idle;
        }
        else if (horizontalInput < runThreshold)
        {
            targetLocomotion = LocomotionState.Walking;
        }
        else
        {
            targetLocomotion = LocomotionState.Running;
        }

        if (targetLocomotion != currentLocomotion)
        {
            currentLocomotion = targetLocomotion;
            var overrideController = fc.animator.runtimeAnimatorController as AnimatorOverrideController;

            switch (currentLocomotion)
            {
                case LocomotionState.Idle:
                    fc.animator.Play("Idle", 0, 0f);
                    break;
                case LocomotionState.Walking:
                    fc.animator.Play("Walk", 0, 0f);
                    break;
                case LocomotionState.Running:
                    fc.animator.Play("Run", 0, 0f);
                    break;
                case LocomotionState.TurnAround:
                    fc.TurnedAround(isFacingRight);
                    break;
            }
        }

        if (fc.velocity.y < 0)
        {
            fc.currentJumps = fc.fighter.moveSet.numJumps;
        }

        if (!jumpQueued && fc.Input.JumpPressed && fc.currentJumps > 0)
        {
            jumpQueued = true;
            jumpQueueFrames = 0;
        }

        if (jumpQueued)
        {
            jumpQueueFrames++;
            bool released = !fc.Input.JumpPressed;
            if (released || jumpQueueFrames >= shortHopWindow)
            {
                float jumpHeight = fc.fighter.moveSet.jumpHeight;
                if (released) jumpHeight *= 0.5f;
                fc.velocity.y = Mathf.Sqrt(jumpHeight * -2f * fc.fighter.gravity);
                fc.animator.Play("Jump", 0, 0f);
                jumpQueued = false;
            }
        }

        if (fc.Input.AttackPressed)
        {
            MoveData move = fc.fighter.moveSet.groundAttacks[(int)AttackLookup(fc.Input.Move, fc)];
            fc.ChangeState(new GroundedAttackState(move));
            return;
        }

        if (fc.Input.SpecialPressed)
        {
            MoveData move = fc.fighter.moveSet.specials[(int)fc.SpecialLookup(fc.Input.Move, fc)];
            if (move.velocityY > 0f) fc.ChangeState(new AerialAttackState(move));
            else fc.ChangeState(new GroundedAttackState(move));
            return;
        }

        if (fc.Input.GrabPressed)
        {
            EnableGrabHitbox(fc);
            fc.StartCoroutine(DisableHitboxCoroutine(fc));
            return;
        }

        if (fc.Input.BlockHeld && Mathf.Abs(fc.Input.Move.x) < fc.fighter.rollThreshold && currentBlockCooldown > blockCooldown)
        {
            currentBlockCooldown = 0;
            fc.ChangeState(new BlockState());
            return;
        }
        else if (fc.Input.BlockHeld && Mathf.Abs(fc.Input.Move.x) > fc.fighter.rollThreshold && fc.fighter.currentRollCooldown >= fc.fighter.rollCooldown)
        {
            fc.fighter.currentRollCooldown = 0;
            fc.ChangeState(new RollState(fc.Input.Move.x));
            return;
        }

        if (!fc.IsGrounded)
        {
            fc.ChangeState(new AirborneState(isFacingRight));
            return;
        }

        if (fc.Input.FastFallPressed && fc.TryGetPlatform(out Collider platform))
        {
            fc.DropThrough(platform);
        }

        fc.fighter.currentRollCooldown++;
        currentBlockCooldown++;
        fc.fighter.currentRollEndlag++;
    }

    public void Exit(FighterController fc)
    {

    }

    private void HandleMove(FighterController fc)
    {   
        if (fc.fighter.currentRollEndlag < rollEndlag) return;
        if (!fc.canMove) return;
        Vector3 inputMovement = new Vector3(fc.HorizontalInput, 0, 0) * fc.fighter.moveSet.runSpeed;
        Vector3 knockback = new Vector3(fc.fighter.knockbackVelocity.x, fc.fighter.knockbackVelocity.y, 0f);
        Vector3 motion = inputMovement + fc.velocity + knockback;
        fc.Controller.Move(motion * Time.deltaTime);
    }

    public void EnableGrabHitbox(FighterController fc)
    {
        fc.grabHitbox.SetActive(true);
    }

    IEnumerator DisableHitboxCoroutine(FighterController fc)
    {
        yield return new WaitForSeconds(0.5f);
        fc.grabHitbox.SetActive(false);
    }

    private GroundAttack AttackLookup(Vector2 attackInput, FighterController fc)
    {
        float relX = attackInput.x * (fc.facingRight ? 1f : -1f);
        const float jabThreshold = 0.1f;
        const float threshold = 0.6f;

        if (Mathf.Abs(attackInput.y) < jabThreshold && Mathf.Abs(attackInput.x) < jabThreshold) return GroundAttack.Jab;

        //if fighter is running and attacks, dash attack

        if (Mathf.Abs(attackInput.y) > Mathf.Abs(attackInput.x))
        {
            if (attackInput.y > 0) return Mathf.Abs(attackInput.y) > threshold ? GroundAttack.UpSmash : GroundAttack.UpTilt;
            return Mathf.Abs(attackInput.y) > threshold ? GroundAttack.DownSmash : GroundAttack.DownTilt;
        }
        return relX > threshold ? GroundAttack.ForwardSmash : GroundAttack.ForwardTilt;
    }
}