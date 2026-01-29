using UnityEngine;

public class FlyBehavior : EnemyBehavior
{
    private PlayerBehavior m_Player;
    private float m_SpeedTransition = 5f;

    private void Awake()
    {
        m_Player = FindFirstObjectByType<PlayerBehavior>();
    }

    private void Update()
    {
        //gameObject.transform.position = Vector2.Lerp(gameObject.transform.position, m_Player.transform.position, m_SpeedTransition * Time.deltaTime); //non
    }
}
