using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] float maxHealth = 100f;
    float current;

    void Awake() => current = maxHealth;

    public void TakeDamage(float amount)
    {
        current -= amount;
        if (current <= 0f) Destroy(gameObject);
    }
}