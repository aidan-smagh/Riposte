using UnityEngine;

public class GrabHitbox : MonoBehaviour
{
    FighterController fc;
    FighterController grabbedFighter;

    void OnTriggerEnter(Collider other)
    {
        if (other.transform.root == transform.root) return;

        fc = this.GetComponentInParent<FighterController>();
        grabbedFighter = other.GetComponentInParent<FighterController>();

        fc.grabbedFighter = grabbedFighter;

        fc.ChangeState(new GrabbingState());
        grabbedFighter.ChangeState(new GrabbedState(grabbedFighter.transform.position));
        return;
    }
}