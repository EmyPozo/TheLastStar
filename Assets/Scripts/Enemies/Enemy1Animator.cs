using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
public class Enemy1Animator : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private static readonly int SpeedParam    = Animator.StringToHash("Speed");
    private static readonly int IsDeadParam   = Animator.StringToHash("IsDead");
    private static readonly int IsHurtParam   = Animator.StringToHash("IsHurt");
    private static readonly int IsAttackParam = Animator.StringToHash("IsAttack");
    private static readonly int IsScreamParam = Animator.StringToHash("IsScream");
    private static readonly int IsJumpParam   = Animator.StringToHash("IsJump");

    [Header("Audio")]
    public AudioClip screamSFX;
    public AudioClip attackSFX;
    public AudioClip hurtSFX;
    private AudioSource audioSource;

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb   = GetComponent<Rigidbody2D>();
        sr   = GetComponentInChildren<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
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

    public void TriggerHurt()   { StartCoroutine(PlayHurt()); }
    public void TriggerDead()   { anim.SetBool(IsDeadParam, true); }
    public void TriggerScream() { StartCoroutine(PlayScream()); }
    public void TriggerAttack() { StartCoroutine(PlayAttack()); }

    System.Collections.IEnumerator PlayHurt()
    {
        if (hurtSFX != null) audioSource.PlayOneShot(hurtSFX, 0.7f);
        anim.SetBool(IsHurtParam, true);
        yield return new WaitForSeconds(0.2f);
        anim.SetBool(IsHurtParam, false);
    }

    System.Collections.IEnumerator PlayAttack()
    {
        if (attackSFX != null) audioSource.PlayOneShot(attackSFX, 0.8f);
        anim.SetBool(IsAttackParam, true);
        yield return new WaitForSeconds(0.5f);
        anim.SetBool(IsAttackParam, false);
    }

    System.Collections.IEnumerator PlayScream()
    {
        if (screamSFX != null) audioSource.PlayOneShot(screamSFX, 1f);
        anim.SetBool(IsScreamParam, true);
        yield return new WaitForSeconds(0.5f);
        anim.SetBool(IsScreamParam, false);
    }
}