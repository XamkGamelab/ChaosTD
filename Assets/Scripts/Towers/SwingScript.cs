using UnityEngine;

public class SwingScript : ProjectileClassScript
{
    public float offset = 0f; // SET IN INSPECTOR
    public float heightOffset;
    public override void Setup(Vector3 direction)
    {
        damage = 2.5f;
        lifetime = 0.5f;
        //First set the rotation, THEN the offset
        transform.rotation = Quaternion.FromToRotation(Vector3.forward ,direction);
        transform.position += transform.forward * offset + Vector3.up * heightOffset;
        AreaDamage(transform.position, transform.localScale, transform.rotation);
    }
    void Start()
    {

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

    void AreaDamage(Vector3 center, Vector3 size, Quaternion rotation)
    {
        Collider[] hitColliders = Physics.OverlapBox(center, size/2, rotation);
        foreach (var hitCollider in hitColliders)
        {
            TestEnemy enemy = hitCollider.GetComponent<TestEnemy>();
            if (enemy != null)
            {
                enemy.DoDamage(damage);
            }
        }
    }
}
