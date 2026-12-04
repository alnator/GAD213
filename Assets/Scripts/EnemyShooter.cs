using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private Transform firePointRight;
    [SerializeField] private Projectile projectilePrefab;
    private  float cooldownTimer;
    [SerializeField] private float attackSpeed = 2;
    void Start()
    {

    }
    void Update()
    {
        cooldownTimer += Time.deltaTime;
        Shoot();
    }
    void Shoot()
    {
        if(cooldownTimer > attackSpeed)
        {
        Projectile bullet =  Instantiate(projectilePrefab, firePointRight.position, Quaternion.identity);
        bullet.LaunchProj(-1);
        cooldownTimer =0;
        }
    }
}
