using UnityEngine;

// Added to the main camera by JuiceManager. Runs after CameraFollow (order 100),
// takes off last frame's shake and adds the new one, so the follow script never erases it.
[DefaultExecutionOrder(100)]
public class CameraShake : MonoBehaviour
{
    Vector3 applied;

    void LateUpdate()
    {
        transform.position -= applied;
        applied = JuiceManager.ShakeOffset;
        transform.position += applied;
    }

    void OnDisable()
    {
        transform.position -= applied;
        applied = Vector3.zero;
    }
}
