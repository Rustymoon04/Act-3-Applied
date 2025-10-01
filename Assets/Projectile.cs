using UnityEngine;
using UnityEngine.SceneManagement;

public class Projectile : MonoBehaviour
{
    private Vector3 direction;
    public float speed = 5f;
    public float hitRadius = 0.5f;
    public float lifetime = 5f;

    private Transform player;
    private Turret ownerTurret;

    public void Initialize(Vector3 dir, Turret turret)
    {
        direction = dir.normalized;
        player = GameObject.FindWithTag("Player").transform;
        ownerTurret = turret;
    }

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;

        lifetime -= Time.deltaTime;
        if (lifetime <= 0f)
        {
            DestroySelf();
            return;
        }

        if (player != null)
        {
            float dist = Vector3.Distance(transform.position, player.position);
            if (dist < hitRadius)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }

    private void OnDestroy()
    {
        if (ownerTurret != null)
            ownerTurret.ClearProjectile();
    }

    private void DestroySelf()
    {
        Destroy(gameObject);
    }
}
