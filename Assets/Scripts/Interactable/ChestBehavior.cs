using System;
using UnityEngine;

public class ChestBehavior : Interactable
{
    
    private bool m_IsOpen = false;

     
    public override void InteractEffect()
    {
        if (!m_IsOpen)
        {
            m_IsOpen = true;
            OpenChest();
        }
        else {
            return;
        }
    }

    public void OpenChest(){
        m_SpriteRenderer.sprite = m_InteractedSprite;
        m_player.AddKey();
    }
    
}
