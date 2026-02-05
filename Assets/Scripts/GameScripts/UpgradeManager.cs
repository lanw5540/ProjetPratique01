using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    [SerializeField]private bool m_IsFireBallUnlock = false;
    [SerializeField] private GameObject m_FireBallScript;

  
    private void Update()
    {
        if (m_IsFireBallUnlock)
        {
            Instantiate(m_FireBallScript);
            m_IsFireBallUnlock = false;
        }
    }
    
}
