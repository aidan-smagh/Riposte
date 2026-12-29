using UnityEngine;

public class LedgeContact : MonoBehaviour
{
    public GameObject fighterOnLedge;
    [SerializeField] Transform leftLedgeHang;
    [SerializeField] Transform rightLedgeHang;
    [SerializeField] Transform leftGetUpPosition;
    [SerializeField] Transform rightGetUpPosition;

    public enum Side { Left, Right }
    [SerializeField] Side side;

    Transform getUpPosition;
    Transform ledgeHangPosition;

    void OnTriggerEnter(Collider other)
    {
        FighterController fc = other.GetComponent<FighterController>();

        if (fc == null) return;
        if (other.gameObject == fighterOnLedge) return;
        
        if (side == Side.Left)
        {
            getUpPosition = leftGetUpPosition;
            ledgeHangPosition = leftLedgeHang;
            fc.facingRight = true;
        }
        else
        {
            getUpPosition = rightGetUpPosition;
            ledgeHangPosition = rightLedgeHang;
            fc.facingRight = false;
        }

        if (fighterOnLedge)
        {
            Fighter trumped = fighterOnLedge.GetComponent<Fighter>();
            fc.fighter.CalculateMoveHit(trumped, trumped.moveSet.ledgeTrump, false);
        }

        fighterOnLedge = other.gameObject;
        fc.ChangeState(new OnLedgeState(ledgeHangPosition, getUpPosition, side, this));
        return;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject == fighterOnLedge)
        {
            fighterOnLedge = null;
        }
    }
}
