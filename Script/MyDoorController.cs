using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MyDoorController : MonoBehaviour
{
    private Animator doorAnim;

    private bool doorOpen = false;

    //door sound
    public AudioSource doorOpening;
    public AudioClip doorsound;

    private void Awake()
    {
        doorAnim = gameObject.GetComponent<Animator>();
    }

    public void PlayAnimation()
    {
        if(doorAnim.GetCurrentAnimatorStateInfo(0).normalizedTime > 1)
        {
            if (!doorOpen)
            {
                doorAnim.Play("DoorOpen", 0, 0.0f);
                doorOpen = true;
                doorOpening.PlayOneShot(doorsound);
            }
            else
            {
                doorAnim.Play("DoorClose", 0, 0.0f);
                doorOpen = false;
                doorOpening.PlayOneShot(doorsound);
            }

            }
    }



}
