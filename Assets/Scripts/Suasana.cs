using UnityEngine;

// Memutar musik latar. Lagunya ganti setiap pemain mengambil poin
public class Suasana : MonoBehaviour
{
    public AudioClip[] lagu;
    public AudioClip laguMenang;
    public float volumeMusik = 0.3f;

    AudioSource suara;
    int nomor = 0;

    void Start()
    {
        suara = gameObject.AddComponent<AudioSource>();
        suara.volume = volumeMusik;
        suara.loop = true;
        suara.clip = lagu[0];
        suara.Play();
    }

    // Dipanggil dari Points.cs
    public void GantiLagu()
    {
        nomor = (nomor + 1) % lagu.Length;
        suara.clip = lagu[nomor];
        suara.Play();
    }

    public void PutarLaguMenang()
    {
        suara.clip = laguMenang;
        suara.Play();
    }
}
