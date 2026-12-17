using UnityEngine;

public class PlayerVitals : MonoBehaviour
{
    [Range(0, 100)] public float health = 100;
    [Range(0, 100)] public float shield = 100;
    [Range(0, 100)] public float energy = 100;
    public float sprintDrain = 24f;
    public float energyRecovery = 16f;
    public bool IsDead => health <= 0;
    bool sprinting;

    public void SetSprinting(bool value) { sprinting = value; }

    void Update()
    {
        if (sprinting && energy > 0) energy = Mathf.Max(0, energy - sprintDrain * Time.deltaTime);
        else energy = Mathf.Min(100, energy + energyRecovery * Time.deltaTime);
    }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;
        float remaining = amount;
        float absorbed = Mathf.Min(shield, remaining);
        shield -= absorbed;
        remaining -= absorbed;
        health = Mathf.Max(0, health - remaining);
        if (health <= 0) Debug.Log("Jugador eliminado.");
    }

    public void Restore(float healthAmount, float shieldAmount)
    {
        health = Mathf.Min(100, health + healthAmount);
        shield = Mathf.Min(100, shield + shieldAmount);
    }
}
