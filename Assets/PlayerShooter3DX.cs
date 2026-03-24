using UnityEngine;

public class PlayerShooter3DX : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    public Transform visual;

    public float moveSpeed = 5f;

    private float facingDir = 1f;

    void Update()
    {
        float move = Input.GetAxisRaw("Horizontal");

        // 移動
        transform.position += new Vector3(move * moveSpeed * Time.deltaTime, 0f, 0f);

        // 向き更新
        if (move != 0)
        {
            facingDir = Mathf.Sign(move);
            visual.localScale = new Vector3(facingDir, 1, 1);
        }

        // 発射
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        Debug.Log("Shoot called");

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        // --- ここから追加 ---
        Bullet3D b = bullet.GetComponent<Bullet3D>();
        if (b != null)
        {
            // facingDir (1 または -1) を使って、右か左のベクトルを渡す
            b.SetDirection(new Vector3(facingDir, 0, 0));
        }
        // --- ここまで ---

        Debug.Log("Bullet created");
    }
}