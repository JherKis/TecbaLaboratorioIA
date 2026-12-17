using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public float detectionRange = 22f;
    public float attackRange = 2f;
    public float attackDamage = 8f;
    public float attackCooldown = 1.2f;
    public float health = 100f;
    Transform player;
    NavMeshAgent agent;
    float nextAttack;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;
    }

    void Update()
    {
        if (!player) return;
        float distance = Vector3.Distance(transform.position, player.position);
        if (distance <= detectionRange)
        {
            if (agent.isOnNavMesh) agent.SetDestination(player.position);
            if (distance <= attackRange && Time.time >= nextAttack)
            {
                nextAttack = Time.time + attackCooldown;
                PlayerVitals vitals = player.GetComponent<PlayerVitals>();
                if (vitals) vitals.TakeDamage(attackDamage);
            }
        }
        else if (agent.isOnNavMesh) agent.ResetPath();
    }

    public void TakeDamage(float amount)
    {
        health -= amount;
        if (health <= 0) Destroy(gameObject);
    }
}
