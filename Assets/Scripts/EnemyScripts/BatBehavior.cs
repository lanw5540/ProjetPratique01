using UnityEngine;

public class BatBehavior : EnemyBehavior
{
    private void Awake()
    {
        m_Health = 4f;
        m_AttackPower = 1f;
        m_AttackSpeed = 2f;
        base.Awake();
    }
}
