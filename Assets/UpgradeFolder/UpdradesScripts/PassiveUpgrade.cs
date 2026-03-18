using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PassiveUpgrade : MonoBehaviour
{
    private Projectile m_projectile;
    public string m_UpgradeName;
    public List<string> m_ListNameUpgrade;
    private int m_RandomIndex;
    private PlayerBehavior m_player;
    private UpgradeManager m_upgrade;
    private bool m_FireBallIsUnlock =false;



    private void Awake()
    {
        
        m_player = FindFirstObjectByType<PlayerBehavior>();
        m_upgrade = GetComponentInParent<UpgradeManager>();
    }
    private void Update()
    {
        
    }
    public void IncrementProjectile()
    {
        
        m_projectile = FindFirstObjectByType<FireBall>();
        m_projectile.SetNumberOfProjectiles(1);
        
    }
    public void IncrementPlayerHealth()
    {
        m_player.GainHealth();
    }
    public void IncrementPlayerPower()
    {
        m_player.GainPower();
    }
    public void HealPlayer()
    {
        m_player.m_CurrentHealth += 10;
    }


    //Comparer des string nest pas la meilleur solution, mais ca fontionne pour le moment. changer pour 
    //des SO serait surment plus wise.
    public void GenerateButtonChoice(Button button)
    {
        m_RandomIndex = Random.RandomRange(0, m_ListNameUpgrade.Count);
        m_UpgradeName = m_ListNameUpgrade[m_RandomIndex];

        button.GetComponentInChildren<TextMeshProUGUI>().SetText(m_UpgradeName);

        if (m_UpgradeName == "Projectil ++")
        {
            button.onClick.AddListener(IncrementProjectile);
            Debug.Log("projectile incrementer");
        }
        if (m_UpgradeName == "Health ++")
        {
            button.onClick.AddListener(IncrementPlayerHealth);
            Debug.Log("Vie incrementer");
        }
        if (m_UpgradeName == "Attack Power ++")
        {
            button.onClick.AddListener(IncrementPlayerPower);
            Debug.Log("Force incrementer");
        }
        if (m_UpgradeName == "FireBall" && !m_FireBallIsUnlock)
        {
            button.onClick.AddListener(m_upgrade.UnlockFireBall);
            m_FireBallIsUnlock = true;
        }
        if (m_UpgradeName == "Heal_10hp")
        {
            button.onClick.AddListener(HealPlayer);
        }
    }
}
