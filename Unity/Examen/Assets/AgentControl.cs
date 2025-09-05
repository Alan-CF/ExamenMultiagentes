using UnityEngine;

public class AgentControl : MonoBehaviour
{
    void Start()
    {
        // Subscribe to position updates from SocketListener
        SocketListener.OnPositionReceived += UpdatePosition;
    }

    void OnDestroy()
    {
        // Unsubscribe to prevent memory leaks
        SocketListener.OnPositionReceived -= UpdatePosition;
    }

    private void UpdatePosition(SocketListener.PositionData positionData)
    {
        // Update the GameObject's position using received data
        // Keep the current Y position, update X and Z
        Vector3 newPosition = new Vector3(positionData.x, transform.position.y, positionData.z);
        transform.position = newPosition;
        Debug.Log($"Agent moved to position: x={positionData.x}, z={positionData.z}");
    }

    void Update()
    {
        // Any other agent behavior can go here
    }
}
