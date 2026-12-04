using UnityEngine;

public class ScatterExplosion : MonoBehaviour
{
    //Point of this script is to scatter one, once. Call this then multiple times.
    public GameObject shrapnel;
    public float lifetime = 5.0f;

    int kulma;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        kulma = Random.Range(0, 360);
        shoot(shrapnel, transform.position, Quaternion.Euler(0, kulma, 0) * Vector3.forward);

    }

    public void shoot(GameObject bulletPrefab, Vector3 position, Vector3 direction)
    {
        GameObject instance = Instantiate(bulletPrefab, position, Quaternion.Euler(0, Random.Range(1, 360), 0));
        instance.GetComponent<ProjectileClassScript>().Setup(direction);

    }

    // Update is called once per frame
    void Update()
    {
        lifetime -= Time.deltaTime;

        if (lifetime <= 0.0f)
        {
            Destroy(gameObject);
        }
    }
}
