using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PassiveUpgrade : MonoBehaviour
{
    private Projectile m_projectile;
    private string m_UpgradeName;
    public List<string> m_ListNameUpgrade;
    //private Dictionary<string, string> m_DescriptionDict;

    private int m_RandomIndex;
    private PlayerBehavior m_player;
    private UpgradeManager m_upgrade;
    private OrbitaleSphere m_Orbitale;


    private bool m_FireBallIsUnlock = false;
    private bool m_OrbitallIsUnlock = false;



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
        m_player.SetNumberOfProjectile();
        Debug.Log("projectile incrementer");

    }
    public void IncrementPlayerHealth()
    {
        m_player.GainHealth();
        Debug.Log("Vie incrementer");
    }
    public void IncrementPlayerPower()
    {
        m_player.GainPower();
        Debug.Log("Force incrementer");
    }
    public void HealPlayer()
    {
        m_player.m_CurrentHealth += 10;
        Debug.Log("player se soigne");
    }
    public void IncrementOrbital()
    {
        if(m_Orbitale != null)
        {
            m_Orbitale.IncrementOrbitalNumbers();
            Debug.Log("plus d'orbital");
        }
    }
    public void IncrementOrbitalDamage()
    {
        m_Orbitale.IncrementOrbitalDamage();
        Debug.Log("Le Dommage des orbitaux augmente");
    }
    public void IncrementFireDamage()
    {
        m_player.IncrementFireDamage();
    }
    //Comparer des string nest pas la meilleur solution, mais ca fontionne pour le moment. changer pour 
    //des SO serait surment plus wise.
    public void GenerateButtonChoice(Button button,Image descripstion)
    {
        m_RandomIndex = Random.Range(0, m_ListNameUpgrade.Count);
        m_UpgradeName = m_ListNameUpgrade[m_RandomIndex];

       


        button.GetComponentInChildren<TextMeshProUGUI>().SetText(m_UpgradeName);

        if (m_UpgradeName == "++Projectil")
        {
            button.onClick.AddListener(IncrementProjectile);
           // description.GetComponentInChildren<TextMeshProUGUI>().SetText("Augmente le nombre de projectile que le hero peux lancer");
        }
        if (m_UpgradeName == "Health ++")
        {
            button.onClick.AddListener(IncrementPlayerHealth);
            //description.GetComponentInChildren<TextMeshProUGUI>().SetText("Augment la vie maximum du hero");
        }
        if (m_UpgradeName == "Attack Power ++")
        {
            button.onClick.AddListener(IncrementPlayerPower);
            //description.GetComponentInChildren<TextMeshProUGUI>().SetText("Augmente la force du hero");
        }
        if (m_UpgradeName == "Heal_10hp")
        {
            button.onClick.AddListener(HealPlayer);
            //description.GetComponentInChildren<TextMeshProUGUI>().SetText("Soigne le hero de 10hp");
        }
        if (!m_FireBallIsUnlock)
        {
            if (m_UpgradeName == "FireBall")
            {
                button.onClick.AddListener(m_upgrade.UnlockFireBall);
                //description.GetComponentInChildren<TextMeshProUGUI>().SetText("Permet au hero de lancer des boules de feu lorsqu'il attaque");
            }

        }
        if (!m_OrbitallIsUnlock)
        {
            if (m_UpgradeName == "OrbitalSphere")
            {
                button.onClick.AddListener(m_upgrade.UnlockOrbital);
                //description.GetComponentInChildren<TextMeshProUGUI>().SetText("Un sphere apparait autour du hero pour blesser les enemies au contact");
            }
        }
        if (m_OrbitallIsUnlock)
        {
            if(m_UpgradeName == "++Orbital")
            {
                button.onClick.AddListener(IncrementOrbital);
                //description.GetComponentInChildren<TextMeshProUGUI>().SetText("Augmente le nombre d'orbital");
            }
            if(m_UpgradeName == "OrbitalDamage++")
            {
                button.onClick.AddListener(IncrementOrbitalDamage);
                //description.GetComponentInChildren<TextMeshProUGUI>().SetText("Augmente le dommage des orbitales");
            }
        }
        if (m_FireBallIsUnlock)
        {
            if(m_UpgradeName == "FireDamage++")
            {
                button.onClick.AddListener(IncrementFireDamage);
                //description.GetComponentInChildren<TextMeshProUGUI>().SetText("Augmente les dommages de feu");
            }
        }
    }

    private void CheckIfAlreadyUnlock(bool condition, string powerName)
    {
        if(condition && m_UpgradeName == powerName)
        {
            m_UpgradeName = m_ListNameUpgrade[m_RandomIndex];
        }
    }

    public void SetFireballUnlock(bool state) { m_FireBallIsUnlock = state;}
    public void SetOrbitalUnlock(bool state) { m_OrbitallIsUnlock = state;}

    public void AddUpgradeNameToList(string upgradeName)
    {
        m_ListNameUpgrade.Add(upgradeName);
    }
    public void SetOrbital(OrbitaleSphere component)
    {
        m_Orbitale = component;
    }
}
