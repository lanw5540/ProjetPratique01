using UnityEngine;
using UnityEngine.Rendering.Universal;
using System;
using System.Collections;
using System.Runtime.CompilerServices;
public class Torch : MonoBehaviour
{
    [SerializeField] private float m_LightRadius = 1;
    [SerializeField] private GameObject m_DammageEffect;
    private Light2D m_Light2D;
    private CircleCollider2D m_Collider;

    private Coroutine m_Coroutine;

    
    private bool m_CanDoDommage;
    public int m_DamageAmount { get; private set; } = 1;
    public float m_DamageCooldown { get; private set; } = 3f;

    public Action<int> Burn = (value) => { };

    private void Awake()
    {
        m_Light2D = GetComponentInChildren<Light2D>();
        m_Collider = GetComponent<CircleCollider2D>();
        m_CanDoDommage = false;
        m_DammageEffect.SetActive(false);
    }

    float elasped;
    private void Update()
    {
        m_Light2D.pointLightOuterRadius = m_LightRadius;
        m_Light2D.pointLightInnerRadius = m_LightRadius * 0.7f;

        m_Collider.radius = m_LightRadius;


        elasped += Time.deltaTime;
        if (elasped >= m_DamageCooldown)
        {
            Burn.Invoke(m_DamageAmount);
            elasped = 0;
        }

    }

    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<EnemyBehavior>() && m_CanDoDommage)
        {

            Burn += collision.GetComponent<EnemyBehavior>().ReduceLife;

        }
        if(collision.TryGetComponent<BossBehavior>(out BossBehavior boss) && m_CanDoDommage)
        {
            Burn += boss.ReduceLife;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<EnemyBehavior>())
        {

            Burn -= collision.GetComponent<EnemyBehavior>().ReduceLife;

        }
        if (collision.GetComponent<BossBehavior>())
        {
            Burn -= collision.GetComponent<BossBehavior>().ReduceLife;
        }
    }
   
    public void IncrementLightRadius()
    {
        m_LightRadius++;
    }
    public void IncrementLightDamage()
    {
        m_DamageAmount++;
    }
    public void UnlockHolyLight()
    {
        m_CanDoDommage = true;
        m_DammageEffect.SetActive(true);
    }

    public void SetLightColor(Color targetColor, float duration)
    {
        if (m_Coroutine != null)
        {
            StopCoroutine(m_Coroutine);
        }
        m_Coroutine = StartCoroutine(ChangeLightColor(targetColor, duration));
    }

    private IEnumerator ChangeLightColor(Color targetColor, float duration)
    {
        Color startColor = m_Light2D.color;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            m_Light2D.color = Color.Lerp(startColor, targetColor, elapsed / duration);
            yield return null;
        }
        m_Light2D.color = targetColor;
        m_Coroutine = null;
    }
}
