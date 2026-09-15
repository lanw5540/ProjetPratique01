using System.Collections.Generic;
using UnityEngine;

public class orbitalMangaer : MonoBehaviour
{
    [SerializeField] List<OrbitalesBehavior> _listorbital = new List<OrbitalesBehavior>();

    private void Awake()
    {
        //int angle = 0;
        //for (int i = 0; i < _listorbital.Count; i++)
        //{
        //    _listorbital[i].GetComponent<OrbitalesBehavior>().m_newRotZ += angle;
        //    angle += i+1 * (360 / _listorbital.Count);
        //}
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {

            resetPos();
        }
    }
    void resetPos()
    {
        Debug.Log("resetPos");
        int angle = 0;
        int step = 1;
        foreach (OrbitalesBehavior orbital in _listorbital)
        {
            orbital.m_newRotZ =0;
            
        }
        foreach (OrbitalesBehavior orbital in _listorbital)
        {
            orbital.m_newRotZ += angle;

            angle += step +1 * (360 / _listorbital.Count);
            step++;
        }
    }
}
