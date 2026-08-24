using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class EnemyObjectiveAttack : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField]private int damage;
    public Transform gateObjective;

    [SerializeField]float attackDistance;

    private bool inAttackRange;


    //References
    private NavMeshAgent agent;

    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        agent.SetDestination(new Vector3(gateObjective.position.x, gateObjective.position.y, gateObjective.position.z));

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        DistanceFromGate();
    }


    private void DamageObjective()
    {
        if(inAttackRange == false) return;
        gateObjective.GetComponent<ObjectiveHealth>().TakeDamage(damage, transform);
        
    }





    void DistanceFromGate()
    {
        float distance = (transform.position - gateObjective.position).sqrMagnitude;

        if(distance <= attackDistance * attackDistance)
        {
            inAttackRange = true;
            animator.SetTrigger("Attack");
            agent.isStopped = true;
        }
        else
        {
            inAttackRange = false;
            agent.isStopped = false;
        }
    }


}
