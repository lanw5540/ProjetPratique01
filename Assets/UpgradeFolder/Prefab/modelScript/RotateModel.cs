using UnityEngine;

public class RotateModel : MonoBehaviour
{
    [SerializeField] private float m_rotateSpeed = 50f;
    private Transform m_transform;
   // private float m_rotateAmount;
    private void Awake()
    {
        m_transform = GetComponent<Transform>();
    }
    void Update()
    {
        //m_rotateAmount -= Time.deltaTime;
        //m_transform.Rotate(new Vector3(0, 0, m_rotateSpeed) * -0.1f, 10f);
        m_transform.Rotate(new Vector3(0, 0, m_rotateSpeed*Time.deltaTime));
    }
}
