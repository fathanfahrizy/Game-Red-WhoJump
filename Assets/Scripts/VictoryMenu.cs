using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Muncul saat pemain mengambil poin terakhir di Taman Langit
public class VictoryMenu : MonoBehaviour
{
    public GameObject panel;
    public Text teksSkor;

    public void Tampilkan()
    {
        teksSkor.text = GetComponent<ScoreManager>().scoreText.text;
        panel.SetActive(true);

        // Game berhenti selama menu terbuka
        FindAnyObjectByType<PlayerManager>().enabled = false;
        Time.timeScale = 0;
    }

    public void MainLagi()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("GameScene");
    }

    public void KeMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
    }
}
