using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerAnimator : MonoBehaviour
{
    private Animator anim;
    private Rigidbody2D rb;
    private PlayerController controller;
    private PlayerHealth health;
    private PlayerShooter shooter;

    private static readonly int SpeedParam      = Animator.StringToHash("Speed");
    private static readonly int IsGroundedParam = Animator.StringToHash("IsGrounded");
    private static readonly int IsHurtParam     = Animator.StringToHash("IsHurt");
    private static readonly int IsDeadParam     = Animator.StringToHash("IsDead");
    private static readonly int IsShootingParam = Animator.StringToHash("IsShooting");
    private static readonly int IsGrenadeParam  = Animator.StringToHash("IsGrenade");
    private static readonly int IsAttackParam   = Animator.StringToHash("IsAttack");
    private static readonly int IsRechargeParam = Animator.StringToHash("IsRecharge");
    private static readonly int IsRunningParam  = Animator.StringToHash("IsRunning");

    private bool isHurt = false;
    private bool isDead = false;
    private float hurtTimer = 0f;
    public float hurtDuration = 0.3f;

    void Awake()
    {
        anim       = GetComponent<Animator>();
        rb         = GetComponent<Rigidbody2D>();
        controller = GetComponent<PlayerController>();
        health     = GetComponent<PlayerHealth>();
        shooter    = GetComponent<PlayerShooter>();
    }

    void OnEnable()  { PlayerHealth.OnHealthChanged += HandleHealthChanged; }
    void OnDisable() { PlayerHealth.OnHealthChanged -= HandleHealthChanged; }

    void Update()
    {
        if (isDead) return;

        // Reducir timer de hurt
        if (hurtTimer > 0)
        {
            hurtTimer -= Time.deltaTime;
            if (hurtTimer <= 0)
                isHurt = false;
        }

        float absSpeed = Mathf.Abs(rb.linearVelocity.x);
        anim.SetFloat(SpeedParam, absSpeed);

        if (controller != null)
        {
            anim.SetBool(IsGroundedParam, controller.IsGrounded);
            anim.SetBool(IsRunningParam, controller.IsRunning);
        }

        // Hurt solo dura hurtDuration segundos, luego vuelve normal
        anim.SetBool(IsHurtParam, isHurt);

        // Disparo y granada funcionan incluso durante hurt
        bool shooting = shooter != null && shooter.IsShooting;
        anim.SetBool(IsShootingParam, shooting && !isHurt);
    }

    void HandleHealthChanged(int current, int max)
    {
        if (current <= 0)
        {
            isDead = true;
            ResetAllBools();
            anim.SetBool(IsDeadParam, true);
        }
        else
        {
            // Reiniciar timer de hurt
            isHurt = true;
            hurtTimer = hurtDuration;
        }
    }

    void ResetAllBools()
    {
        anim.SetBool(IsHurtParam,     false);
        anim.SetBool(IsShootingParam, false);
        anim.SetBool(IsRunningParam,  false);
        anim.SetBool(IsAttackParam,   false);
        anim.SetBool(IsRechargeParam, false);
        anim.SetBool(IsGrenadeParam,  false);
        anim.SetFloat(SpeedParam,     0f);
        isHurt = false;
        hurtTimer = 0f;
    }

    public void TriggerRecharge() { if (!isDead) StartCoroutine(PlayRecharge()); }
    public void TriggerAttack()   { if (!isDead) StartCoroutine(PlayAttack()); }
    public void TriggerGrenade()  { if (!isDead) StartCoroutine(PlayGrenade()); }

    System.Collections.IEnumerator PlayRecharge()
    {
        anim.SetBool(IsRechargeParam, true);
        yield return new WaitForSeconds(1.3f);
        anim.SetBool(IsRechargeParam, false);
    }

    System.Collections.IEnumerator PlayAttack()
    {
        anim.SetBool(IsAttackParam, true);
        yield return new WaitForSeconds(0.4f);
        anim.SetBool(IsAttackParam, false);
    }

    System.Collections.IEnumerator PlayGrenade()
    {
        anim.SetBool(IsGrenadeParam, true);
        yield return new WaitForSeconds(0.9f);
        anim.SetBool(IsGrenadeParam, false);
    }
}