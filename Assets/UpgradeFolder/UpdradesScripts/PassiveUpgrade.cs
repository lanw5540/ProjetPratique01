using System.Collections.Generic;
using UnityEngine;

public class PassiveUpgrade : MonoBehaviour
{
    private Projectile m_projectile;
    public string m_UpgradeName;
    public List<string> m_ListNameUpgrade;
    private int m_RandomIndex;
    private void Awake()
    {
        m_projectile = FindAnyObjectByType<Projectile>();
        
    }
    private void Update()
    {
        m_RandomIndex = Random.RandomRange(0, m_ListNameUpgrade.Count);

        m_UpgradeName = m_ListNameUpgrade[m_RandomIndex];
    }
    public void IncrementProjectile()
    {
        m_projectile.m_numberOfPrjectile++;
    }
}
