using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RaycastScript : MonoBehaviour
{

    //Variables for raycast
    [SerializeField] private int rayLength = 5;
    [SerializeField] private LayerMask layerMaskInteract;
    [SerializeField] private string excludeLayerName = null;


    private MyDoorController raycastedObj;

    [SerializeField] private KeyCode useKey = KeyCode.E;

    [SerializeField] private Image crosshair = null;

    private bool isCrosshairActive;
    public bool MoveToDoorSpawn = false;

    //Is door open
    private bool doOnce;

    //usable
    public bool usable;

    //Sprites for crosshair
    public Sprite crosshairImage;
    public Sprite crosshairActiveImage;


    //Control help and info
    public GameObject helpArea;
    public TMP_Text helpText;
    public TMP_Text helpIconText;

    public GameObject infoTextObject;
    public TMP_Text infoText;

    //IsDoorOpen
    bool isDoorOpen=false;

    //Game Won screen
    public GameObject gameWon;

    //Sounds
    public AudioSource voiceSource;
    public AudioClip notEnoughMoneySound;
    public AudioClip noKeySound;
    public AudioClip completeChallangeSound;
    public AudioClip completeAllChallangesSound;

    public AudioClip buttonSound;
    public AudioClip wrongDoor;
    public AudioClip vendingMachineSound;

    public AudioSource winningSource;
    public AudioClip winningSound;

    public bool gameFinished = false;


    public static RaycastScript Instance;

    private void Awake()
    {
        Instance = this;
    }



    // Update is called once per frame
    void Update()
    {
        RaycastHit hit;
        int mask = 1 << LayerMask.NameToLayer(excludeLayerName) | layerMaskInteract.value;

        if(Physics.Raycast(transform.position, transform.forward, out hit, rayLength, mask))
        {
            usable=true;
            helpArea.SetActive(true);

            switch(hit.collider.tag)
            {
                case "InteractiveObject":
                {
                    if (doOnce == false)
                    {
                        raycastedObj = hit.collider.gameObject.GetComponent<MyDoorController>();
                        CrosshairChange(true);
                    }

                    helpIconText.text="E";

                    if(isDoorOpen)
                    {
                        helpText.text = "Zavřít";
                    }
                    else
                    {
                        helpText.text = "Otevřít";
                    }

                    isCrosshairActive = true;
                    doOnce = true;

                    if (Input.GetKeyDown(useKey))
                    {
                        raycastedObj.PlayAnimation();
                        isDoorOpen=!isDoorOpen;
                    }
                    
                    break;
                }
                case "KillerDoor":
                {
                    if (doOnce == false)
                    {
                        raycastedObj = hit.collider.gameObject.GetComponent<MyDoorController>();
                        CrosshairChange(true);
                    }

                    helpIconText.text="E";
                    helpText.text = "Otevřít";

                    isCrosshairActive = true;
                    doOnce = true;

                    if (Input.GetKeyDown(useKey))
                    {
                        MoveToDoorSpawn = true;
                        voiceSource.PlayOneShot(wrongDoor);
                    }
                    break;
                }

                case "Usable":
                {
                    CrosshairChange(true);
                    isCrosshairActive = true;
                    helpIconText.text="LMB";
                    helpText.text = "Sebrat";
                    
                    break;
                }
                case "DefaultSpawnpointButton":
                {
                    if (doOnce == false)
                    {
                        CrosshairChange(true);
                    }

                    helpIconText.text="E";
                    helpText.text = "Nastavit Spawnpoint";

                    isCrosshairActive = true;
                    doOnce = true;

                    if (Input.GetKeyDown(useKey))
                    {
                        Player.Instance.ChangeSpawnPosition(1);
                        if(!voiceSource.isPlaying)
                        {
                            voiceSource.PlayOneShot(buttonSound);
                        }
                        infoText.text = "Spawnpoint Nastaven";
                        infoTextObject.SetActive(true);
                        StartCoroutine(Timer());
                        //Player.Instance.SavePlayer();
                        
                    }
                    break;
                }
                //Loading broke, game mechanic was changed, this code is now useless
                /*
                case "DoorRoomSpawnpointButton":
                {
                    if (doOnce == false)
                    {
                        raycastedObj = hit.collider.gameObject.GetComponent<MyDoorController>();
                        CrosshairChange(true);
                    }

                    helpIconText.text="E";
                    helpText.text = "Nastavit Spawnpoint";

                    isCrosshairActive = true;
                    doOnce = true;

                    if (Input.GetKeyDown(useKey))
                    {
                        Player.Instance.ChangeSpawnPosition(2);
                        if(!voiceSource.isPlaying)
                        {
                            voiceSource.PlayOneShot(buttonSound);
                        }
                        infoText.text = "Spawnpoint Nastaven";
                        infoTextObject.SetActive(true);
                        StartCoroutine(Timer());
                        //Player.Instance.SavePlayer();
                    }
                    break;
                }
                */
                case "LabyrinthSpawnpointButton":
                {
                    if (doOnce == false)
                    {
                        CrosshairChange(true);
                    }

                    helpIconText.text="E";
                    helpText.text = "Nastavit Spawnpoint";

                    isCrosshairActive = true;
                    doOnce = true;

                    if (Input.GetKeyDown(useKey))
                    {
                        Player.Instance.ChangeSpawnPosition(3);
                        if(!voiceSource.isPlaying)
                        {
                            voiceSource.PlayOneShot(buttonSound);
                        }
                        infoText.text = "Spawnpoint Nastaven";
                        infoTextObject.SetActive(true);
                        StartCoroutine(Timer());
                        //Player.Instance.SavePlayer();
                    }
                    break;
                }
                case "LabyrinthDoor":
                {
                    if (doOnce == false)
                    {
                        raycastedObj = hit.collider.gameObject.GetComponent<MyDoorController>();
                        CrosshairChange(true);
                    }

                    helpIconText.text="E";

                    if(isDoorOpen)
                    {
                        helpText.text = "Zavřít";
                    }
                    else
                    {
                        helpText.text = "Otevřít";
                    }

                    isCrosshairActive = true;
                    doOnce = true;

                    if (Input.GetKeyDown(useKey) && Player.Instance.keyPickedUp)
                    {
                        raycastedObj.PlayAnimation();
                        isDoorOpen=!isDoorOpen;
                    }
                    else if (Input.GetKeyDown(useKey) && !Player.Instance.keyPickedUp)
                    {
                        infoText.text = "Potřebuješ klíč, budeš ho muset najít";
                        if(!voiceSource.isPlaying)
                        {
                            voiceSource.PlayOneShot(noKeySound);
                        }
                        infoTextObject.SetActive(true);
                        StartCoroutine(Timer());
                    }
                    
                    break;
                }

                case "LabyrinthMainDoor":
                {
                    if (doOnce == false)
                    {
                        raycastedObj = hit.collider.gameObject.GetComponent<MyDoorController>();
                        CrosshairChange(true);
                    }

                    helpIconText.text="E";

                    if(isDoorOpen)
                    {
                        helpText.text = "Zavřít";
                    }
                    else
                    {
                        helpText.text = "Otevřít";
                    }

                    isCrosshairActive = true;
                    doOnce = true;

                    if (Input.GetKeyDown(useKey) && Player.Instance.DoorTrophyPicked)
                    {
                        raycastedObj.PlayAnimation();
                        isDoorOpen=!isDoorOpen;
                    }
                    else if (Input.GetKeyDown(useKey) && !Player.Instance.DoorTrophyPicked) 
                    {
                        infoText.text = "Nejdřív musíš dokončit Arénu s dveřmi";
                        if(!voiceSource.isPlaying)
                        {
                            voiceSource.PlayOneShot(completeChallangeSound);
                        }
                        infoTextObject.SetActive(true);
                        StartCoroutine(Timer());
                    }
                    
                    break;
                }

                case "DoorRoomMainDoor":
                {
                    if (doOnce == false)
                    {
                        raycastedObj = hit.collider.gameObject.GetComponent<MyDoorController>();
                        CrosshairChange(true);
                    }

                    helpIconText.text="E";

                    if(isDoorOpen)
                    {
                        helpText.text = "Zavřít";
                    }
                    else
                    {
                        helpText.text = "Otevřít";
                    }

                    isCrosshairActive = true;
                    doOnce = true;

                    if (Input.GetKeyDown(useKey) && Player.Instance.ParkourTrophyPicked)
                    {
                        raycastedObj.PlayAnimation();
                        isDoorOpen=!isDoorOpen;
                    }
                    else if (Input.GetKeyDown(useKey) && !Player.Instance.ParkourTrophyPicked)
                    {
                        infoText.text = "Nejdřív musíš dokončit Parkour challange";
                        if(!voiceSource.isPlaying)
                        {
                            voiceSource.PlayOneShot(completeChallangeSound);
                        }
                        infoTextObject.SetActive(true);
                        StartCoroutine(Timer());
                    }
                    break;
                }

                case "CocaColaVendingMachine":
                {
                    if (doOnce == false)
                    {
                        CrosshairChange(true);
                    }

                    helpIconText.text="E";
                    helpText.text = "Koupit - 5$";

                    isCrosshairActive = true;
                    doOnce = true;

                    if (Input.GetKeyDown(useKey) && Player.Instance.money>=5)
                    {
                        Player.Instance.IncreaseMoney(-5);
                        VendingMachine.Instance.SpawnCan(2);
                        voiceSource.PlayOneShot(vendingMachineSound); 
                    }
                    else if (Input.GetKeyDown(useKey) && Player.Instance.money<5)
                    {
                        infoText.text = "Nemáš dostatek financí";
                        if(!voiceSource.isPlaying)
                        {
                            voiceSource.PlayOneShot(notEnoughMoneySound);
                        }
                        infoTextObject.SetActive(true);
                        StartCoroutine(Timer());
                    }
                    break;
                }

                case "RedbullVendingMachine":
                {
                    if (doOnce == false)
                    {
                        CrosshairChange(true);
                    }

                    helpIconText.text="E";
                    helpText.text = "Koupit - 5$";

                    isCrosshairActive = true;
                    doOnce = true;

                    if (Input.GetKeyDown(useKey) && Player.Instance.money>=5)
                    {
                        Player.Instance.IncreaseMoney(-5);
                        VendingMachine.Instance.SpawnCan(1);
                        voiceSource.PlayOneShot(vendingMachineSound);
                        
                    }
                    else if (Input.GetKeyDown(useKey) && Player.Instance.money<5)
                    {
                        infoText.text = "Nemáš dostatek financí";
                        if(!voiceSource.isPlaying)
                        {
                            voiceSource.PlayOneShot(notEnoughMoneySound);
                        }
                        infoTextObject.SetActive(true);
                        StartCoroutine(Timer());
                    }
                    
                    break;
                }

                case "Bed":
                {
                    if (doOnce == false)
                    {
                        CrosshairChange(true);
                    }

                    helpIconText.text="E";
                    helpText.text = "Dokončit hru";

                    isCrosshairActive = true;
                    doOnce = true;

                    if (Input.GetKeyDown(useKey) && Player.Instance.ParkourTrophyPicked &&  Player.Instance.DoorTrophyPicked && Player.Instance.LabyrinthTrophyPicked &&!gameFinished)
                    {
                        Player.Instance.SavePlayer();
                        Time.timeScale = 0f;
                        Cursor.lockState = CursorLockMode.Confined;
                        Cursor.visible = true;
                        gameWon.SetActive(true);
                        winningSource.PlayOneShot(winningSound);
                        gameFinished = true;
                        
                    }
                    else if (Input.GetKeyDown(useKey) && !Player.Instance.LabyrinthTrophyPicked)
                    {
                        infoText.text = "Nejdříve musíš získat všechny 3 trofeje";
                        if(!voiceSource.isPlaying)
                        {
                            voiceSource.PlayOneShot(completeAllChallangesSound);
                        }
                        infoTextObject.SetActive(true);
                        StartCoroutine(Timer());
                    }
                    
                    break;
                }

                default:
                {
                    CrosshairChange(false);
                    doOnce = false;
                    helpArea.SetActive(false);
                    break;
                }

            }
        }
        else
        {
            if (isCrosshairActive)
            {
                CrosshairChange(false);
                doOnce = false;
                usable=false;
                helpArea.SetActive(false);
            }
        }




        //Changing crosshair, when looking at something, that can be activatable
        void CrosshairChange(bool on)
        {
            if (on && !doOnce)
            {
                crosshair.sprite=crosshairActiveImage;
                //crosshair.color = Color.red;
            }
            else
            {
                crosshair.sprite=crosshairImage;
                //crosshair.color = Color.white;
                isCrosshairActive = false;
            }
        }
    }

    public bool IsUsable()
        {
            return usable;
        }


    IEnumerator Timer()
    {
        yield return new WaitForSeconds(2.5f);
        infoTextObject.SetActive(false);
    }
}
