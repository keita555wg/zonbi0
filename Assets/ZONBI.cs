using UnityEngine;
using UnityEngine.AI;

public class ZombieFollow : MonoBehaviour
{
    public Transform player;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        // 停止距離を2.5mに設定（これで重ならなくなります）
        if (agent != null)
        {
            agent.stoppingDistance = 2.5f;
        }
    }

    void Update()
    {
        // プレイヤーを自動検索
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }

        if (player != null && agent != null)
        {
            // 【重要】ターゲットのXとZだけを使い、高さ(Y)はゾンビ自身の高さに固定する
            // これにより、プレイヤーの「一個分上」を目指さなくなります
            Vector3 targetPos = new Vector3(player.position.x, transform.position.y, player.position.z);

            agent.SetDestination(targetPos);

            // ついでに：プレイヤーの方向に合わせて左右を向く（2Dスプライト用）
            if (player.position.x > transform.position.x)
            {
                transform.localScale = new Vector3(-1, 1, 1); // 右向き
            }
            else
            {
                transform.localScale = new Vector3(1, 1, 1);  // 左向き
            }
        }
    }
}