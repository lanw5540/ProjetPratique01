using UnityEngine;

public class DoorBehavior : Interactable
{
    private bool m_IsOpen = false;
    public override void InteractEffect()
    {
        if (m_player.m_HasAllKey && !m_IsOpen)
        {
            m_SpriteRenderer.sprite = m_InteractedSprite;
            m_IsOpen = true;
            Debug.Log("Le boss va apparraitre");

        }
        else
        {
            Debug.Log("La porte est deja ouverte");
            return;
        }
    }
}
