using UnityEngine;

public class GrabHitbox : MonoBehaviour
{
    FighterController grabbingFighter;
    FighterController grabbedFighter;

    void OnTriggerEnter(Collider other)
    {
        if (other.transform.root == transform.root) return;

        grabbingFighter = this.GetComponentInParent<FighterController>();
        grabbedFighter = other.GetComponentInParent<FighterController>();

        grabbingFighter.grabHitbox.SetActive(false);

        grabbingFighter.grabbedFighter = grabbedFighter;

        grabbingFighter.ChangeState(new GrabbingState());
        grabbedFighter.ChangeState(new GrabbedState(grabbingFighter));
        return;
    }
}