using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;         // Player or object to follow
    public float distance = 3f;      // How far behind the player
    public float height = 2f;        // How high above the player
    public float followSpeed = 10f;  // How fast camera moves
    public float rotateSpeed = 100f; // How fast camera rotates

    private float currentAngle = 0f;

    void LateUpdate()
    {
        if (target == null) return;

        // 1. Get input from arrow keys (or A/D)
        float input = 0f;
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D)) input = 1f;
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A)) input = -1f;

        // 2. Update current rotation angle
        currentAngle += input * rotateSpeed * Time.deltaTime;

        // 3. Calculate new camera position
        Quaternion rotation = Quaternion.Euler(0, currentAngle, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -distance);
        Vector3 desiredPosition = target.position + offset + Vector3.up * height;

        // 4. Smooth camera position
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);

        // 5. Always look at the target
        transform.LookAt(target.position + Vector3.up * 1.5f);
    }
}
