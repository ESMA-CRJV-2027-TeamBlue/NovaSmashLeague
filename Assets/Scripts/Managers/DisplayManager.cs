using UnityEngine;

public class DisplayManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Screen.SetResolution(1920, 1080, FullScreenMode.Windowed);

        Display.displays[1].Activate(1920, 1080, 60);
        Display.displays[0].SetRenderingResolution(1920, 1080);
        Display.displays[1].SetRenderingResolution(1920, 1080);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
