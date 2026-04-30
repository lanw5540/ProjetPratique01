using UnityEngine;
using System.Collections;
using System.ComponentModel;
public class EnemyChargeAttack: MonoBehaviour
{

    [SerializeField] private GameObject m_DangerZone;
    [SerializeField] private float m_ChargeForce = 5f;
    public bool m_InRange { get; private set; }


    private Rigidbody2D m_Rigid2d;
    private EnemyBehavior m_Enemy;

    //test
    private Coroutine m_Coroutine;
    private void Awake()
    {
       
        m_Enemy = GetComponentInParent<EnemyBehavior>();
        m_Rigid2d = GetComponentInParent<Rigidbody2D>();
        

    }

    private void OnDestroy()
    {
        Destroy(m_DangerZone);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<PlayerBehavior>(out var player))
        {
            m_InRange = true;
            
            if(m_Coroutine == null)
            {
                m_Coroutine = StartCoroutine(ChargeAttack());
            }
            
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        m_InRange = false;
    }
   
    private IEnumerator ChargeAttack()
    {
        
        //Vector2 moveDirection = (m_Enemy.m_Player.transform.position - gameObject.transform.position).normalized;

        Vector2 moveDirection = (PlayerBehavior.Instance.transform.position - gameObject.transform.position).normalized;

        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        GetComponentInParent<MushroomBehavior>().SetIsCharging(true);
        m_Rigid2d.linearVelocity = Vector2.zero;
        GameObject zone = Instantiate(m_DangerZone,transform.position,Quaternion.Euler(0,0,angle));

        yield return new WaitForSeconds(2);
        Destroy(zone);
        m_Rigid2d.linearVelocity = new Vector2(transform.localScale.x + moveDirection.x * m_ChargeForce , transform.localScale.y + moveDirection.y * m_ChargeForce);
        yield return new WaitForSeconds(1);
        GetComponentInParent<MushroomBehavior>().SetIsCharging(false);
        m_Coroutine = null;
    } 
}
