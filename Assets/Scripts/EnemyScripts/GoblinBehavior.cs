using UnityEngine;

public class GoblinBehavior : EnemyBehavior
{
    private void Awake()
    {
        m_Health = 5f;
        m_AttackPower = 2f;
        m_AttackSpeed = 2f;
        base.Awake();
    }



}
