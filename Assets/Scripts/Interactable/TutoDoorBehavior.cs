using TMPro;
using UnityEngine;

public class TutoDoorBehavior : MonoBehaviour
{
    [SerializeField] LeverBehavior m_leverToOpen;
    [SerializeField] Sprite m_newSprite;
    private SpriteRenderer m_sprite;

    private void Start()
    {
        m_sprite = GetComponent<SpriteRenderer>();
        m_leverToOpen.m_IsActivated += OpenDoor;
    }

    private void OpenDoor()
    {
        m_sprite.sprite = null;
        Debug.Log("open");
    }


}
