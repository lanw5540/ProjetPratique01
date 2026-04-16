using UnityEngine;
using System;
using System.Collections;
public class BossRangeAttack : MonoBehaviour
{
    [SerializeField] private GameObject m_ProjectilePrefab;

    private PlayerBehavior m_Player;
  
    private Vector3 m_SpawningPosition;
    

    private BossBehavior m_Boss;

    [SerializeField]private BossBasicAttack m_BossAttack;

    private Coroutine m_Coroutine;
    public bool m_InRange { private set; get; }
    
    private void Awake()
    {
        m_Boss = GetComponentInParent<BossBehavior>();
    }
    private void Update()
    {
        m_SpawningPosition = gameObject.transform.position;

        if(m_InRange && !m_BossAttack.m_PlayerInRange)
        {
            if(m_Coroutine == null)
            {
                m_Coroutine = StartCoroutine(InstantiateProjectile());

            }
        }

    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBehavior>())
        {
            m_InRange = true;
            m_Player = collision.GetComponent<PlayerBehavior>();
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBehavior>())
        {
            m_InRange = false;
        }
    }
    private IEnumerator InstantiateProjectile()
    {
        int projectileCount = m_Boss.m_BossData.m_NumberOfProjectile;
        float incrementationAngle = 20f;

        Vector2 baseDirection = (m_Player.transform.position - transform.position).normalized;

        float startingAngle = -incrementationAngle * (projectileCount - 1) / 2f;
        for (int i = 0; i < projectileCount; i++)
        {
            float angle = startingAngle + incrementationAngle * i;

            Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
            Vector2 shotDirection = rotation * baseDirection;

            GameObject newProjectile = Instantiate(m_ProjectilePrefab, m_SpawningPosition,rotation );
            newProjectile.GetComponent<BossProjectileBahavior>().SetDamage((int)m_Boss.m_BossData.m_AttackPower);
            newProjectile.GetComponent<Rigidbody2D>().AddForce(shotDirection * 2f, ForceMode2D.Impulse);
        }
        yield return new WaitForSeconds(m_Boss.m_BossData.m_AttackSpeed);
        m_Coroutine = null;

    }
}
