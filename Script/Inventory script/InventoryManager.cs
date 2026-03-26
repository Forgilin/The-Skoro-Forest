using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryManager : MonoBehaviour
{

    public Transform ItemContent;
    public GameObject InventoryItem;

    public static InventoryManager Instance;

    public InventoryItemController[] InventoryItems;


    public List<Item> Items = new List<Item>();

    private void Awake()
    {
        Instance = this;
    }


    public void Add(Item item)
    {
        Items.Add(item);
    }

    public void Remove(Item item)
    {
        Items.Remove(item);
    }

    public void ListItems()
    {
        //cleaning inventory before loading all items
        foreach(Transform item in ItemContent)
        {
            Destroy(item.gameObject);
        }


        foreach(var item in Items)
        {
            GameObject obj = Instantiate(InventoryItem, ItemContent);
            obj.GetComponent<InventoryItemController>().item = item;
            TextMeshProUGUI itemName = obj.transform.Find("ItemName").GetComponent<TextMeshProUGUI>();
            Image itemIcon = obj.transform.Find("ItemIcon").GetComponent<Image>();

            itemName.text = item.itemName;
            itemIcon.sprite = item.icon;

        }

        SetInvenotoryItems();
    }


    public void SetInvenotoryItems()
    {
        InventoryItems = ItemContent.GetComponentsInChildren<InventoryItemController>();
        
        for (int i =0;i<Items.Count;i++)
        {
            InventoryItems[i].AddItem(Items[i]);
        }
    }


}
