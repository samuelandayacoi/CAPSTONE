using UnityEngine;
public class BuildInfo : MonoBehaviour
{
    void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 600, 20), $"IT Simulator - Unity 6000.5.10f1 URP - FPS - 10min Day - HeavyRain 60% cancel - Bus 50PHP - PC Potato->DualRGB");
        GUI.Label(new Rect(10, 30, 600, 20), $"WorldBootstrap Procedural - Press WASD, Mouse Look, E to Interact, TAB Watch, SHIFT Sprint");
    }
}
