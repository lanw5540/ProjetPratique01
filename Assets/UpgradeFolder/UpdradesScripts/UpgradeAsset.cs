using UnityEngine;
using System;
[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/UpgradeSO", order = 1)]
public class UpgradeAsset : ScriptableObject
{
    [field: SerializeField] string m_UpgradeName;

   
}
