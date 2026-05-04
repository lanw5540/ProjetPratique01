using UnityEngine;

public class DangerZoneDelete : MonoBehaviour
{
    private float m_elapse;
    private float m_delay = 6f;
    private void Update()
    {
        if(this.enabled == true)
        {
            m_elapse += Time.deltaTime;
            if (m_elapse >= m_delay)
            {
                Destroy(gameObject);
            }
        }
    }

}
