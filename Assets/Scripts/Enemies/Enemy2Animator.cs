
using UnityEngine;

/// <summary>
/// Maneja las animaciones del Enemy2 (Tanque) - tiene Bite, un solo ataque.
/// </summary>
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
public class Enemy2Animator : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private static readonly int SpeedParam    = Animator.StringToHash("Speed");
    private static readonly int IsDeadParam   = Animator.StringToHash("IsDead");
    private static readonly int IsHurtParam   = Animator.StringToHash("IsHurt");
    private static readonly int IsAttackParam = Animator.StringToHash("IsAttack");
    private static readonly int IsBiteParam   = Animator.StringToHash("IsBite");
    private static readonly int IsJumpParam   = Animator.StringToHash("IsJump");

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb   = GetComponent<Rigidbody2D>();
        sr   = GetComponentInChildren<SpriteRenderer>();
    }

    void Update()
    {
        float absSpeed = Mathf.Abs(rb.linearVelocity.x);
        anim.SetFloat(SpeedParam, absSpeed);
        anim.SetBool(IsJumpParam, rb.linearVelocity.y > 0.5f);

        if (sr != null)
        {
            if (rb.linearVelocity.x > 0.1f) sr.flipX = false;
            else if (rb.linearVelocity.x < -0.1f) sr.flipX = true;
        }
    }

    public void TriggerHurt()  { StartCoroutine(PlayHurt()); }
    public void TriggerDead()  { anim.SetBool(IsDeadParam, true); }
    public void TriggerBite()  { StartCoroutine(PlayBite()); }
    public void TriggerAttack() { StartCoroutine(PlayAttack()); }

    System.Collections.IEnumerator PlayHurt()
    {
        anim.SetBool(IsHurtParam, true);
        yield return new WaitForSeconds(0.2f);
        anim.SetBool(IsHurtParam, false);
    }

    System.Collections.IEnumerator PlayAttack()
    {
        anim.SetBool(IsAttackParam, true);
        // Attack1: 6 frames a 10 samples = 0.6s
        yield return new WaitForSeconds(0.6f);
        anim.SetBool(IsAttackParam, false);
    }

    System.Collections.IEnumerator PlayBite()
    {
        anim.SetBool(IsBiteParam, true);
        // Bite: 11 frames
        yield return new WaitForSeconds(1.1f);
        anim.SetBool(IsBiteParam, false);
    }
}
