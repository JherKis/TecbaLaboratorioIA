using UnityEngine;

public class GrenadeExplosion : MonoBehaviour
{
    public float fuseSeconds = 2.5f;
    public float radius = 7f;
    public float damage = 100f;

    void Start() { Destroy(gameObject, fuseSeconds); }

    void OnDestroy()
    {
        if (!Application.isPlaying) return;
        Collider[] hits = Physics.OverlapSphere(transform.position, radius);
        foreach (Collider hit in hits)
        {
            EnemyAI enemy = hit.GetComponentInParent<EnemyAI>();
            if (enemy) enemy.TakeDamage(damage);
        }
        // Efecto visual sencillo de explosión
        GameObject fx = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        fx.name = "ExplosionFX";
        fx.transform.position = transform.position;
        fx.transform.localScale = Vector3.one * radius * 2;
        Collider col = fx.GetComponent<Collider>();
        if (col) Destroy(col);
        Renderer r = fx.GetComponent<Renderer>();
        r.material = new Material(Shader.Find("Standard"));
        r.material.color = new Color(1f, .35f, .05f, .35f);
        Destroy(fx, .25f);
    }
}
