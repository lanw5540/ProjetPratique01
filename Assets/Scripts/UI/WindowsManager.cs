using JetBrains.Annotations;
using System.Collections.Generic;
using UnityEngine;

public class WindowsManager : MonoBehaviour
{
    public enum WindowLayers
    {
        Background,
        Middleground,
        Foreground,
        loading,
        Popup
    }

    public static WindowsManager Instance { get; private set; }
    private Dictionary<Window, WindowLayers> m_windowToLayer = new();
    private Dictionary<WindowLayers, Transform> m_transformToLayer = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void InstantiateLayers()
    {
        foreach(WindowLayers layer in System.Enum.GetValues(typeof(WindowLayers)))
        {
            GameObject go = new GameObject(layer.ToString(),typeof(RectTransform));
            WindowLayer windowLayer = go.AddComponent<WindowLayer>();

            RectTransform rt = go.GetComponent<RectTransform>();
            rt.SetParent(transform, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            rt.localScale = Vector2.one;
        }

    }
    public Window OpenWindow(Window window)
    {
        if (m_transformToLayer.TryGetValue(window.m_layer, out Transform transform))
        {
            Window instanciatedWindow = Instantiate(window, transform, false);
            m_windowToLayer.TryAdd(instanciatedWindow, window.m_layer);
            return instanciatedWindow;
        }
        return null;
    }
    public Window ToggleWindow(Window prefab,Window currentWindow)
    {
        if(currentWindow == null)
        {
            return OpenWindow(prefab);
        }
        CloseWindow(prefab);
        return null;
    }

    public void CloseWindow(Window window)
    {
        if (m_windowToLayer.Remove(window))
        {
            Destroy(window.gameObject);
        }
    }
}
