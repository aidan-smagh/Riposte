using UnityEngine;

public class OnLedgeState : IFighterState
{
    private readonly Transform ledgePoint;
    private readonly Transform getUpPosition;
    private readonly LedgeContact.Side side;

    private LedgeContact lc;

    private int currentLockInputFrames;
    private const int inputLockFrames = 20;

    private int invulnerabilityTimer = 60;
    private int currentInvulnerabilityTime = 0;

    public OnLedgeState(Transform ledgePoint, Transform getUpPosition, LedgeContact.Side side, LedgeContact lc)
    {
        this.ledgePoint = ledgePoint;
        this.getUpPosition = getUpPosition;
        this.side = side;
        this.lc = lc;
    }
    public void Enter(FighterController fc)
    {
        fc.currentJumps = fc.fighter.moveSet.numJumps;
        currentLockInputFrames = 0;
        fc.velocity = Vector3.zero;
        fc.DebugColor(Color.orange);
        fc.Controller.enabled = false;
        bool faceRight = side == LedgeContact.Side.Left;
        Vector2 offset = fc.fighter.moveSet.ledgeHangOffset;

        Vector3 pos = ledgePoint.position;
        pos.x += faceRight ? offset.x : -offset.x;
        pos.y += offset.y;
        pos.z = 0f;
        fc.transform.position = pos;
        fc.Controller.enabled = true;

        fc.facingRight = faceRight;
        fc.TurnedAround(faceRight);

        fc.canTurn = false;
        fc.fighter.isInvulnerable = true;

        fc.animator.Play("LedgeHang", 0, 0f);
    }

    public void Tick(FighterController fc)
    {
        if (currentInvulnerabilityTime > invulnerabilityTimer) fc.fighter.isInvulnerable = false;

        if (currentLockInputFrames < inputLockFrames)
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
            fc.fighter.currentRollCooldown = 0;
            fc.Controller.enabled = false;
            Vector3 pos = getUpPosition.position;
            pos.z = 0f;
            fc.transform.position = pos;
            fc.Controller.enabled = true;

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
        bool getUpPressed = side == LedgeContact.Side.Right
            ? fc.Input.Move.x < -fc.fighter.getUpThreshold
            : fc.Input.Move.x > fc.fighter.getUpThreshold;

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
        currentInvulnerabilityTime++;
    }

    public void Exit(FighterController fc)
    {
        fc.fighter.isInvulnerable = false;
        lc.fighterOnLedge = null;
        fc.canTurn = true;
    }
}