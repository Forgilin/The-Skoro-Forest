using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{

    public NavMeshAgent agent;

    public Transform player;

    public LayerMask whatIsGround, whatIsPlayer;


    //Patroling
    public Vector3 walkPoint;
    bool walkPointSet;
    public float walkPointRange;


    //Attacking
    public float timeBetweenAttacks;
    bool alreadyAttacked;
    public GameObject projectile;


    //States
    public float sightRange, attackRange;
    public bool playerInSightRange, playerInAttackRange;

    //Location for bullet starting
    Vector3 bulletStartLocation;


    //Sounds
    public AudioSource gunSource;
    public AudioClip gunSound;

    //Source
    public AudioSource soundSource;

    //Patrolling
    public List<AudioClip> patrollSounds;

    //Footsteps
    public AudioSource footsteps;


    //Started chasing
    public List<AudioClip> chasingSounds;


    //Lost player
    public List<AudioClip> lostPlayerSounds;

    //Lost Range
    public List<AudioClip> lostRangeSounds;

    //Got in range
    public List<AudioClip> gotInRangeSounds;



    //Sound Timer
    public float patrolSoundTimer=0;
    public float timerValue;

    //Bool for sounds
    public bool hasSeenPlayer = false;
    public bool hasBeenInAttackrange=false;

    

    


    private void Awake()
    {
        //defining player
        player = GameObject.Find("Player").transform;
        agent = GetComponent<NavMeshAgent>();
        timerValue = Random.Range(5f,20f);
    }


    void Update()
    {

        //Testing code for better Ai
        /*
        if(Physics.Raycast(transform.position, player.position - transform.position, out RaycastHit hit, sightRange))
        {
            Debug.Log(hit.transform.name);
            //Vector3 lastKnownPosition;
            if(hit.collider.tag == "PlayerTag")
            {
                playerInSightRange = true;
            }
            else if (hit.collider.tag != "PlayerTag")
            {
                playerInSightRange = false;
            }

        }
        */
        //playerInAttackRange = Physics.CheckSphere(transform.position, attackRange, whatIsPlayer);




        playerInSightRange = Physics.CheckSphere(transform.position, sightRange, whatIsPlayer);

        if(Physics.Raycast(transform.position, player.position - transform.position, out RaycastHit hit, attackRange))
        {
            
            if(hit.collider.tag == "PlayerTag")
            {
                playerInAttackRange = true;
            }
            else if (hit.collider.tag != "PlayerTag")
            {
                playerInAttackRange = false;
            }
        }

        


        if (!playerInSightRange && !playerInAttackRange) Patrolling();
        if (playerInSightRange && !playerInAttackRange) ChasePlayer();
        if (playerInSightRange && playerInAttackRange) AttackPlayer();

    }


    private void Patrolling()
    {
        patrolSoundTimer+=Time.deltaTime;

        if(!PauseMenu.GameIsPaused && !PlayerMovement.Instance.inventory.activeInHierarchy)
        {
            footsteps.enabled = true;
        }
        else
        {
            footsteps.enabled = false;
        }

        if (!walkPointSet) SearchWalkPoint();

        if (walkPointSet)
        {
            agent.SetDestination(walkPoint);
        }

        Vector3 distanceToWalkPoint = transform.position - walkPoint;

        //Walkpoint reached
        if(distanceToWalkPoint.magnitude < 1f)
        {
            walkPointSet = false;
        }


        if(patrolSoundTimer>=timerValue)
        {
            patrolSoundTimer=0;
            timerValue = Random.Range(5f,20f);

            int soundNumber = Random.Range(0,patrollSounds.Count);

            soundSource.PlayOneShot(patrollSounds[soundNumber]);
            
            
            
        }

        if(hasSeenPlayer && !soundSource.isPlaying)
        {
            hasSeenPlayer=false;

            int soundNumber = Random.Range(0,lostPlayerSounds.Count);

            soundSource.PlayOneShot(lostPlayerSounds[soundNumber]);

        }

    }

    private void SearchWalkPoint()
    {
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkPoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        if(Physics.Raycast(walkPoint, -transform.up, 2f, whatIsGround))
        {
            walkPointSet = true;
        }
    }


    private void ChasePlayer()
    {
        
        agent.SetDestination(player.position);


        //Testing code for better Ai
        //walkPoint = player.position;
        //walkPointSet = true;
        /*
        if(Physics.Raycast(transform.position, player.position - transform.position, out RaycastHit hit, sightRange))
        {
            Debug.Log(hit.transform.name);
            if(hit.collider.tag == "PlayerTag")
            {
                walkPoint = player.position;
                walkPointSet = true;
                agent.SetDestination(player.position);


            }
            else if (hit.collider.tag != "PlayerTag")
            {
                agent.SetDestination(walkPoint);
            }
        }
        */
    
        
        

        if(!PauseMenu.GameIsPaused && !PlayerMovement.Instance.inventory.activeInHierarchy)
        {
            footsteps.enabled = true;
        }
        else
        {
            footsteps.enabled = false;
        }  


        patrolSoundTimer=0;

        if(!hasSeenPlayer && !soundSource.isPlaying)
        {

            int soundNumber = Random.Range(0,chasingSounds.Count);

            soundSource.PlayOneShot(chasingSounds[soundNumber]);
            hasSeenPlayer=true;
        }

        if(hasBeenInAttackrange && !soundSource.isPlaying)
        {
            hasBeenInAttackrange=false;

            int soundNumber = Random.Range(0,lostRangeSounds.Count);

            soundSource.PlayOneShot(lostRangeSounds[soundNumber]);

        }
        

    }


    private void AttackPlayer()
    {
        //Stopping enemy from moving while attacking
        agent.SetDestination(transform.position);
        transform.LookAt(player);
        footsteps.enabled = false;


        


        if (!alreadyAttacked)
        {
            //attack code
            bulletStartLocation = transform.position;
            //bulletStartLocation.y+=1f;
            
            Rigidbody rb = Instantiate(projectile, bulletStartLocation, Quaternion.identity).GetComponent<Rigidbody>();

            rb.AddForce(transform.forward * 32f, ForceMode.Impulse);
            rb.AddForce(transform.up * 5f, ForceMode.Impulse);

            gunSource.PlayOneShot(gunSound);
            




            //time between attacks
            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);

            Destroy(rb.gameObject, 5);
            patrolSoundTimer=0;


            if(!hasBeenInAttackrange && !soundSource.isPlaying)
            {

                int soundNumber = Random.Range(0,gotInRangeSounds.Count);

                soundSource.PlayOneShot(gotInRangeSounds[soundNumber]);
                hasBeenInAttackrange=true;
            }



        }

    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }

}
