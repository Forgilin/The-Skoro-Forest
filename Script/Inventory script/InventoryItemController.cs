using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryItemController : MonoBehaviour
{
    public Item item;
    

    public void RemoveItem()
    {
        InventoryManager.Instance.Remove(item);
        Destroy(gameObject);
    }

    public void AddItem(Item newItem)
    {
        item=newItem; 
    }

    public void UseItem()
    {
        switch(item.itemType)
        {
            case Item.ItemType.HealthPotion:
            {
                
                Player.Instance.IncreaseHealth(item.value);
                RemoveItem();
                break;
            }
            case Item.ItemType.StaminaPotion:
            {
                Player.Instance.IncreaseStamina();
                RemoveItem();
                break;
            }
            case Item.ItemType.Trophies:
            {
                break;
            }

        }
        
        InventoryManager.Instance.ListItems();
    }

}
