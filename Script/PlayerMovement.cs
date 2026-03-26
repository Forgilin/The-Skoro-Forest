using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    private float timer=0;

    public StatusBar staminabar;

    //reference for controller
    public CharacterController controller;

    //speed of our character
    public float speed = 12f;
    public float gravity = -9.81f;
    public float jumpHeight = 3f;


    //things for ground check
    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    //speed of falling
    Vector3 velocity;

    //isGrounded variable
    bool isGrounded;

    //Sounds
    public AudioSource footstepSound;
    public AudioSource jumpSound;
    public AudioClip jump;
    public AudioSource breathing;


    //Inventory gameObject
    public GameObject inventory;

    //PauseMenu script
    public PauseMenu pauseMenu;

    //GameStopped variable
    public bool gameStopped;

    //Redbull effect variables
    public float coolDownValue = 1;
    public float regenerationSpeed = 20;
    public float consumingSpeed = 10;
    public float jumpConsumeValue = 10;
    public bool redbullPower=false;

    public static PlayerMovement Instance;

    private void Awake()
    {
        Instance = this;
    }


    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        //checking if is our character grounded
        isGrounded = Physics.CheckSphere(groundCheck.position, groundDistance, groundMask);

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }


        //getting values of movement
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");


        //footstepSound
        if((!inventory.activeInHierarchy || isGrounded)&& !PauseMenu.GameIsPaused && Player.Instance.tutorialSeen && !PauseMenu.InventoryOpen && !Player.Instance.mapCameraActive && !RaycastScript.Instance.gameFinished && !Player.Instance.isDead)
        {
            if((Input.GetKey(KeyCode.W))||(Input.GetKey(KeyCode.A))||(Input.GetKey(KeyCode.S))||(Input.GetKey(KeyCode.D)))
            {
                footstepSound.enabled = true;
            }
            else
            {
                footstepSound.enabled=false;
            }
        }


        //Checking if game is stopped
        if(pauseMenu.GameStopped())
        {
            gameStopped=true;
        }
        else
        {
            gameStopped=false;
        }




        //speeding by holding shift
        if (Input.GetKey(KeyCode.LeftShift) && staminabar.value>0 && z>0 && !Player.Instance.mapCameraActive)
        {
            if(redbullPower)
            {
                speed = 30;
                footstepSound.pitch=1.4f;
            }
            else
            {
                footstepSound.pitch=1.2f;
                speed = 20;
            }
            staminabar.SetValue(staminabar.value - (consumingSpeed * Time.deltaTime));
            timer = 0;  
        }
        else
        {
            if(redbullPower)
            {
                speed = 18;
                footstepSound.pitch=1.22f;
            }
            else
            {
                footstepSound.pitch=1f;
                speed = 12;
            }
        }

        


        //Stamina refreshing
        if (timer >= coolDownValue)
        {
            staminabar.SetValue(staminabar.value + (regenerationSpeed * Time.deltaTime));
        }

        //breathing sound
        if(staminabar.value<40 && !gameStopped){
                breathing.enabled=true;
            }
            else{
                breathing.enabled=false;
            }

        //Debug.Log(staminabar.value);

        //moving to sides

        if(!Player.Instance.mapCameraActive && !RaycastScript.Instance.MoveToDoorSpawn)
        {
            Vector3 move = transform.right*x+transform.forward * z;
            controller.Move(move * speed * Time.deltaTime);
        }

        //jumping script
        if(Input.GetButtonDown("Jump")&& isGrounded && staminabar.value > jumpConsumeValue && !gameStopped && Player.Instance.tutorialSeen && !Player.Instance.mapCameraActive && !Player.Instance.isDead && !PauseMenu.InventoryOpen && !RaycastScript.Instance.gameFinished)
        {
            if(!inventory.activeInHierarchy)
            {
                jumpSound.PlayOneShot(jump);
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
                //decreasing stamina
                staminabar.SetValue(staminabar.value -jumpConsumeValue);
                timer = 0;
            }
            
        }

        if(!isGrounded)
        {
            footstepSound.enabled=false;
        }


        //simulation of gravity
        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);


        //Presentation functions
        //home
        if(Input.GetKeyDown(KeyCode.Keypad0) && !PauseMenu.GameIsPaused && Player.Instance.tutorialSeen && !PauseMenu.InventoryOpen && !Player.Instance.mapCameraActive && !RaycastScript.Instance.gameFinished && !Player.Instance.isDead)
        {
            transform.position = new Vector3(1483.698f, 16.13477f, 371.666f);
        }
        //challange 1
        if(Input.GetKeyDown(KeyCode.Keypad1) && !PauseMenu.GameIsPaused && Player.Instance.tutorialSeen && !PauseMenu.InventoryOpen && !Player.Instance.mapCameraActive && !RaycastScript.Instance.gameFinished && !Player.Instance.isDead)
        {
            transform.position = new Vector3(492.6481f, 17.12994f, 385.7251f);
        }
        //challange 2
        if(Input.GetKeyDown(KeyCode.Keypad2) && !PauseMenu.GameIsPaused && Player.Instance.tutorialSeen && !PauseMenu.InventoryOpen && !Player.Instance.mapCameraActive && !RaycastScript.Instance.gameFinished && !Player.Instance.isDead)
        {
            transform.position = new Vector3(1504.43f, 6.59558f, 1318.774f);
        }
        //challange 3
        if(Input.GetKeyDown(KeyCode.Keypad3) && !PauseMenu.GameIsPaused && Player.Instance.tutorialSeen && !PauseMenu.InventoryOpen && !Player.Instance.mapCameraActive && !RaycastScript.Instance.gameFinished && !Player.Instance.isDead)
        {
            transform.position = new Vector3(513.5222f, 9.478215f, 1559.674f);
        }
        //parkour done
        if(Input.GetKeyDown(KeyCode.Keypad4) && !PauseMenu.GameIsPaused && Player.Instance.tutorialSeen && !PauseMenu.InventoryOpen && !Player.Instance.mapCameraActive && !RaycastScript.Instance.gameFinished && !Player.Instance.isDead)
        {
            transform.position = new Vector3(446.1424f, 59.65562f, 349.1701f);
        }
        //village
        if(Input.GetKeyDown(KeyCode.Keypad5) && !PauseMenu.GameIsPaused && Player.Instance.tutorialSeen && !PauseMenu.InventoryOpen && !Player.Instance.mapCameraActive && !RaycastScript.Instance.gameFinished && !Player.Instance.isDead)
        {
            transform.position = new Vector3(832.2808f, 11.31012f, 837.636f);
        }
        //labyrinth secret door
        if(Input.GetKeyDown(KeyCode.Keypad6) && !PauseMenu.GameIsPaused && Player.Instance.tutorialSeen && !PauseMenu.InventoryOpen && !Player.Instance.mapCameraActive && !RaycastScript.Instance.gameFinished && !Player.Instance.isDead)
        {
            transform.position = new Vector3(301.9907f, 8.522545f, 1759.637f);
        }

        if(RaycastScript.Instance.MoveToDoorSpawn)
        {
            transform.position = Player.Instance.doorRoomPositon;
            RaycastScript.Instance.MoveToDoorSpawn = false;
        }


    }
}
