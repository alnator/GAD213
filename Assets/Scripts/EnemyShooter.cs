using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [SerializeField] private Transform firePointRight;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private Transform player;
    [SerializeField] private float viewDistance; 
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
            float distance = player.position.x - transform.position.x;
            if(Mathf.Abs(distance) < viewDistance){
            Projectile bullet =  Instantiate(projectilePrefab, firePointRight.position, Quaternion.identity);
            if(distance >= 0)
                {            
                    bullet.LaunchProj(1);
                } else
                {
                    bullet.LaunchProj(-1);
                }
            cooldownTimer =0;
        }
        }
    }
}
