using System;
using System.Collections;
using UnityEngine;

public class LeverBehavior : Interactable
{
    [SerializeField] GameObject m_pivot;
    [SerializeField] private float m_UnlockDelaySeconds = 120f;
    Quaternion quaternion;
    Coroutine anim = null;
    private float m_animSpeed = 20f;
    private GameManager m_Game;
    public Action m_IsActivated;

    private void Start()
    {
        m_Game = GetComponentInParent<GameManager>();
    }

    private bool IsUnlocked()
    {
        return m_Game && m_Game.m_TotalSeconds >= m_UnlockDelaySeconds;
    }

    public override void InteractEffect()
    {
        if (!IsUnlocked())
        {
            if (m_Game)
            {
                Debug.Log("Le levier est bloque encore " + (m_UnlockDelaySeconds - m_Game.m_TotalSeconds) + " secondes");
            }
            return;
        }
        if (anim == null)
        {
            anim = StartCoroutine(Animation());
        }
    }

    private IEnumerator Animation()
    {
        float targetRot = 0f;
        while (targetRot <= 45f)
        {
            targetRot += Time.deltaTime * m_animSpeed;
            if (targetRot <= 45f)
            {
                quaternion = Quaternion.Euler(new Vector3(0, 0, targetRot));
            }
            m_pivot.transform.rotation = Quaternion.Lerp(m_pivot.transform.rotation, quaternion, 2f);
            yield return null;
        }
        targetRot = 45f;
        m_IsActivated?.Invoke();
    }
}
