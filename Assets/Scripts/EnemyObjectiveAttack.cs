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

    public float attackDelay;

    private float nextAttackTime;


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
    void Update()
    {
        DistanceFromGate();
    }


    private void DamageObjective() // on the animation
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
            agent.isStopped = true;
            if(Time.time >= nextAttackTime)
            {
                animator.SetTrigger("Attack");
                nextAttackTime = Time.time + attackDelay;
            }
        }
        else
        {
            inAttackRange = false;
            agent.isStopped = false;
        }
    }


}
