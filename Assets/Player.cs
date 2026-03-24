using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("設定")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public Transform visual;

    [Header("移動パラメータ")]
    public float moveSpeed = 5f;
    public float jumpPower = 7f;

    [Header("地面判定")]
    public Transform groundCheck;
    public float groundDistance = 0.2f;
    public LayerMask groundLayer;

    // プライベート変数
    private float facingDir = 1f; // 向き（1: 右, -1: 左）
    private Rigidbody rb;
    private bool isGrounded;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // 1. 移動入力と処理
        float move = Input.GetAxisRaw("Horizontal");
        transform.position += new Vector3(move * moveSpeed * Time.deltaTime, 0f, 0f);

        // 2. 向きの更新
        if (move > 0)
        {
            facingDir = 1f;
            visual.localScale = new Vector3(1, 1, 1);
        }
        else if (move < 0)
        {
            facingDir = -1f;
            visual.localScale = new Vector3(-1, 1, 1);
        }

        // 3. 地面チェック（Raycastによる判定）
        isGrounded = Physics.Raycast(transform.position, Vector3.down, 1.1f);

        // 4. ジャンプ（Sキーでジャンプ）
        if (Input.GetKeyDown(KeyCode.S) && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpPower, rb.linearVelocity.z);
        }

        // 5. 攻撃（Spaceキーで発射）
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    // 弾を発射するメソッド（1つに統一）
    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;

        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        // 【ここを修正！】 Bullet ではなく Bullet3D にします
        Bullet3D b = bullet.GetComponent<Bullet3D>();

        if (b != null)
        {
            Vector3 shootDirection = new Vector3(facingDir, 0, 0);
            b.SetDirection(shootDirection);
        }
    }

    // ステータスリセット（リスタート時などに使用）
    public void ResetStatus()
    {
        transform.position = new Vector3(0, 1, 0);

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
    }
}