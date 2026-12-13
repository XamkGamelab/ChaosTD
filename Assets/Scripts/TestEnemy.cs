using UnityEngine;

public class TestEnemy : MonoBehaviour
{
    public float currentHP;
    public int damage;
    public float currentSpeed;
    public float armor;
    public int score;
    public float meshYOffset;
    public int round;
    public int cost;

    public EnemyMovementManager movementManager;
    public float DistanceTravelled { get; set; }

    public void Initialize(Enemy data, EnemyMovementManager mvmntMngr)
    {
        cost = data.cost;
        currentHP = data.HP + Mathf.Pow(1.1f, round -1); // Exponential raise in hp
        currentSpeed = data.speed;
        armor = data.armor;
        gameObject.name = data.enemyName;
        score = data.score;
        meshYOffset = GetOffset();
        currentSpeed = currentSpeed + (round * 0.5f * currentSpeed);
        

        movementManager = mvmntMngr;        // For destruction

        transform.localScale *= data.size;  // Assuming size is uniform

        DistanceTravelled = 0f;
    }
    float GetOffset()
    {
        Mesh mesh = gameObject.GetComponent<MeshFilter>().mesh;
        Bounds bounds = mesh.bounds;
        return bounds.size.y / 2;
    }
    public int GetDamage()
    {
        return damage;
    }

    public void DoDamage(float damage) // Damage is a positive value
    {
        currentHP -= damage;
        if (currentHP <= 0)
        {
            movementManager.RemoveEnemy(this, true);
        }
    }
    private void OnDestroy()
    {
        Debug.Log("Enemy " + name + " died!");
        Destroy(gameObject);
    }
}
