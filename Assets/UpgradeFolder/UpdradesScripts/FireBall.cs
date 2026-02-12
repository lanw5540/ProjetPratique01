using System.Collections;
using UnityEngine;

public class FireBall : Projectile
{
    private void Awake()
    {
        m_numberOfPrjectile = 3;
        m_ProjectileSpeed = 5f;
        base.Awake();
    }

    
}
