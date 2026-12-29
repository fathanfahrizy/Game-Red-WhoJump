using UnityEngine;

public class Point : MonoBehaviour
{
    public int pointValue = 1; // You can set this in the Inspector
    public bool finish;        // dicentang di poin terakhir (Taman Langit)
    public GameObject berikutnya; // poin yang baru muncul setelah poin ini diambil

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Add score
            FindObjectOfType<ScoreManager>().AddScore(pointValue);

            if (finish)
            {
                FindObjectOfType<Suasana>().PutarLaguMenang();
                FindObjectOfType<VictoryMenu>().Tampilkan();
            }
            else
            {
                FindObjectOfType<Suasana>().GantiLagu();
            }

            if (berikutnya != null)
                berikutnya.SetActive(true);

            // Destroy the point object
            Destroy(gameObject);
        }
    }
}