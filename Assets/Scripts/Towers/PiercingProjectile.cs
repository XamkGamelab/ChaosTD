//using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PiercingProjectile : ProjectileClassScript
{
    Vector3 dir;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
    }
    public override void Setup(Vector3 direction)
    {
        damage = 1;
        lifetime = 5f;
        force = 40f;
        dir = direction;
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;

        transform.rotation = Quaternion.FromToRotation(Vector3.up, direction);

        rb.AddForce(direction * force, ForceMode.Impulse);
    }
    // Update is called once per frame
    private void Update()
    {
        lifetime -= Time.deltaTime;
        if (lifetime <= 0.0f)
        {
            Destroy(gameObject);
        }
    }
    protected override void OnTriggerEnter(Collider other)
    {
        TestEnemy enemy = other.GetComponent<TestEnemy>();
        if (enemy != null)
        {
            Debug.Log("SUN MUTSIS");
            enemy.DoDamage(damage);
        }
        else
        {

        }
    }
}