using UnityEngine;

public class Bulle3Dt : MonoBehaviour
{
    public float speed = 20f;
    private Rigidbody rb;
    private float direction = 1f;

    public void SetDirection(float dir)
    {
        direction = dir;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = new Vector3(direction * speed, 0f, 0f);
    }

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Enemy"))
        {
            Destroy(col.gameObject); // ìGè¡Ç∑
            Destroy(gameObject);     // íeè¡Ç∑
        }
    }
}