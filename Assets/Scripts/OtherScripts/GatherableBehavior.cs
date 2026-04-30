using UnityEngine;

public abstract class GatherableBehavior : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<PlayerBehavior>(out PlayerBehavior player)){
            GatherEffect();
            Destroy(gameObject);
        }
    }

   public abstract void GatherEffect();
}
