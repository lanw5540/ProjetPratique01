using UnityEngine;
using System.Collections;
using System.ComponentModel;
public class EnemyChargeAttack: MonoBehaviour
{

    [SerializeField] private GameObject m_DangerZone;
    [SerializeField] private float m_ChargeForce = 5f;
    public bool m_InRange { get; private set; }


    private Rigidbody2D m_Rigid2d;
    private PlayerBehavior m_Player;
    private EnemyBehavior m_Enemy;
    float m_Elasped = 0;
   
    private void Awake()
    {
        m_Player = FindFirstObjectByType<PlayerBehavior>();
        m_Enemy = GetComponentInParent<EnemyBehavior>();
        m_Rigid2d = GetComponentInParent<Rigidbody2D>();


    }
    private void Update()
    {
  
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBehavior>())
        {
            m_InRange = true;
            //Debug.Log("player dans le range de la charge attack");

            StartCoroutine(ChargeAttack());
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        m_InRange = false;
    }
   
    private IEnumerator ChargeAttack()
    {

        GetComponentInParent<MushroomBehavior>().SetIsCharging(true);
        m_Rigid2d.linearVelocity = Vector2.zero;

        yield return new WaitForSeconds(3);

        Vector2 moveDirection = (m_Player.transform.position - gameObject.transform.position).normalized;
        m_Rigid2d.linearVelocity = new Vector2(transform.localScale.x + moveDirection.x * m_ChargeForce , transform.localScale.y + moveDirection.y * m_ChargeForce);
        yield return new WaitForSeconds(1);
        GetComponentInParent<MushroomBehavior>().SetIsCharging(false);

    } 
}
