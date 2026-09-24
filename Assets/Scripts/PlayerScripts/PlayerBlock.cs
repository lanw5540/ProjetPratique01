using UnityEditor;
using UnityEngine;

public class PlayerBlock : MonoBehaviour
{
    private const string BLOCKING = "Block";
    private bool m_isBlocking;
    private Animator m_Animator;
    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
    }
    private void Update()
    {
        m_Animator.SetBool(BLOCKING, m_isBlocking);
    }
    public void OnBlocking(){
        Debug.Log("Blocking");
        m_Animator.SetBool(BLOCKING, true);

    }

}
