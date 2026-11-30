using UnityEngine;
using System.Collections;

public class EnemyAI : MonoBehaviour
{
    [SerializeField] private PlayerHealth PlayerHealth;      // 플레이어 체력

    [SerializeField] private float detectRange = 6.0f;       // 감지 범위

    // 정지 거리와 속도

    [SerializeField] private float attackRange = 1.5f;

    [SerializeField] private float moveSpeed = 2f;

    //공격 타이밍
    [SerializeField] private int attackDamage = 10;
    [SerializeField] private float windUpTime = 0;
    [SerializeField] private float attackRecovery = 0.4f;
    [SerializeField] private float attackCooldown = 1.0f;

    [SerializeField] private Animator animator;

    private string currentMotion;


    private bool isAttacking;

    // 피격 관련 변수

    [SerializeField] private float hitDuration = 0.35f;

   

    void Start()
    {

    }

    void Update()
    {
        if (isAttacking) return;

        if (PlayerHealth == null && PlayerHealth.IsDead()) ;
        {
            PlayMotion("Idel01");
            return;
        }

        Vector3 offset = OffsetToPlayer();
        float distance = offset.magnitude;

        if (distance > detectRange)
        {
            PlayMotion("Idel01");
            return;
        }


        if (distance > 0.01f) transform.rotation = Quaternion.LookRotation(offset);

        if (distance > attackRange + 0.01f)
        {
            PlayMotion("Run01");

            Vector3 stopPoint = transform.position + offset.normalized * (distance - attackRange);
            transform.position = Vector3.MoveTowards(transform.position, stopPoint, moveSpeed * Time.deltaTime);

        }
        else
        {
            StartCoroutine(Attack());
        }
    }

    private Vector3 OffsetToPlayer()
    {
        Vector3 offset = PlayerHealth.transform.position - transform.position;
        offset.y = 0;
        return offset;
    }

    private IEnumerator Attack()
    {
        isAttacking = true;
        PlayMotion("Attack02", true);
        Debug.Log("적 공격 준비 ", this);
        yield return new WaitForSeconds(windUpTime);

        if (PlayerHealth != null && !PlayerHealth.IsDead() && OffsetToPlayer().magnitude <= attackRange + 0.01f)
        {
            PlayerHealth.TakeDamage(attackDamage);
            Debug.Log("적 공격 명중 ", this);
        }
        else
        {
            Debug.Log("적 공격 빗나감", this);
        }

        yield return new WaitForSeconds(attackRecovery);
        PlayMotion("Idel01");
        yield return new WaitForSeconds(attackCooldown);

        isAttacking = false;
    }

    private bool PlayMotion(string motion, bool restart = false)
    {
        if (animator == null || animator.runtimeAnimatorController == null) return false;

        int state = Animator.StringToHash("Base Layer." + motion);
        if (!animator.HasState(0, state)) return false;
        if (currentMotion == motion && !restart) return true;

        animator.CrossFadeInFixedTime(state, 0.1f, 0, 0f);
        currentMotion = motion;
        return true;
    }

    public void ReactToHit()
    {
        if (!PlayMotion("GetHit01", true)) return;
        StopAllCoroutines();
        StartCoroutine(HoldHitPose());
    }

    private IEnumerator HoldHitPose()
    {
        isAttacking = true;
        yield return new WaitForSeconds(hitDuration);
        isAttacking = false;
    }

    public bool StopforDeath()
    {
        StopAllCoroutines();
        enabled = false;
        return PlayMotion("Death01");
    }

}
