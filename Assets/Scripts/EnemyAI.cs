using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    private Transform target;
    private UnityEngine.AI.NavMeshAgent ai;

    void Start()
    {
        ai = GetComponent<UnityEngine.AI.NavMeshAgent>();
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        ai.SetDestination(target.position);
    }
}
