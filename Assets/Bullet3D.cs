using UnityEngine;

public class Bullet3D : MonoBehaviour
{
    public float speed = 10f;
    private Vector3 _direction;

    public void SetDirection(Vector3 dir)
    {
        _direction = dir.normalized;
    }

    void Update()
    {
        transform.position += _direction * speed * Time.deltaTime;
    }

    // トリガー判定（すり抜ける設定用）
    private void OnTriggerEnter(Collider other)
    {
        HitProcess(other.gameObject);
    }

    // 衝突判定（物理的にぶつかる設定用）
    private void OnCollisionEnter(Collision collision)
    {
        HitProcess(collision.gameObject);
    }

    // 共通のヒット処理
    private void HitProcess(GameObject target)
    {
        if (target.CompareTag("Player")) return;

        if (target.CompareTag("Zombie"))
        {
            Debug.Log("ゾンビを倒した！");
            Destroy(target);
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Destroy(gameObject, 3f); // 3秒で自動消滅
    }
}