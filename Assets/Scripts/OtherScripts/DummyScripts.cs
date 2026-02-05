using System.Collections;
using UnityEngine;

public class DummyScripts : EnemyBehavior
{
    private void Awake()
    {
        
        m_Health = 5f;
        base.Awake();

    }
    public override void ReduceLife(float reduceAmount)
    {
        Debug.Log("Dummy has been Attacked!!!");
    }

    public override void Death()
    {
       
        Debug.Log("Death est appeler sur le dummy");
    }


}
