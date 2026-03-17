using System.Collections;
using UnityEngine;

public class FireBall : Projectile
{
    private void Awake()
    {
        //m_numberOfProjectile = 1;
        m_ProjectileSpeed = 5f;
        base.Awake();
    }

    
}
