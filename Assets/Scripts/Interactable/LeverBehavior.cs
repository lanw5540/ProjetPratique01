using System.Collections;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class LeverBehavior : Interactable
{
    [SerializeField] GameObject m_pivot;

    private Vector3 m_targetRot = new Vector3(0, 0, -45);
    Quaternion quaternion;
    Coroutine anim = null;
   
    
    public override void InteractEffect()
    {
        if(anim == null)
        {
            quaternion = Quaternion.Euler(m_targetRot);
            anim = StartCoroutine(Animation());
            

        }
        
    }
    private IEnumerator Animation()
    {
        m_pivot.transform.rotation = Quaternion.Lerp(m_pivot.transform.rotation, quaternion, 1);
        yield return new WaitForSeconds(2);
        quaternion = Quaternion.Euler(m_targetRot * -1);
        m_pivot.transform.rotation = Quaternion.Lerp(m_pivot.transform.rotation, quaternion, 1);
        
    }
}
