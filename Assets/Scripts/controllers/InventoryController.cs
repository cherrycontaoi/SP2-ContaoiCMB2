using System.Collections.Generic;
using UnityEngine;

public class InventoryController : MonoBehaviour
{
    public static InventoryController Instance { get; private set; } // Singleton

    public Display[] displays;
    public int displaysCount;
    void Start()
    {
        displays = GetComponentsInChildren<Display>();
        displaysCount = displays.Length;
    }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }

    public void InitializeDisplays()
    {
        foreach(Display display in displays)
        {
            if (display.displayType == DisplayType.Unlocked)
            {
                display.stock = 5;    
            }
        }
    }

    public float GetItemWholesalePrice(int itemID)
    {
        foreach(Display display in displays)
        {
            if (display.ID == itemID)
            {
                float itemPrice = display.itemPrefab.GetComponent<Item>().wholesalePrice;
                return itemPrice;
            }
        }
        return 0;
    }

    public float GetItemUnlockPrice(int itemID)
    {
        foreach(Display display in displays)
        {
            if (display.ID == itemID)
            {
                float priceToUnlock = display.itemPrefab.GetComponent<Item>().priceToUnlock;
                return priceToUnlock;
            }
        }
        return 0;
    }

    public void UnlockDisplay(int displayID)
    {
        foreach(Display display in displays)
        {
            if (display.ID == displayID)
            {
                display.displayType = DisplayType.Unlocked;
                // display.stock = 3;  // initialize to 3
            }
        }
    }

    public Display GetDisplay(int displayID)
    {
        foreach(Display display in displays)
        {
            if(displayID == display.ID)
            {
                return display;
            }
        }
        return null;
    }

    // to happen at the start of each level (if player bought stuff)
    public void AddDeliveredItems(Dictionary<int, int> delivery)
    {
        foreach(KeyValuePair<int, int> item in delivery)
        {
            Display display = GetDisplay(item.Key);
            display.IncreaseStock(item.Value);
        }
    }

    

}
