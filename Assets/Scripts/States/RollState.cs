using UnityEngine;
using UnityEngine.InputSystem;

public class RollState : IFighterState
{
    private Vector3 startPos;
    private Vector3 endPos;

    private float elapsed;
    private float direction;

    private int currentLockInputFrames;
    private const int inputLockFrames = 20;

    private int currentRollTime = 0;

    public RollState(float direction)
    {
        this.direction = direction;
    }

    public void Enter(FighterController fc)
    {
        fc.DebugColor(Color.white);
        fc.velocity = Vector3.zero;
        elapsed = 0f;

        startPos = fc.transform.position;
        direction = direction > 0 ? 1f : -1f;
        endPos = startPos + Vector3.right * (direction * fc.fighter.moveSet.rollDistance);

        fc.fighter.isInvulnerable = true;
        fc.fighter.currentRollEndlag = 0;
    }

    public void Tick(FighterController fc)
    {
        float elapsed = currentRollTime / fc.fighter.moveSet.rollTime;
        Vector3 newPos = Vector3.Lerp(startPos, endPos, elapsed);
        fc.Controller.enabled = false;
        fc.transform.position = newPos;
        fc.Controller.enabled = true;

        if (currentRollTime > fc.fighter.moveSet.rollTime)
        {
            fc.ChangeState(new GroundedState());
            return;
        }
        currentRollTime++;
    }

    public void Exit(FighterController fc)
    {
        fc.fighter.isInvulnerable = false;
    }
}