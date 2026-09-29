using UnityEngine;
using System;

[CreateAssetMenu(fileName = "Data", menuName = "UpgradeSO/NUll", order = 0)]
public abstract class UpgradeAsset : ScriptableObject
{
    [field: SerializeField]public string m_upgradeName { get; private set; }
    [field: SerializeField]public string m_description { get; private set; }

    public abstract void Effect();

}
