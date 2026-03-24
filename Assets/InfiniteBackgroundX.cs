using UnityEngine;

public class InfiniteBackgroundX : MonoBehaviour
{
    [Header("Assign two background tiles (same size/material)")]
    public Transform tileA;
    public Transform tileB;

    [Header("Follow target (Camera or Player)")]
    public Transform followTarget;

    [Header("Optional parallax (0=固定, 0.3=遠景, 0.6=近景)")]
    [Range(0f, 1f)]
    public float parallax = 0.3f;

    float tileWidth;
    float startTargetX;

    void Start()
    {
        if (followTarget == null)
            followTarget = Camera.main != null ? Camera.main.transform : null;

        // 幅は Renderer の bounds から取得（Quadなら確実）
        var r = tileA.GetComponent<Renderer>();
        tileWidth = r.bounds.size.x;

        if (followTarget != null) startTargetX = followTarget.position.x;

        // 初期配置がズレてても横に並ぶよう補正
        tileA.position = new Vector3(0, tileA.position.y, tileA.position.z);
        tileB.position = new Vector3(tileA.position.x + tileWidth, tileB.position.y, tileB.position.z);
    }

    void LateUpdate()
    {
        if (followTarget == null) return;

        // パララックス分だけ背景の基準Xを動かす
        float dx = (followTarget.position.x - startTargetX) * parallax;

        // 2枚の中心（基準）を動かす
        tileA.position = new Vector3(tileA.position.x, tileA.position.y, tileA.position.z);
        tileB.position = new Vector3(tileB.position.x, tileB.position.y, tileB.position.z);

        // どっちのタイルが後ろに回るか判定するための「見かけ上のカメラ位置」
        float viewX = startTargetX + dx;

        // タイルの右端よりカメラが進んだら、左側タイルを右へワープ
        float rightEdgeA = tileA.position.x + tileWidth * 0.5f;
        float rightEdgeB = tileB.position.x + tileWidth * 0.5f;

        if (viewX > rightEdgeA)
        {
            // AをBの右に移動
            tileA.position = new Vector3(tileB.position.x + tileWidth, tileA.position.y, tileA.position.z);

            // 参照入れ替え（A/Bをスワップ）
            (tileA, tileB) = (tileB, tileA);
        }
        else if (viewX > rightEdgeB)
        {
            tileB.position = new Vector3(tileA.position.x + tileWidth, tileB.position.y, tileB.position.z);
            (tileA, tileB) = (tileB, tileA);
        }
    }
}

