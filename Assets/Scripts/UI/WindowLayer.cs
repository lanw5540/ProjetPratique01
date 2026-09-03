using UnityEngine;

public class WindowLayer : MonoBehaviour
{
    public WindowsManager.WindowLayers m_layer {  get; private set; }

    public void SetLayer(WindowsManager.WindowLayers layer)
    {
        m_layer = layer;
    }
}
