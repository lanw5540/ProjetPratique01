using System.Collections.Generic;
using UnityEngine;

public abstract class UpgradeAsset : ScriptableObject
{
    [field: SerializeField] public string m_upgradeName { get; private set; }
    [field: SerializeField] public string m_description { get; private set; }

    
    [field: SerializeField] public bool m_IsUnique { get; private set; }

    
    [field: SerializeField] public List<UpgradeAsset> m_UnlockedUpgrades { get; private set; } = new();

    public abstract void Effect(PassiveUpgrade context);
}
