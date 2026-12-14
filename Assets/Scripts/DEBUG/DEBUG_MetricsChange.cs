using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DEBUG_MetricsChange : MonoBehaviour
{
    public List<SO_PlayerMovementMetrics> metrics;
    public PlayerBody playerBody;

    // Update is called once per frame
    private void Update()
    {
        bool changed = false;
        if (Input.GetKeyDown(KeyCode.F3))
        {
            if (metrics.Count > 0)
            {
                playerBody.movementMetrics = metrics[0];
                changed = true;
            }
        }
        else if (Input.GetKeyDown(KeyCode.F4))
        {
            if (metrics.Count > 1)
            {
                playerBody.movementMetrics = metrics[1];
                changed = true;
            }
        }
        else if (Input.GetKeyDown(KeyCode.F5))
        {
            if (metrics.Count > 2)
            {
                playerBody.movementMetrics = metrics[2];
                changed = true;
            }
        }

        if (changed)
        {
            Debug.Log($"Movement metrics changed to {playerBody.movementMetrics.name}");
        }
    }
}
