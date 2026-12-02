using UnityEngine;

public class PickupVisual : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private float floatHeight = 0.15f;
    [SerializeField] private float floatSpeed = 2f;

    private Vector3 startingPosition;

    private void Start()
    {
        startingPosition = transform.localPosition;
    }

    private void Update()
    {
        // Rotate the pickup
        transform.Rotate(Vector3.up,
            rotationSpeed * Time.deltaTime);

        // Float up and down
        float offset = Mathf.Sin(Time.time * floatSpeed)
            * floatHeight;

        transform.localPosition = startingPosition
            + Vector3.up * offset;
    }
}
