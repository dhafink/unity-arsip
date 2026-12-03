using UnityEngine;
using UnityEngine.AI;

public class AgentController : MonoBehaviour
{
    public Transform tujuan;
    private NavMeshAgent agent;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        // Selalu perbarui tujuan agent setiap frame
        // Ini agar kita bisa memindahkan target saat game berjalan
        if (tujuan != null)
        {
            agent.SetDestination(tujuan.position);
        }
    }
}