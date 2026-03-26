using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/SO_OrbitalObject", order = 1)]
public class SO_OrbitalObject : ScriptableObject
{

    [field:SerializeField]public GameObject m_prefab;

    [field:SerializeField] public int m_damage; 
    [field:SerializeField] public int m_numberOfObject;
    [field:SerializeField] public float m_SpeedOfRotation;
    [field:SerializeField] public Vector3 m_positionOffset;
    [field:SerializeField] public float m_respawnCooldown;
    [field:SerializeField] public float m_radius;
    public Vector3 m_position;


    [field: SerializeField] public float m_incrementationAngle;


    
}
