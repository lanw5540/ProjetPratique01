using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PassiveUpgrade : MonoBehaviour
{
    private GameManager m_Game;
    private Projectile m_projectile;
    private string m_UpgradeName;
    public List<string> m_ListNameUpgrade;

    [SerializeField] private List<UpgradeAsset> m_ListOfUpgrade;

    private int m_RandomIndex;
    private PlayerBehavior m_player;
    private UpgradeManager m_upgrade;
    private OrbitaleSphere m_Orbitale;


    private bool m_FireBallIsUnlock = false;
    private bool m_OrbitallIsUnlock = false;
    private bool m_HolyLightIsUnlock = false;



    private void Awake()
    {
        m_Game = GetComponentInParent<GameManager>();
        m_player = m_Game.m_Player;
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
    public void GenerateButtonChoice(Button button,Image description)
    {
        m_RandomIndex = Random.Range(0, m_ListNameUpgrade.Count);
        m_UpgradeName = m_ListNameUpgrade[m_RandomIndex];

        //m_UpgradeName = m_ListOfUpgrade[m_RandomIndex].name;


        button.GetComponentInChildren<TextMeshProUGUI>().SetText(m_UpgradeName);

        if (m_UpgradeName == "++Projectil")
        {
            button.onClick.AddListener(IncrementProjectile);
            description.GetComponentInChildren<TextMeshProUGUI>().SetText("Augment the number of projectile the hero can throw");

        }
        if (m_UpgradeName == "Health ++")
        {
            button.onClick.AddListener(IncrementPlayerHealth);
            description.GetComponentInChildren<TextMeshProUGUI>().SetText("Augment the life total of the hero");
        }   
        if (m_UpgradeName == "Attack Power ++")
        {
            button.onClick.AddListener(IncrementPlayerPower);
            description.GetComponentInChildren<TextMeshProUGUI>().SetText("Augment the power of the hero");
        }
        if (m_UpgradeName == "Heal_10hp")
        {
            button.onClick.AddListener(HealPlayer);
            description.GetComponentInChildren<TextMeshProUGUI>().SetText("Heal The hero");
        }
        if(m_UpgradeName == "++LightRange")
        {
            button.onClick.AddListener(m_Game.m_Torch.IncrementLightRadius);
            description.GetComponentInChildren<TextMeshProUGUI>().SetText("Augment the range of the light");
        }
        if(m_UpgradeName == "HolyLight")
        {
            button.onClick.AddListener(m_upgrade.UnlockHolyLight);
            description.GetComponentInChildren<TextMeshProUGUI>().SetText("Your light now burn the enemy who enter in contact");

        }
        if(m_UpgradeName == "++LightDamage" && m_HolyLightIsUnlock)
        {
            button.onClick.AddListener(m_Game.m_Torch.IncrementLightDamage);
            description.GetComponentInChildren<TextMeshProUGUI>().SetText("Augment the damage of the light of the hero");
        }
        if (!m_FireBallIsUnlock)
        {
            if (m_UpgradeName == "FireBall")
            {
                button.onClick.AddListener(m_upgrade.UnlockFireBall);
                description.GetComponentInChildren<TextMeshProUGUI>().SetText("Throw a fireball when the hero attack");
            }

        }
        if (!m_OrbitallIsUnlock)
        {
            if (m_UpgradeName == "OrbitalSphere")
            {
                button.onClick.AddListener(m_upgrade.UnlockOrbital);
                description.GetComponentInChildren<TextMeshProUGUI>().SetText("Spawn an holy hammer that damage the enemy on contact");
            }
        }
        if (m_OrbitallIsUnlock)
        {
            if (m_UpgradeName == "++Orbital")
            {
                button.onClick.AddListener(IncrementOrbital);
                description.GetComponentInChildren<TextMeshProUGUI>().SetText("Augment the number of orbital");
            }
            if (m_UpgradeName == "OrbitalDamage++")
            {
                button.onClick.AddListener(IncrementOrbitalDamage);
                description.GetComponentInChildren<TextMeshProUGUI>().SetText("Augment the damage of orbital");
            }
        }
        if (m_FireBallIsUnlock)
        {
            if (m_UpgradeName == "FireDamage++")
            {
                button.onClick.AddListener(IncrementFireDamage);
                description.GetComponentInChildren<TextMeshProUGUI>().SetText("Augment the damage of fire source");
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
    public void SetHolyLightUnlock(bool state) { m_HolyLightIsUnlock = state;}

    public void AddUpgradeNameToList(string upgradeName)
    {
        m_ListNameUpgrade.Add(upgradeName);
    }
    public void SetOrbital(OrbitaleSphere component)
    {
        m_Orbitale = component;
    }
}
