using UnityEngine;

public class GerakPintu : MonoBehaviour
{
    public float kecepatan = 1.0f;
    public float jarak = 5.0f;
    private Vector3 posisiAwal;

    void Start()
    {
        posisiAwal = transform.position;
    }

    void Update()
    {
        // Menggunakan Mathf.PingPong untuk bergerak bolak-balik
        float gerakan = Mathf.PingPong(Time.time * kecepatan, jarak);
        transform.position = posisiAwal + new Vector3(gerakan, 0, 0);
    }
}