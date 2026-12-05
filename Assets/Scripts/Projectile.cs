using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] Rigidbody2D projectileRB;
    [SerializeField] private float projectileSpeed;
    public void LaunchProj(float dir)
    {
        projectileRB.linearVelocity = new Vector2(dir* projectileSpeed, 0);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            PlayerRespawn playerRespawn = other.GetComponent<PlayerRespawn>();
            playerRespawn.DeadRespawn();
            Destroy(gameObject);            
        }   if(other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }

}
