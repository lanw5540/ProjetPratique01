using System.Collections;
using UnityEngine;

public class FireBall : MonoBehaviour
{
    [SerializeField] GameObject m_Prefab;
    private PlayerAttack m_PlayerAttack;
    private PlayerBehavior m_Player;
    private PlayerMovement m_PlayerMovement;
    private Vector2 m_SpawningPoisition;
    private float m_ProjectileSpeed = 5f;
   [SerializeField] private float m_YoffSet = 0.5f;
   [SerializeField] private float m_XoffSet = 0.7f;

    //test
    private Coroutine m_coroutine;
    private void Awake()
    {
        m_PlayerAttack = FindFirstObjectByType<PlayerAttack>();
        m_Player = FindFirstObjectByType<PlayerBehavior>();
        m_PlayerMovement = FindFirstObjectByType<PlayerMovement>();
    }

    private void Update()
    {
        m_SpawningPoisition = m_Player.transform.position;
        if (m_PlayerAttack.GetIsAttacking())
        {

            if (m_coroutine == null)
            {
                m_coroutine = StartCoroutine(ShootingFireBall());

            }
        }
        else
        {
            m_coroutine = null;
        }


    }
    private void InstantiateFireBall()
    {
        GameObject newFireBall = Instantiate(m_Prefab, new Vector3(m_SpawningPoisition.x + m_XoffSet * -PojectileDirection(), m_SpawningPoisition.y + m_YoffSet, 0), Quaternion.identity);
        newFireBall.GetComponent<Rigidbody2D>().AddForce(Vector2.left * m_ProjectileSpeed * PojectileDirection(), ForceMode2D.Impulse);
    }
    private int PojectileDirection()
    {

        if (m_PlayerMovement.GetFacingDirectionBool())
        {

            return 1;
        }
        else
        {

            return -1;
        }

    }
    private IEnumerator ShootingFireBall()
    {
        InstantiateFireBall();
        yield return null;
    }

}
