using UnityEngine;
using UnityEngine.AI; // Namespace ini WAJIB ada untuk mengakses NavMesh Agent

public class AgentController : MonoBehaviour
{
    // Variabel public akan muncul sebagai slot di Inspector Unity
    public Transform tujuan;

    // Variabel private untuk menyimpan referensi komponen
    private NavMeshAgent agent;

    // Start() dipanggil sekali saat objek pertama kali aktif
    void Start()
    {
        // Mengambil komponen NavMeshAgent yang terpasang pada objek yang sama
        agent = GetComponent<NavMeshAgent>();

        // Memberi perintah awal untuk bergerak
        PergiKeTujuan();
    }

    // Kita buat fungsi sendiri agar rapi
    void PergiKeTujuan()
    {
        // Pastikan variabel 'tujuan' sudah diisi di Inspector
        if (tujuan != null)
        {
            // Inilah perintah UTAMA: "Hai agent, tolong atur destinasimu ke posisi objek tujuan"
            agent.SetDestination(tujuan.position);
        }
        else
        {
            Debug.LogError("Tujuan untuk Agent belum diatur!");
        }
    }
}