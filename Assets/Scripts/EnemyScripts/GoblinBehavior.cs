using UnityEngine;

public class GoblinBehavior : EnemyBehavior
{
    private void Awake()
    {
        m_Health = 10f;
        m_AttackPower = 1f;
        m_AttackSpeed = 2f;
        base.Awake();
    }



}
