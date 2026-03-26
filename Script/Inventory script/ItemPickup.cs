using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemPickup : MonoBehaviour
{

    public Item Item;

    //Raycast for checking if the item is pickupable


    public void Pickup()
    {
        InventoryManager.Instance.Add(Item);
        Player.Instance.PlayPickUpSound();

        if(Item.id == 5)
        {
            Player.Instance.LabyrinthTrophyPickedUp();
            Player.Instance.IncreaseMoney(300);
        }
        else if (Item.id == 6)
        {
            Player.Instance.DoorTrophyPickedUp();
            Player.Instance.IncreaseMoney(200);
        }
        else if (Item.id == 7)
        {
             Player.Instance.ParkourTrophyPickedUp();
             Player.Instance.IncreaseMoney(100);
        }
        else if (Item.id == 8)
        {
            Player.Instance.keyPickedUp = true;
        }
        else if (Item.id == 9)
        {
            Player.Instance.IncreaseMoney(100);
            InventoryManager.Instance.Remove(Item);
        }
        
        Destroy(gameObject);
    }


    private void OnMouseDown()
    {
        if(RaycastScript.Instance.IsUsable())
        {
            Pickup();
        }
    }

}
