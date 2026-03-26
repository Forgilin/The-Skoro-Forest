using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VendingMachine : MonoBehaviour
{
    public static VendingMachine Instance;

    public GameObject cocacola;
    public GameObject redbull;

    Vector3 spawnLocation1 = new Vector3(691.7102f, 12f, 815.3716f);
    Vector3 spawnLocation2 = new Vector3(689.5071f, 12f, 815.3716f);
    
    


    private void Awake()
    {
        Instance = this;
    }

    public void SpawnCan(int id)
    {
        switch (id)
        {
            case 1:
            {
                Rigidbody rb = Instantiate(redbull, spawnLocation1, Quaternion.identity).GetComponent<Rigidbody>();
                break;
            }
            case 2:
            {
                Rigidbody rb = Instantiate(cocacola, spawnLocation2, Quaternion.identity).GetComponent<Rigidbody>();
                break;
            }
        }
    }

}
