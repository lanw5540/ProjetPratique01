using System.Collections;
using UnityEngine;
public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private int m_numberOfPrjectile = 1;
    [SerializeField] GameObject m_Prefab;
    protected EnemyRangeAttack m_EnemyAttack;
    protected EnemyBehavior m_Enemy;
    protected Vector2 m_SpawningPosition;
    public float m_ProjectileSpeed = 5f;

    protected Coroutine m_coroutine;


    protected void Awake()
    {
        m_EnemyAttack = GetComponentInChildren<EnemyRangeAttack>();
        m_Enemy = GetComponentInParent<BatBehavior>();
    }
    private void Update()
    {
        m_SpawningPosition = m_Enemy.transform.position;

        if (m_Enemy.GetIsAttacking())
        {
            InstantiateProjectile();
        }

    }
    private GameObject newProjectile;
    protected void InstantiateProjectile()
    {
        //Vector2 moveDirection = (m_Enemy.m_Player.transform.position - m_Enemy.transform.position).normalized;
        Vector2 moveDirection = (PlayerBehavior.Instance.transform.position - m_Enemy.transform.position).normalized;
        if (newProjectile == null)
        {
            for (int i = 0; i < m_numberOfPrjectile; i++)
            {
                newProjectile = Instantiate(m_Prefab, new Vector3(m_SpawningPosition.x, m_SpawningPosition.y, 0), Quaternion.identity);

                newProjectile.GetComponent<Rigidbody2D>().AddForce(m_ProjectileSpeed * moveDirection, ForceMode2D.Impulse);
            }

        }
    }

}

