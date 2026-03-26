using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseLook : MonoBehaviour
{

    public float mouseSensitivity = 100f;

    public Transform playerBody;

    float xRotation = 0f;

    public static MouseLook Instance;

    public SettingsMenu settingsMenu;

    void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        mouseSensitivity = settingsMenu.sensitivity;
    }

    // Update is called once per frame
    void Update()
    {
        //getting input from mouse
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.fixedDeltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.fixedDeltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        if (!PauseMenu.GameIsPaused && !PauseMenu.InventoryOpen && Player.Instance.tutorialSeen && !Player.Instance.mapCameraActive && !RaycastScript.Instance.gameFinished && !PauseMenu.InventoryOpen)
        {
            
            transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            playerBody.Rotate(Vector3.up * mouseX);
        }
    }
}
