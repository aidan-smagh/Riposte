using UnityEngine;
using UnityEngine.InputSystem;

public class GrabbedState : IFighterState
{
    int inputsNeeded;
    int currentInputs;

    float grabOffset;
    FighterController grabbingFighter;

    public GrabbedState(FighterController grabbingFighter)
    {
        this.grabbingFighter = grabbingFighter;
    }

    public void Enter(FighterController fc)
    {
        fc.DebugColor(Color.pink);

        fc.isGrabbed = true;

        Vector3 grabbingPos = grabbingFighter.transform.position;
        Vector3 grabbedPos = grabbingPos;
        grabOffset = grabbingFighter.facingRight ? 1f : -1f;

        grabbedPos.x = grabbingPos.x + grabOffset;

        fc.TurnedAround(!grabbingFighter.facingRight);
        fc.facingRight = !grabbingFighter.facingRight;

        fc.Controller.enabled = false;
        fc.transform.position = grabbedPos;
        fc.Controller.enabled = true;

        inputsNeeded = Mathf.Max((int)fc.GetComponent<Fighter>().currentPercent, 5);
    }

    public void Tick(FighterController fc)
    {
        if (fc.Input.AttackPressed)
        {
            currentInputs += 1;
        }

        if (currentInputs >= inputsNeeded)
        {
            fc.ChangeState(new GroundedState());
            grabbingFighter.ChangeState(new GroundedState());
        }
    }

    public void Exit(FighterController fc)
    {
        fc.isGrabbed = false;
    }
}