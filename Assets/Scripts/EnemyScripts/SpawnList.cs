using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/SpawnList", order = 1)]
public class SpawnList : ScriptableObject
{
    [field: SerializeField]public List<GameObject> EnemyList = new();
}
