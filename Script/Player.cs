using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Player : MonoBehaviour
{

    //Variables for health
    public int maxHealth = 100;
    public int currentHealth;
    public StatusBar healthbar;


    //Variables for stamina
    public int maxStamina = 100;
    public int currentStamina;
    public StatusBar staminabar;


    //SettingsMenu script for loading settings
    public SettingsMenu settings;

    //Camera reference
    public Camera cam;

    //Accessing GameObject with deadScreen
    public GameObject deadScreen;



    //Spawnpoint
    public Vector3 spawnPosition = new Vector3(1483.698f, 16.13477f, 371.666f);
    private Vector3 defaultPositon = new Vector3(1483.698f, 16.13477f, 371.666f);
    public Vector3 doorRoomPositon = new Vector3(1506.514f,7.426871f,1347.828f);
    private Vector3 labyrinthPositon = new Vector3(513.2903f,8.522545f,1581.985f);


    //Move camera
    public bool mapCameraActive=false;



    public Transform playerBody;

    public Vector3 playerPosition;


    //Sounds
    public AudioSource damageSource;
    public AudioClip takeDamageSound;
    public AudioClip youDiedSound;

    public AudioSource drinkSource;
    public AudioClip drinkSound;
    public AudioClip drinkB;

    public AudioSource pickUpSource;
    public AudioClip pickUpSound;

    public AudioSource flashLightSource;
    public AudioClip flashLightSound;



    //Dead screen variable
    public bool isDead;
   


    //Variable for using items
    public static Player Instance;


    //Variables for picking up trophies
    public bool ParkourTrophyPicked = false;
    public bool DoorTrophyPicked = false;
    public bool LabyrinthTrophyPicked = false;

    //Trophy Items
    public Item parkourTrophy;
    public Item doorTrophy;
    public Item labyrinthTrophy;

    //Key variable
    public bool keyPickedUp = false;

    //Money variable
    public int money=0;
    public TMP_Text moneyText;


    //Reverb
    public AudioReverbZone reverbZone;

    //tutorial variable
    public bool tutorialSeen = false;
    public GameObject tutorialScreen;

    //flashlight
    public GameObject flashlight;
    bool flashlightOn = true;

    //Turning off enemies, when you are dead
    public GameObject enemies;

    //portiong bool
    //public bool isPorting = false;

    

    void Awake()
    {
        Instance=this;
        try
        {
            settings.GetResolution();
            settings.LoadSettings();
            deadScreen.SetActive(false);
        }
        catch
        {
            Debug.Log("Rozbil jsem se");
        }
        
        
    }



    // Start is called before the first frame update
    void Start()
    {
        LoadPlayer();
        settings.LoadSettings();
        AddTrophiesToInventory();

        //Sets max health on the start and updates healthbar
        currentHealth = maxHealth;
        healthbar.SetMaxValue(maxHealth);


        //Sets max stamina on the start and updates staminabar
        currentStamina = maxStamina;
        staminabar.SetMaxValue(maxStamina);  

        Time.timeScale = 0f;

        Cursor.visible = true;

        if(tutorialSeen)
        {
            tutorialScreen.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Time.timeScale = 1f;
            Cursor.visible = false;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        //Testing functions
        
        if (Input.GetKeyDown(KeyCode.Q))
        {
            TakeDamage(20);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            currentHealth = maxHealth;
            healthbar.SetValue(currentHealth);
        }
        
        

        




        currentStamina = (int)staminabar.value;

        if (currentHealth <= 0)
        {
            //isDead=true;
            damageSource.PlayOneShot(youDiedSound);
            YouDied(); 
        }

        

        if(Input.GetKeyDown(KeyCode.F) && !PauseMenu.GameIsPaused && tutorialSeen && !PauseMenu.InventoryOpen && !mapCameraActive && !RaycastScript.Instance.gameFinished && !isDead)
        {
            flashlight.SetActive(flashlightOn);
            flashlightOn = !flashlightOn;
            flashLightSource.PlayOneShot(flashLightSound);
        }
    }  
    
    //Function which waits 3 seconds
    IEnumerator Timer()
    {
        yield return new WaitForSeconds(2);
        
        isDead = false;
        SceneManager.LoadScene("Game");

    }

    IEnumerator RedbullActive()
    {
        yield return new WaitForSeconds(20);

        PlayerMovement.Instance.coolDownValue = 1;
        PlayerMovement.Instance.regenerationSpeed = 20;
        PlayerMovement.Instance.consumingSpeed = 10;
        PlayerMovement.Instance.jumpConsumeValue = 10;
        PlayerMovement.Instance.redbullPower = false;
    }

    //Function thats called when heath is 0 or bellow
    public void YouDied()
    {
        deadScreen.SetActive(true);
        transform.position = spawnPosition;
        RestartGame();
        enemies.SetActive(false);
        Cursor.visible = false;
        if(reverbZone.isActiveAndEnabled)
        {
            reverbZone.enabled=false;
        }
        PlayerMovement.Instance.footstepSound.enabled = false;
        isDead = true;
        StartCoroutine(Timer());
    }

    //Function that will be called after you die
    void RestartGame()
    {
        currentHealth = maxHealth;
        healthbar.SetValue(currentHealth);
        currentStamina = maxStamina;
        staminabar.SetValue(currentStamina);
        SavePlayer();
    }



    //Function that will decrease health
    void TakeDamage(int damage)
    {
        if(!isDead)
        {
            currentHealth -= damage;

            healthbar.SetValue(currentHealth);
            damageSource.PlayOneShot(takeDamageSound);
        }
        
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hurt"))
        {
            TakeDamage((int)Variables.Object(other.gameObject).Get("Damage"));
        }
        else if(other.CompareTag("ReverbZone"))
        {
            reverbZone.enabled=true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("ReverbZone"))
        {
            reverbZone.enabled=false;
        }
    }
    


    //Function that saves players position, health and stamina
    public void SavePlayer()
    {
        SaveSystem.SavePlayer(this);
        Debug.Log("Game Saved " + cam.transform.rotation.x);
    }

    //Function that loads players position, health and stamina
    public void LoadPlayer()
    {
        PlayerData data = SaveSystem.LoadPlayer();

        if(data!=null)
        {
            //Position
            Vector3 position;
            position.x = data.position[0];
            position.y = data.position[1];
            position.z = data.position[2];
            playerBody.transform.position = position;
            playerPosition = position;

            //Health
            currentHealth = data.health;
            healthbar.SetValue(currentHealth);


            //Stamina
            currentStamina = data.stamina;
            staminabar.SetValue(currentStamina);

            //Money
            money = data.money;
            moneyText.text = $"$:{money}";


            

            //Spawn position
            spawnPosition.x = data.spawnPosition[0];
            spawnPosition.y = data.spawnPosition[1];
            spawnPosition.z = data.spawnPosition[2];



            //Trophies
            ParkourTrophyPicked = data.parkourTrophyPicked;
            DoorTrophyPicked = data.doorTrophyPicked;
            LabyrinthTrophyPicked = data.labyrinthTrophyPicked;

            tutorialSeen = data.tutorialFinished;


            Debug.Log("Game Loaded ");
        }
        else
        {
            transform.position = spawnPosition;
        }
    }

    //Function for Increasing/decreasing health when Item is used
    public void IncreaseHealth(int value)
    {
        if(currentHealth+value >maxHealth)
        {
            currentHealth=maxHealth;
        }
        else if (currentHealth+value<=0)
        {
            currentHealth=5;
        }
        else
        {
            currentHealth+= value;
        }

        healthbar.SetValue(currentHealth);

        if(value>0)
        {
            drinkSource.PlayOneShot(drinkSound);
        }
        else
        {
            drinkSource.PlayOneShot(drinkB);
        }
    }

    public void IncreaseStamina()
    {
        PlayerMovement.Instance.coolDownValue = 0.5f;
        PlayerMovement.Instance.regenerationSpeed = 40f;
        PlayerMovement.Instance.consumingSpeed = 5f;
        PlayerMovement.Instance.jumpConsumeValue = 5f;
        PlayerMovement.Instance.redbullPower = true;
        drinkSource.PlayOneShot(drinkSound);
        StartCoroutine(RedbullActive());
    }


    //PickUp Sound function

    public void PlayPickUpSound()
    {
        pickUpSource.PlayOneShot(pickUpSound);
    }


    //Thropy functions
    public void ParkourTrophyPickedUp()
    {
        ParkourTrophyPicked = true;
    }

    public void DoorTrophyPickedUp()
    {
        DoorTrophyPicked = true;
    }

    public void LabyrinthTrophyPickedUp()
    {
        LabyrinthTrophyPicked = true;
    }

    public void AddTrophiesToInventory()
    {
        if(ParkourTrophyPicked)
        {
            InventoryManager.Instance.Add(parkourTrophy);
            Destroy(GameObject.Find("ParkourTrophy"));
        }
        if(DoorTrophyPicked)
        {
            InventoryManager.Instance.Add(doorTrophy);
            Destroy(GameObject.Find("DoorTrophy"));
        }
        if(LabyrinthTrophyPicked)
        {
            InventoryManager.Instance.Add(labyrinthTrophy);
            Destroy(GameObject.Find("LabyrinthTrophy"));
        }
    }

    //Changing spawn position
    public void ChangeSpawnPosition(int i)
    {
        switch(i)
        {
            case 1:
            {
                spawnPosition=defaultPositon;
                break;
            }
            case 2:
            {
                spawnPosition = doorRoomPositon;
                break;
            }
            case 3:
            {
                spawnPosition = labyrinthPositon;
                break;
            }
        }
    }


    //IncreaseMoney
    public void IncreaseMoney(int value)
    {
        money+=value;
        moneyText.text = $"$:{money}";
    }

    public void TutorialSeen()
    {
        tutorialSeen=true;
        Cursor.lockState = CursorLockMode.Locked;
        Time.timeScale = 1f;
    }
}
