using UnityEngine;

public class GoblinBehavior : EnemyBehavior
{
    private void Awake()
    {
        m_Health = 10f;
        base.Awake();
    }



}
