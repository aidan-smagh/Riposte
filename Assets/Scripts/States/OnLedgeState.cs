using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class OnLedgeState : IFighterState
{
    private readonly Transform ledgePoint;
    private readonly Transform getUpPosition;
    private readonly LedgeContact.Side side;

    private int currentLockInputFrames;
    private int maxLockInputFrames = 20;

    bool onRightSide;

    public OnLedgeState(Transform ledgePoint, Transform getUpPosition, LedgeContact.Side side)
    {
        this.ledgePoint = ledgePoint;
        this.getUpPosition = getUpPosition;
        this.side = side;
    }
    public void Enter(FighterController fc)
    {
        currentLockInputFrames = 0;
        fc.velocity = Vector3.zero;
        fc.DebugColor(Color.orange);
        Vector3 pos = ledgePoint.position;
        pos.z = 0f;
        fc.transform.position = pos;

        fc.fighter.isInvulnerable = true;

        if (side == LedgeContact.Side.Left)
        {
            fc.TurnedAround(true);
        }
        else
        {
            fc.TurnedAround(false);
        }
    }

    public void Tick(FighterController fc)
    {
        if (currentLockInputFrames <= maxLockInputFrames)
        {
            currentLockInputFrames++;
            return;
        }
        
        if (fc.Input.JumpPressed)
        {
            //play ledge jump animation
            fc.velocity.y = Mathf.Sqrt(fc.fighter.moveSet.jumpHeight * -2f * fc.fighter.gravity);
            fc.ChangeState(new AirborneState(fc.facingRight));
            return;
        }

        else if (fc.Input.FastFallPressed)
        {
            //play ledge drop animation
            fc.ChangeState(new AirborneState(fc.facingRight));
            return;
        }

        else if (fc.Input.BlockHeld)
        {
            //play ledge roll animation;
            Vector3 pos = getUpPosition.position;
            pos.z = 0f;
            fc.transform.position = pos;

            //roll towards the center of the stage
            if (side == LedgeContact.Side.Left)
            {
                fc.ChangeState(new RollState(1f));
                return;
            }
            else
            {
                fc.ChangeState(new RollState(-1f));
                return;
            }
        }
        //get up
        bool getUpPressed = onRightSide
            ? fc.Controls.Player.Move.ReadValue<Vector2>().x < 0
            : fc.Controls.Player.Move.ReadValue<Vector2>().x > 0;

        if (getUpPressed)
        {
            //play get up animation
            fc.velocity = Vector3.zero;
            fc.Controller.enabled = false;
            Vector3 pos = getUpPosition.position;
            pos.z = 0f;
            fc.transform.position = pos;
            fc.Controller.enabled = true;
            fc.ChangeState(new GroundedState());
            return;
        }
    }

    public void Exit(FighterController fc)
    {
        fc.fighter.isInvulnerable = false;
    }
}