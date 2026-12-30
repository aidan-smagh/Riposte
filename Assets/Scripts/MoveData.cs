using UnityEngine;

[CreateAssetMenu(fileName = "NewMove", menuName = "Fighter/Move")]
public class MoveData : ScriptableObject
{
    public enum MoveType{ Smash, Tilt, Aerial, DashAttack, Throw, Special, Jab, Other }
    [System.NonSerialized] public int animationHash;
    public void OnEnable() => animationHash = Animator.StringToHash(moveName);

    public string moveName;
    public MoveType moveType;

    [Header("Knockback")]
    public float damage;
    public float knockbackScaling;
    public float baseKnockback;
    public float launchAngle;

    [Header("Timing")]
    public int startupTime;
    public int activeTime;
    public int endLag;
    public int hitstunInflicted;

    [Header("Hitbox")]
    public int[] hitboxIndices;

    [Header("Animation")]
    public AnimationClip animationClip;

    [Header("SelfMovement")]
    public float velocityX;
    public float velocityY;

    [Header("Extra")]
    public bool sendToFreefall;
}