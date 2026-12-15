using UnityEngine;

public class Weapon : MonoBehaviour
{
    [SerializeField] private WeaponData weaponData;
    [SerializeField] private Transform firePoint;

    public WeaponData Data => weaponData;
    public Transform FirePoint => firePoint;
}
