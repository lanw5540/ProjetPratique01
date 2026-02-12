using UnityEngine;

public class AttackColliderCorrectionPosition : MonoBehaviour
{
    private PlayerMovement m_PlayerMov;
    private Transform m_Transform;
    Vector2 m_PositionCollider;
    
    private void Awake()
    {
        m_PlayerMov = FindFirstObjectByType<PlayerMovement>();
        m_Transform = GetComponent<Transform>();


    }
    float x;
    private void FixedUpdate()
    {

        
        if (m_PlayerMov.GetFacingDirectionBool())
        {
            x = -1;
            
        }
        else
        {
            x = 1;
            
        }
        m_PositionCollider = new Vector2(x, 0.7f);
        m_Transform.localPosition = m_PositionCollider;
    }
}
