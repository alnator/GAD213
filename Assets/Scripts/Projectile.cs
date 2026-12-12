using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] Rigidbody2D projectileRB;
    [SerializeField] private float projectileSpeed;
    private bool parriedProjectile;
    public void LaunchProj(float dir)
    {
        projectileRB.linearVelocity = new Vector2(dir* projectileSpeed, 0);
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            if(parriedProjectile) return;
            PlayerMovement playerMovement = other.GetComponent<PlayerMovement>();
            if(playerMovement.IsParrying())
            {
                LaunchProj(-Mathf.Sign(projectileRB.linearVelocity.x));
                parriedProjectile = true;
                playerMovement.AddDash();
            }
            else
            {
            PlayerRespawn playerRespawn = other.GetComponent<PlayerRespawn>();
            playerRespawn.DeadRespawn();
            Destroy(gameObject);                
            }
        }   
        if(other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            
            Destroy(gameObject);
        }
        if(other.CompareTag("Enemy") && parriedProjectile)
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }

}
