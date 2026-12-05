using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Projectile : MonoBehaviour
{
    //ajouter des setteur pour eviter de mettre des variable public.

    [SerializeField] GameObject m_Prefab;
    protected PlayerAttack m_PlayerAttack;
    protected PlayerBehavior m_Player;
    protected PlayerMovement m_PlayerMovement;
    protected Vector2 m_SpawningPoisition;
    public float m_ProjectileSpeed = 5f;
    [SerializeField] private float m_YoffSet = 0.5f;
    [SerializeField] private float m_XoffSet = 0.7f;

    [SerializeField] private float IncrementationAngle = 20f;
    [SerializeField] private AudioClip m_ShootSound;

    protected Coroutine m_coroutine;

    
    
    protected void Awake()
    {
        m_Player = PlayerBehavior.Instance;
        m_PlayerAttack = m_Player.m_playerAttack;
        m_PlayerMovement = m_Player.m_playerMovement;

    }
    private void Update()
    {
        m_SpawningPoisition = m_Player.transform.position;
        if (m_PlayerAttack.GetIsAttacking())
        {

            if (m_coroutine == null)
            {
                m_coroutine = StartCoroutine(ShootingProjectile());

            }
        }
        else
        {
            m_coroutine = null;
        }
    }

    public int PojectileDirection()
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
    protected void InstantiateProjectile()
    {
        float startingAngle = -IncrementationAngle * (m_Player.m_NumberOfProjectile - 1) / 2f; 

        for (int i = 0; i < m_Player.m_NumberOfProjectile; i++)
        {
            float angle = startingAngle + IncrementationAngle * i;

            GameObject newProjectile = Instantiate(m_Prefab,new Vector3(m_SpawningPoisition.x + m_XoffSet * -PojectileDirection(), m_SpawningPoisition.y + m_YoffSet,0),Quaternion.Euler(0, 0, angle ));

            Vector2 direction = Quaternion.Euler(0, 0, angle * PojectileDirection()) * Vector2.left * PojectileDirection();

            
            SpriteRenderer sprite = newProjectile.GetComponentInChildren<SpriteRenderer>();
            if (sprite)
            {
                sprite.flipX = m_PlayerMovement.GetFacingDirectionBool();
            }

            newProjectile.GetComponent<Rigidbody2D>().AddForce(direction * m_ProjectileSpeed, ForceMode2D.Impulse);
        };

        //Un seul son par salve, peu importe le nombre de projectiles
        if (SoundManager.Instance)
        {
            SoundManager.Instance.PlayPlayerClip(m_ShootSound);
        }
    }
    protected IEnumerator ShootingProjectile()
    {
        InstantiateProjectile();
        yield return null;
    }

   
    
}
