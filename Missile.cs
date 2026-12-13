using UnityEngine;

public class Missile : MonoBehaviour
{
    public float speed;
    public GameObject bulletPrefab;
    public Transform firePoint;

    void Update()
    {
        Destroy(gameObject, 3);
        transform.position += transform.forward * speed * Time.deltaTime;
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }
            
    }
    void OnTriggerEnter(Collider other)
    {
        Enemy enemy = other.GetComponent<Enemy>();
        Destroy(enemy.gameObject);

        Destroy(gameObject);
    }
    public void Shoot()
    {
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        bullet.GetComponent<Rigidbody>().linearVelocity = firePoint.forward * speed;
    }

}

