using System;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    [SerializeField] protected Sprite m_InteractedSprite;
    protected SpriteRenderer m_SpriteRenderer;

    private bool m_CanPlayerInteract;

    protected Interactable m_interactable { private set; get; }

    protected PlayerBehavior m_player;
    public Action m_Effect { private set; get; }
    public abstract void InteractEffect();
    private void Awake()
    {
        m_SpriteRenderer = GetComponent<SpriteRenderer>();
        m_interactable = this;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && m_CanPlayerInteract)
        {
            InteractEffect();
        }
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerBehavior>())
        {
            
            m_CanPlayerInteract = true;
            m_player = collision.gameObject.GetComponent<PlayerBehavior>();
        }
       
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerBehavior>())
        {

            m_CanPlayerInteract = false;
            m_player = null;
        }
    }

}
