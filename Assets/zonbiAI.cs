using UnityEngine;
using UnityEngine.SceneManagement;

public class ZombieAI : MonoBehaviour
{
    public float speed = 2f;
    private Transform player;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        Vector3 pos = transform.position;
        Vector3 target = player.position;

        target.y = pos.y;
        target.z = pos.z;

        transform.position = Vector3.MoveTowards(
            pos,
            target,
            speed * Time.deltaTime
        );
    }

    // 🔥 これ追加
    void OnCollisionEnter(Collision col)
    {
        Debug.Log("当たった！");

        if (col.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene("Untitled");
        }
    }
}