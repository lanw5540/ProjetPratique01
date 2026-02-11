using System.Collections;
using UnityEngine;

public class FireBall : Projectile
{
    private void Awake()
    {
        m_numberOfPrjectile = 5;
        m_ProjectileSpeed = 5f;
        base.Awake();
    }

    
}
