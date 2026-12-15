using UnityEngine;

/// <summary>
/// Marks a location where the SpawnManager can create a zombie.
/// Turn a GameObject with this component into a prefab and duplicate it in the scene.
/// </summary>
public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private bool canSpawn = true;
    [SerializeField] private float gizmoRadius = 0.35f;

    public bool CanSpawn => canSpawn;

    public void SetCanSpawn(bool value)
    {
        canSpawn = value;
    }

    public Vector3 GetSpawnPosition()
    {
        return transform.position;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = canSpawn ? Color.green : Color.red;
        Gizmos.DrawWireSphere(transform.position, gizmoRadius);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.up * 1.5f);
    }
}
