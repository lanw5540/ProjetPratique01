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
    }
    public void SetToOneOrbitalBeginGame()
    {
        m_orbitalData.m_numberOfObject = 1;
        m_orbitalData.m_damage = 1;
    }

    private void ResetPosition()
    {
        foreach(GameObject orbital in m_OrbitalList)
        {

        }
        int angle = 0;
        for(int i = 0;i <= m_OrbitalList.Count; i++)
        {
            GameObject orbital = m_OrbitalList[i];
            OrbitalPrefabBehavior OPB = orbital.GetComponent<OrbitalPrefabBehavior>();
            OPB.SetRotStart(+angle);
            angle += 10;
        }
    }
}
