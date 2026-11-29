using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DEBUG_MetricsChange : MonoBehaviour
{
    public List<SO_PlayerMovementMetrics> sceneNames;
    public PlayerBody playerBody;

    // Update is called once per frame
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F3))
        {
            if (sceneNames.Count > 0)
            {
                playerBody.movementMetrics = sceneNames[0];
            }
        }
        else if (Input.GetKeyDown(KeyCode.F4))
        {
            if (sceneNames.Count > 1)
            {
                playerBody.movementMetrics = sceneNames[1];
            }
        }
        else if (Input.GetKeyDown(KeyCode.F5))
        {
            if (sceneNames.Count > 2)
            {
                playerBody.movementMetrics = sceneNames[2];
            }
        }
    }
}
