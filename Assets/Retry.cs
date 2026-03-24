using UnityEngine;
using UnityEngine.SceneManagement;

public class Retry : MonoBehaviour
{
    // この行が「isGameOver」の定義です。これがないとエラーになります！
    public bool isGameOver = false;

    void Update()
    {
        // Tキーでリスタートする処理
        if (isGameOver && Input.GetKeyDown(KeyCode.T))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}