using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerAim : MonoBehaviour
{

    private Camera mainCamera;

    public Vector3 CurrentAimPoint { get; private set; }
    public bool HasAimPoint { get; private set; }

    private void Start()
    {
        mainCamera = Camera.main;
    }


    private void Update()
    {
        HasAimPoint = false;

        if (Mouse.current == null || mainCamera == null)
            return;

        // creates a ray from camera through mouse cursor
        Ray ray = mainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());

        // creates horizontal plane at player's height
        Plane aimPlane = new Plane(Vector3.up, transform.position);

        if (aimPlane.Raycast(ray, out float distance))
        {
            CurrentAimPoint = ray.GetPoint(distance);
            HasAimPoint = true;

            Vector3 direction = CurrentAimPoint - transform.position;

            // only rotate horizontally
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }
    }

    public bool TryGetAimPoint(out Vector3 aimPoint)
    {
        aimPoint = CurrentAimPoint;
        return HasAimPoint;
    }
}
