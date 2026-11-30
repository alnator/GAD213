using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private Transform firePointRight;
    [SerializeField] private Projectile projectilePrefab;

    void Start()
    {
        Projectile bullet =  Instantiate(projectilePrefab, firePointRight.position, Quaternion.identity);
        bullet.LaunchProj(1);
    }
}
