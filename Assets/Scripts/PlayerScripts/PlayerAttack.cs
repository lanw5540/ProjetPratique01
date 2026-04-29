using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private const string ATTACKING = "Attack1";
    
    private Animator m_Animator;

    [SerializeField] private Collider2D m_AttackCollider;
    private bool m_CanAttack =true;
    private bool m_IsAttacking;
    private float m_AttackDuration = 0.5f;
    private float m_AttackCooldown = 0.5f;
    private float m_Elasped;
    private Coroutine m_Coroutine;

    public Action<GameObject> HasAttack;

    private bool m_FacingWichWay;
    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
        m_AttackCollider.enabled = false;


    }
   
    private void FixedUpdate()
    {

        
    }
    public void OnAttack(float damage)
    {
        if (m_CanAttack)
        {
            m_Coroutine = StartCoroutine(Attack());
            
            m_Coroutine = null;

        }
    }

    [SerializeField] GameObject prefabTest;
    private IEnumerator Attack()
    {
        m_CanAttack = false;
        m_IsAttacking = true;
        //HasAttack.Invoke(prefabTest);
        m_Animator.SetBool(ATTACKING, m_IsAttacking);
        SoundManager.Instance.PlayPlayerAudio("SwordSlash");
        m_AttackCollider.enabled = true;
        yield return new WaitForSeconds(m_AttackDuration);
        m_IsAttacking = false;
        m_Animator.SetBool(ATTACKING, m_IsAttacking);
        m_AttackCollider.enabled = false;
        yield return new WaitForSeconds(m_AttackCooldown);
        m_CanAttack = true;
    }
    public bool GetIsAttacking()
    {
        return m_IsAttacking;
    }
    
    
   
}
