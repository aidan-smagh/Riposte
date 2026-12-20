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
        if (!fighterOnLedge)
        {
            FighterController fc = other.GetComponent<FighterController>();
            if (fc == null) return;

            fighterOnLedge = other.gameObject;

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

            fc.ChangeState(new OnLedgeState(ledgeHangPosition, getUpPosition, side, this));
        }
        else
        {
            //ledge trump logic
            return;
        }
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
