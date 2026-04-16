using UnityEngine;
using System;
using System.Collections;
public class BossBasicAttack : MonoBehaviour
{
    [SerializeField] private GameObject m_DangerZone;
    private BossBehavior m_Boss;
    private Coroutine m_coroutine;

    private float m_elasped;
    public bool m_PlayerInRange { private set; get; }
    private void Awake()
    {
        m_DangerZone.SetActive(false);
        m_Boss = GetComponentInParent<BossBehavior>();

    }
    private void Update()
    {
        
        if (m_coroutine == null && m_PlayerInRange == true)
        {
            m_coroutine = StartCoroutine(Attack());

        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<PlayerBehavior>(out var player))
        {
            m_PlayerInRange = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<PlayerBehavior>(out var player))
        {
            m_PlayerInRange = false;
        }
    }
    private IEnumerator Attack()
    {
        m_DangerZone.SetActive(true);
        yield return new WaitForSeconds(m_Boss.m_BossData.m_AttackSpeed);
        m_Boss.m_Animator.SetBool("IsAttacking", true);
        yield return new WaitForSeconds(0.7f);
        m_DangerZone.SetActive(false);
        if (m_PlayerInRange)
        {
            m_Boss.m_Player.ReduceLife((int)m_Boss.m_BossData.m_AttackPower);
        }
        yield return new WaitForSeconds(0.7f);//temps de lanimation
        m_Boss.m_Animator.SetBool("IsAttacking", false);
        m_coroutine = null;
    }
}
