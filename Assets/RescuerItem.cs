using UnityEngine;
using UnityEngine.SceneManagement; // シーン切り替えに必要

public class Survivor : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // ゾンビ（TagがZombieのもの）に触れたかチェック
        if (other.CompareTag("Zombie"))
        {
            Debug.Log("救助者が襲われました！ゲームオーバー！");

            // "GameOver" という名前のシーンに移動する
            // ※Unityの設定でこの名前のシーンを作っておく必要があります
            SceneManager.LoadScene("Untitled");
        }
    }
}