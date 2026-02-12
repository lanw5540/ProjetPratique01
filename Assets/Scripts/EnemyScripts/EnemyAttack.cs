using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    public bool m_InRange;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBehavior>())
        {
            Debug.Log("Player toucher");
            m_InRange = true;

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBehavior>())
        {
            Debug.Log("Player sortie du range");
            m_InRange = false;

        }
    }
}
