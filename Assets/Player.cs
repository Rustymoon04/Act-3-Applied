using UnityEngine;

public class Player : MonoBehaviour
{

    public float speed;
    public float rotSpeed;
    public Transform target;

    void Update()
    {
        this.transform.position += new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")) * Time.deltaTime * speed;

        if (target == null) return;

        var direction = target.position - transform.position;
        direction.Normalize();
        var targetAngle = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
        var rot = Quaternion.Euler(0, 0, -targetAngle);
        var newRot = Quaternion.Lerp(this.transform.rotation, rot, rotSpeed * Time.deltaTime);
        this.transform.rotation = newRot;
        Debug.Log($"Angle {targetAngle} Dot {Vector3.Dot(this.transform.up, direction.normalized)}");

    }
}
