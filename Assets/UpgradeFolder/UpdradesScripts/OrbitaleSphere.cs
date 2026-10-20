using System.Collections.Generic;
using UnityEngine;

public class OrbitaleSphere : MonoBehaviour
{
    public SO_OrbitalObject m_orbitalData { get; private set; }
    private PlayerBehavior m_player;
    private PassiveUpgrade passiveUpgrade;
    private float m_elasped;
    private UI_Manager m_UI;

    private List<GameObject> m_OrbitalList = new();


    //test
    private int m_MaxSizeList = 1;
    private void Awake()
    {
        m_UI = FindFirstObjectByType<UI_Manager>();
        m_orbitalData = Resources.Load<SO_OrbitalObject>("UpgradeData/OrbitalSphere");
        m_player = FindFirstObjectByType<PlayerBehavior>();
        m_orbitalData.m_position = m_player.transform.position;
        passiveUpgrade = FindFirstObjectByType<PassiveUpgrade>();
        passiveUpgrade.SetOrbital(this);
        m_UI.SetOrbital(this);
    }
    private void Update()
    {

        m_elasped += Time.deltaTime;

        if(m_elasped >= m_orbitalData.m_respawnCooldown && m_OrbitalList.Count < m_MaxSizeList)
        {
            InstantiateOrbital();
            m_elasped = 0;
        }
    }

    protected void InstantiateOrbital()
    {
        //test
        GameObject newProjectile = Instantiate(m_orbitalData.m_prefab, m_orbitalData.m_position + m_orbitalData.m_positionOffset, Quaternion.Euler(0, 0, 0));

        newProjectile.GetComponent<OrbitalPrefabBehavior>().SetRotationSpeed(m_orbitalData.m_SpeedOfRotation);
        newProjectile.GetComponent<OrbitalPrefabBehavior>().SetRadius(m_orbitalData.m_radius);
        newProjectile.GetComponent<OrbitalPrefabBehavior>().SetDamage(m_orbitalData.m_damage);

        m_OrbitalList.Add(newProjectile);
        if(m_OrbitalList.Count > 0)
        {
            ResetPosition();
        }


    }

    public void IncrementOrbitalNumbers() {
        m_orbitalData.m_numberOfObject++;
        m_MaxSizeList++;
    }
    public void IncrementOrbitalDamage()
    {
        m_orbitalData.m_damage++;
        foreach (GameObject orbital in m_OrbitalList)
        {
            if (orbital != null)
            {
                orbital.GetComponent<OrbitalPrefabBehavior>().SetDamage(m_orbitalData.m_damage);
            }
        }
    }
    public void SetToOneOrbitalBeginGame()
    {
        m_orbitalData.m_numberOfObject = 1;
        m_orbitalData.m_damage = 1;
    }

    private void ResetPosition()
    {
        //Part de l'angle actuel du premier marteau pour eviter que les autres sautent
        float startAngle = m_OrbitalList[0].GetComponent<OrbitalPrefabBehavior>().GetRotation();
        float step = 360f / m_OrbitalList.Count;

        for(int i = 0;i < m_OrbitalList.Count; i++)
        {
            OrbitalPrefabBehavior OPB = m_OrbitalList[i].GetComponent<OrbitalPrefabBehavior>();
            OPB.SetRotStart(startAngle + step * i);
        }
    }
}
