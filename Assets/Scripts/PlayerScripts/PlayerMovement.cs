using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    private Rigidbody2D m_RigidBody;
    [SerializeField] private float m_MovementSpeed;
    private Vector2 m_MovementInput;
    private bool m_IsMoving;
  


    void Awake()
    {
        m_RigidBody = GetComponent<Rigidbody2D>();
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        m_MovementInput = context.ReadValue<Vector2>();
        m_IsMoving = m_MovementInput != Vector2.zero;
        Debug.Log(m_MovementInput);
        Debug.Log(m_IsMoving);
    }

    void FixedUpdate()
    {
        if (m_IsMoving)
        {
            m_RigidBody.linearVelocity = m_MovementInput * m_MovementSpeed;
            
        }
        else
        {
            m_RigidBody.linearVelocity = Vector2.zero;
        }
    }
}
