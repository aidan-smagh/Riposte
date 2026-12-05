using UnityEngine;
using UnityEngine.InputSystem;

public class RollState : IFighterState
{
    private float rollSpeed;

    private Vector3 startPos;
    private Vector3 endPos;

    private float elapsed;
    private float direction;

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

        rollSpeed = fc.fighter.moveSet.rollSpeed;

        fc.fighter.isInvulnerable = true;
    }

    public void Tick(FighterController fc)
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / rollSpeed);

        Vector3 newPos = Vector3.Lerp(startPos, endPos, t);
        fc.Controller.enabled = false;
        fc.transform.position = newPos;
        fc.Controller.enabled = true;

        if (t >= 1f)
        {
            fc.ChangeState(new GroundedState());
            return;
        }
    }

    public void Exit(FighterController fc)
    {
        fc.fighter.isInvulnerable = false;
    }
}