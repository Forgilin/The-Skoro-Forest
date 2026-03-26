using UnityEngine;

[CreateAssetMenu(fileName ="New Item", menuName ="Item/Creat New Item")]

public class Item : ScriptableObject
{
    public int id;
    public string itemName;
    public int value;
    public Sprite icon;
    public ItemType itemType;


    public enum ItemType
    {
        HealthPotion,
        StaminaPotion,
        Trophies
    }
}
