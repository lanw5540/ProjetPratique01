using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PassiveUpgrade : MonoBehaviour
{
    [SerializeField] private List<UpgradeAsset> m_StartingUpgrades;
    private readonly List<UpgradeAsset> m_AvailableUpgrades = new();

    public GameManager m_Game { get; private set; }
    //Lu a la demande: GameManager.Awake peut s'executer apres celui-ci
    public PlayerBehavior m_Player => m_Game.m_Player;
    public UpgradeManager m_UpgradeManager { get; private set; }
    public OrbitaleSphere m_Orbitale { get; private set; }

    private void Awake()
    {
        m_Game = GetComponentInParent<GameManager>();
        m_UpgradeManager = GetComponentInParent<UpgradeManager>();

        m_AvailableUpgrades.AddRange(m_StartingUpgrades);
    }

    public void GenerateButtonChoice(Button button, Image description)
    {
        if (m_AvailableUpgrades.Count == 0)
        {
            return;
        }

        UpgradeAsset upgrade = m_AvailableUpgrades[Random.Range(0, m_AvailableUpgrades.Count)];

        if (string.IsNullOrEmpty(upgrade.m_upgradeName))
        {
            Debug.LogWarning("L'upgrade " + upgrade.name + " n'a pas de nom", upgrade);
        }

        string displayName = string.IsNullOrEmpty(upgrade.m_upgradeName) ? upgrade.name : upgrade.m_upgradeName;
        button.GetComponentInChildren<TextMeshProUGUI>().SetText(displayName);
        description.GetComponentInChildren<TextMeshProUGUI>().SetText(upgrade.m_description);
        button.onClick.AddListener(() => ApplyUpgrade(upgrade));
    }

    private void ApplyUpgrade(UpgradeAsset upgrade)
    {
        upgrade.Effect(this);

        if (upgrade.m_IsUnique)
        {
            m_AvailableUpgrades.Remove(upgrade);
        }

        foreach (UpgradeAsset unlocked in upgrade.m_UnlockedUpgrades)
        {
            if (unlocked != null && !m_AvailableUpgrades.Contains(unlocked))
            {
                m_AvailableUpgrades.Add(unlocked);
            }
        }
    }

    public void SetOrbital(OrbitaleSphere component)
    {
        m_Orbitale = component;
    }
}
