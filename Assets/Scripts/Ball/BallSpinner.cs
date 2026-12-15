using UnityEngine;

public class BallSpinner : MonoBehaviour
{
    [Tooltip("How much should the model rotate for 1u/s")]
    public float rotationPerUnit = 10f;
    [Tooltip("The ball body that has a speed")]
    public BallBody ballBody;
    [Tooltip("The model to rotate")]
    public Transform ballModel;

    // Update is called once per frame
    void Update()
    {
        ballModel.transform.Rotate(ballBody.movementDirection, rotationPerUnit* ballBody.speed * Time.deltaTime, Space.World);
    }
}
