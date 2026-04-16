using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/SO_EnemyData", order = 0)]
public class SO_EnemyData : ScriptableObject
{
    //[field: SerializeField] public GameObject _enemyPrefab;

    [field: SerializeField] public string _name { get; set; }
    [field: SerializeField] public int _health { get; set; }
    public int _currHealth { get; set; }
    [field: SerializeField] public float m_MovementSpeed { get; set; }
    [field: SerializeField] public float m_AttackPower { get; set; }
    [field: SerializeField] public float m_AttackSpeed { get; set; }

    [field: SerializeField] public int m_NumberOfProjectile { get; set; }
    [field: SerializeField] public int m_XP { get; set; }
    

    
}
