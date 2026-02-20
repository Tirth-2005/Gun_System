using UnityEngine;

public class Target : MonoBehaviour
{
    public float health =50f;

    public void GetDamage(float amount)
    {
        health -= amount;
        if (health <= 0f)
        {
            Kill();
        }
    }

    void Kill()
    {
        Destroy(gameObject);
    }
}
