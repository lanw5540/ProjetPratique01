using UnityEngine;

public class Window : MonoBehaviour
{
    [field:SerializeField] public WindowsManager.WindowLayers m_layer {  get; private set; }

    public virtual void Close()
    {
        WindowsManager.Instance.CloseWindow(this);
    }
    [ContextMenu("Close")]
    private void CloseTest()
    {
        Close();
    }
}
