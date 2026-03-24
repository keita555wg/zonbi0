using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;   // プレイヤー
    public float smooth = 5f;  // 追従の滑らかさ
    private float offsetZ;     // Z距離
    private float offsetY;     // Y高さ固定

    void Start()
    {
        offsetZ = transform.position.z - target.position.z;
        offsetY = transform.position.y - target.position.y;
    }

    void LateUpdate()
    {
        // カメラの横方向（X）だけ Player を追う
        Vector3 pos = transform.position;
        pos.x = Mathf.Lerp(pos.x, target.position.x, Time.deltaTime * smooth);

        // Y と Z は元の高さ・奥行きを保つ
        pos.y = target.position.y + offsetY;
        pos.z = target.position.z + offsetZ;

        transform.position = pos;
    }
}
