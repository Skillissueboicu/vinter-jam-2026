using UnityEngine;
using System.Collections;
using UnityEngine.AI;
using Unity.AI.Navigation;


public class monster : MonoBehaviour
{
     
   [Header("Refference")]
   [SerializeField] private NavMeshAgent navAgent;
    [SerializeField] private Transform Player;


    [Header("Layers")]
    [SerializeField] private LayerMask terrainLayer;
   [SerializeField] private LayerMask playerLayerMask;

    [Header("Patrol")]
    [SerializeField] private float patrolRadius = 10f;
    private Vector3 CurrentPatrolPoint;
    private bool hasPatrolPoint;
  
    [Header("Chase")]
    [SerializeField] private float fairnessSpeed = 0.5f;
    [SerializeField] private float ChaseSpeed = 3f;

    [Header("Detection Range")]
    [SerializeField] private float visionRange = 15f;
    [SerializeField] private float engagementRange = 10f;

    private static GameObject[] persistentObject = new GameObject[1];
    public int objectIndex;

    private bool isPlayerVisible;
    private bool isPlayerInRange;
    private void Start()
    { 
        if (persistentObject[objectIndex] == null)
        {
            persistentObject[objectIndex] = gameObject;
            DontDestroyOnLoad(gameObject);
        }
        else if (persistentObject[objectIndex] != gameObject)
        {
            Destroy(gameObject);
        }
        Patrol();
    }
    private void Awake()
    {
  
        if (Player == null)
        {
            GameObject playerObj = GameObject.Find("Player");
            if (playerObj != null)
            {
                Player = playerObj.transform;
            }
        }
        if (navAgent ==null)
        {
            navAgent = GetComponent<NavMeshAgent>(); 
        }
    }
    private void Update()
    {
        DetectPayer();
        UpdateBehaviorState();
    }
    private void UpdateBehaviorState()
    {
        if (isPlayerVisible==true)
        {
            chasePlayer();
        }
        else
        {
            Patrol();
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, visionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, engagementRange);
    }
    private void DetectPayer()
    {
        isPlayerVisible = Physics.CheckSphere(transform.position, visionRange, playerLayerMask);
        isPlayerInRange = Physics.CheckSphere(transform.position, engagementRange, playerLayerMask);
    }
    private void chasePlayer()
    {
        if (isPlayerVisible==true)
        {
            navAgent.speed = ChaseSpeed;
             navAgent.SetDestination(Player.position);
              if (isPlayerInRange == true)
            {
                navAgent.speed = fairnessSpeed;
            }
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Destroy(collision.gameObject);
        }
    }
    private void FindPatrolPoint()
    {
        float randomX = Random.Range(-patrolRadius, patrolRadius);
        float randomZ = Random.Range(-patrolRadius, patrolRadius);
        Vector3 potentialViewPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);
       
        if  (NavMesh.SamplePosition(potentialViewPoint, out NavMeshHit hit, 10f, NavMesh.AllAreas))
        {
            CurrentPatrolPoint = potentialViewPoint;
            hasPatrolPoint = true;
        }
    }
    private void Patrol()
    {
        if (!hasPatrolPoint)
        {
            FindPatrolPoint();
        }
        if (hasPatrolPoint)
        {
            navAgent.SetDestination(CurrentPatrolPoint);
        }
        if (Vector3.Distance(transform.position, CurrentPatrolPoint) < 3f)
        {
            hasPatrolPoint = false;
        }
    }

}