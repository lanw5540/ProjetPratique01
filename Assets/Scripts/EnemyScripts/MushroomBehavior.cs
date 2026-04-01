using UnityEngine;

public class MushroomBehavior : EnemyBehavior
{
    private bool m_IsCharging = false;
    private void Awake()
    {
        m_Health = 30f;
        m_AttackPower = 5f;
        m_AttackSpeed = 1f;
        base.Awake();
    }

    public override void Movement(bool isMoving)
    {
        if (!m_IsCharging)
        {
            base.Movement(isMoving);
        }
        
    }

    public void SetIsCharging(bool state)
    {
        m_IsCharging = state;
    }
}
