using UnityEngine;

public class FloatingTitle : MonoBehaviour
{
    public float floatSpeed = 1f;      // How fast it moves
    public float floatHeight = 10f;    // How far up/down it moves

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float newY = Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.localPosition = startPos + new Vector3(0, newY, 0);
    }
}
