using UnityEngine;

public class EnemyProjectilePrefabBehavior : ProjectilePrefabBehavior
{
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBehavior>())
        {
           // Debug.Log(collision);
            collision.GetComponent<PlayerBehavior>().ReduceLife(m_ProjectilePower);
            Destroy(gameObject);

        }
    }
}
