using UnityEngine;

public class AIController : MonoBehaviour
{
    public AIFighterInput aiInput;
    public FighterController fc;

    float attackTimer = 0;

    void Awake()
    {
        fc = GetComponent<FighterController>();
    }

    void Start()
    {
        aiInput = fc.Input as AIFighterInput;

        if (aiInput != null)
            aiInput.Move = new Vector2(-0.3f, 0f);
    }

    void FixedUpdate()
    {
        aiInput.ClearPressed();

        attackTimer += Time.deltaTime;

        if (fc.isGrabbed)
        {
            aiInput.PressAttack();
        }

        if (attackTimer >= 2f)
        {
            aiInput.Move = new Vector2(-1f, 0f);
            aiInput.PressAttack();
            //aiInput.PressGrab();
            attackTimer = 0f;
        }
    }
}