using UnityEngine;
using System;
[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/UpgradeSO", order = 1)]
public class UpgradeAsset : ScriptableObject
{
    [field: SerializeField]public string _upgradeName { get; private set; }
    [field: SerializeField]public string _description { get; private set; }


}
