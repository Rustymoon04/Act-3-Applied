using UnityEngine;
using UnityEngine.SceneManagement;

public class Turret : MonoBehaviour
{
    public Transform player;
    public float rotSpeed = 2f;
    public float fireRange = 8f;
    public GameObject projectilePrefab;

    private GameObject activeProjectile; // keep track of the current projectile

    void Update()
    {
        if (player == null) return;

        var direction = player.position - transform.position;
        direction.Normalize();

        var targetAngle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
        var rot = Quaternion.Euler(0, 0, -targetAngle);
        this.transform.rotation = Quaternion.Lerp(this.transform.rotation, rot, rotSpeed * Time.deltaTime);

        float dist = Vector3.Distance(player.position, transform.position);

        if (dist < fireRange && activeProjectile == null)
        {
            Fire(direction);
        }
    }

    void Fire(Vector3 dir)
    {
        activeProjectile = Instantiate(projectilePrefab, transform.position + dir * 0.5f, Quaternion.identity);
        activeProjectile.GetComponent<Projectile>().Initialize(dir, this); // pass turret reference
    }

    public void ClearProjectile()
    {
        activeProjectile = null;
    }
}
