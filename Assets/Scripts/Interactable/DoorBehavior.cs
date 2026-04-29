using UnityEngine;
using System;
using System.Collections;
public class DoorBehavior : Interactable
{
   // [SerializeField] private Transform m_SpawnBossPosition;
    //[SerializeField] private GameObject m_Boss;
    private bool m_IsOpen = false;

    public Action<bool> SpawnBoss = (value)=> { };
    public override void InteractEffect()
    {
        if (m_player.m_HasAllKey && !m_IsOpen)
        {
            m_SpriteRenderer.sprite = m_InteractedSprite;
            m_IsOpen = true;
            Debug.Log("Le boss va apparraitre");
            //if(m_Boss && m_SpawnBossPosition)
            //{
            //    StartCoroutine(SpawnTimer());
            //}
            StartCoroutine(SpawnTimer());
        }
        else
        {
            Debug.Log("La porte est deja ouverte");
            return;
        }
    }


    private IEnumerator SpawnTimer()
    {
        Debug.Log("Le Boss du niveau se prepare");
        yield return new WaitForSeconds(2);
        Debug.Log("Le Boss du niveau est la");
        SpawnBoss.Invoke(true);
        //Instantiate(m_Boss, m_SpawnBossPosition.position,Quaternion.identity);
    }
}
