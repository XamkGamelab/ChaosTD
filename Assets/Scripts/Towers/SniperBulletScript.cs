using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class SniperBulletScript : ProjectileClassScript
{

    public EnemyMovementManager spawner;

    public GameObject spawnable;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lifetime = 2;
        damage = 5;
        spawner = FindFirstObjectByType<EnemyMovementManager>(FindObjectsInactive.Include);
        if (spawner.GetFirstEnemy() != null)
        {
            TestEnemy target = spawner.GetFirstEnemy(); // Get the transform of the first enemy in list
            if (spawnable != null && spawnable.name == "SpinningBlade")
            {
                GameObject spawned = Instantiate(spawnable, target.transform.position, target.transform.rotation);
                Rigidbody rb = spawned.GetComponent<Rigidbody>();
                rb.AddTorque(Vector3.up * 10, ForceMode.Impulse); // makes the blade spin
            }
            else if (spawnable != null && spawnable.name == "LaserHolder")
            {
                target.DoDamage(damage);
                GameObject spawned;
                spawned = Instantiate(spawnable, target.transform.position, Quaternion.Euler(0, Random.Range(1, 360), 0));
                spawned = Instantiate(spawnable, target.transform.position, Quaternion.Euler(0, Random.Range(1, 360), 0));
                spawned = Instantiate(spawnable, target.transform.position, Quaternion.Euler(0, Random.Range(1, 360), 0));
                spawned = Instantiate(spawnable, target.transform.position, Quaternion.Euler(0, Random.Range(1, 360), 0));
            }
            else if (spawnable != null && spawnable.name == "Fireball")
            {
                GameObject spawned;
                spawned = Instantiate(spawnable, target.transform.position, target.transform.rotation);
            }
            else
            {
                target.DoDamage(damage);
            }

        }
        else
        {
            //Do nothing
        }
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
    public override void Setup(Vector3 direction)
    {
        
    }
}