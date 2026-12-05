using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{

    

    private Rigidbody2D m_RigidBody;
    private SpriteRenderer m_SpriteRenderer;
    private bool m_IsFacingRight;
    [SerializeField] private float m_MovementSpeed;
    private Vector2 m_MovementInput;
    private bool m_IsDashing;
    private bool m_CanDash =true;
    private float m_DashingPower = 10f;
    private float m_DashingDuration = 0.3f;
    private float m_DashingCooldown = 1f;
    private float m_Elasped;
    private bool m_IsMoving;

    private float m_FacingDirectionalX;
    private float m_FacingDirectionalY;

    private PlayerBehavior m_Player;
    private GameManager m_Game;
    private Animator m_Animator;

    private Coroutine m_Coroutine;

    [Header("Footsteps")]
    [SerializeField] private AudioClip m_FootstepClip;
    
    private AudioSource m_FootstepSource;

    void Awake()
    {
        m_RigidBody = GetComponent<Rigidbody2D>();
        m_SpriteRenderer = GetComponent<SpriteRenderer>();
        m_Animator = GetComponent<Animator>();
        m_Player = GetComponent<PlayerBehavior>();
        m_Game = GetComponentInParent<GameManager>();

        m_FootstepSource = gameObject.AddComponent<AudioSource>();
        m_FootstepSource.clip = m_FootstepClip;
        m_FootstepSource.loop = true;
        m_FootstepSource.playOnAwake = false;
    }
    private void UpdateFootsteps()
    {
        bool shouldPlay = m_IsMoving && !m_IsDashing && !IsPaused() && m_FootstepClip != null;

        if (SoundManager.Instance)
        {
            m_FootstepSource.volume = SoundManager.Instance.AudioVolume;
        }

        if (shouldPlay && !m_FootstepSource.isPlaying)
        {
            m_FootstepSource.Play();
        }
        else if (!shouldPlay && m_FootstepSource.isPlaying)
        {
            m_FootstepSource.Stop();
        }
    }
    private bool IsPaused()
    {
        return m_Game && m_Game.m_IsPause;
    }
    private void Update()
    {
        if (m_Animator)
        {
            
            if (m_IsMoving && !IsPaused())
            {
                m_Animator.SetBool("IsMoving", true);
            }
            else
            {
                m_Animator.SetBool("IsMoving", false);
            }
        }
        UpdateFootsteps();
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        m_MovementInput = context.ReadValue<Vector2>();

        m_IsMoving = m_MovementInput != Vector2.zero;
        //Debug.Log(m_MovementInput);
        //Debug.Log(m_IsMoving);
    }
    public void OnDash(InputAction.CallbackContext context)
    {
        if (m_CanDash && !IsPaused())
        {
            //Debug.Log("Espace appuyer");
            m_Coroutine = StartCoroutine(Dash());
            

        }
    }
    
    void FixedUpdate()
    {
        if (IsPaused())
        {
            m_RigidBody.linearVelocity = Vector2.zero;
            return;
        }
        if (m_IsDashing)
        {
            return;
        }
        m_FacingDirectionalX = Input.GetAxis("Horizontal");
        m_FacingDirectionalY = Input.GetAxis("Vertical");

        if (m_FacingDirectionalX < 0)
        {
            m_SpriteRenderer.flipX = true;
        }
        else if (m_FacingDirectionalX > 0)
        {
            m_SpriteRenderer.flipX = false;
        }
        if (m_IsMoving)
        {
            m_RigidBody.linearVelocity = m_MovementInput * m_MovementSpeed;

        }
        else if (!m_IsDashing)
        {
            m_RigidBody.linearVelocity = Vector2.zero;
        }
        
           
    }

    
    private IEnumerator Dash()
    {
        m_CanDash = false;
        m_IsDashing = true;
        m_Player.ChangeCanBeDamage(false);
        m_Animator.SetBool("IsDashing", true);
        SoundManager.Instance.PlayPlayerAudio("DodgingAudio");
        m_RigidBody.linearVelocity = new Vector2(transform.localScale.x * m_FacingDirectionalX * m_DashingPower, transform.localScale.y * m_FacingDirectionalY * m_DashingPower);
        yield return new WaitForSeconds(m_DashingDuration);
        m_Animator.SetBool("IsDashing", false);
        m_IsDashing = false;
        m_Player.ChangeCanBeDamage(true);
        yield return new WaitForSeconds(m_DashingCooldown);
        m_CanDash = true;
        m_Coroutine = null;
    } 
    public float GetFacingDirectionFloat()
    {
        return m_FacingDirectionalX;
    }
    public bool GetFacingDirectionBool()
    {
        return m_SpriteRenderer.flipX;
    }
}
