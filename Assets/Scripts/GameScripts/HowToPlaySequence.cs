using UnityEngine;
using System;
using TMPro;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
public class HowToPlaySequence : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI m_text;
    [SerializeField] private float m_sequenceSpeed;
    private Coroutine Sequence;
    
    private void Awake()
    {
        if(Sequence == null)
        {
            if (SceneManager.GetActiveScene().name == "Tuto"){
                Sequence = StartCoroutine(SequenceTuto());
            }
            else if(SceneManager.GetActiveScene().name == "Level01")
            {
                Sequence = StartCoroutine(SequenceLevel01());
            }

        }
        
    }
    private IEnumerator SequenceTuto()
    {
        yield return DisplayMessage("WASD To Move");
        yield return DisplayMessage("LMB To Attack");
        yield return DisplayMessage("SPACE To Roll");
        yield return DisplayMessage("The lever will unlock in two minutes");

        Sequence = null;
    }
    private IEnumerator SequenceLevel01()
    {
        yield return DisplayMessage("Multiples levers are in hidden in this floor");
        yield return DisplayMessage("The levers will unlock in two minutes");
        yield return DisplayMessage("Beware! They will unlock great Evil");

        Sequence = null;
    }
    private IEnumerator DisplayMessage(string message)
    {
        m_text.text = message;

       
        float elapsed = 0f;
        while (elapsed < m_sequenceSpeed)
        {
            elapsed += Time.deltaTime;
            m_text.alpha = Mathf.Lerp(0, 1, elapsed / m_sequenceSpeed);
            yield return null;
        }
        m_text.alpha = 1f;

        
        yield return new WaitForSeconds(m_sequenceSpeed);

        
        elapsed = 0f;
        while (elapsed < m_sequenceSpeed)
        {
            elapsed += Time.deltaTime;
            m_text.alpha = Mathf.Lerp(1, 0, elapsed / m_sequenceSpeed);
            yield return null;
        }
        m_text.alpha = 0f;
    }
}
