using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Order : MonoBehaviour
{
    [SerializeField] private GameObject[] itemsToBuy;
    private GameObject[] paninda;   // all the paninda
    private List<GameObject> listToBuy = new List<GameObject>();
    private int totalItemsToBuy;

    // public OrderType orderType;
    public GameObject optionalItem;
    public float totalPrice;
  
    public void GenerateOrder()
    {
        paninda = Resources.LoadAll<GameObject>("Prefabs/ItemPrefabs");     // get all paninda GameObjects 

        if (paninda.Length == 0)
        {
            Debug.Log("No assets found at the Prefabs folder!");
            return;
        }

        totalItemsToBuy = Random.Range(7,10);
        CreateOrder();
        
        
        itemsToBuy = new GameObject[totalItemsToBuy];

        // populate gameobject[]
        for(int i=0; i<itemsToBuy.Length; i++)
        {
            itemsToBuy[i] = listToBuy[i];
        }

        GetTotalPrice();

        foreach(GameObject item in itemsToBuy)
        {
            Debug.Log(item.name);
        }
    }

    private void CreateOrder()
    {
        GenerateRandomOrder(totalItemsToBuy);
        // randomize order type
        // int index = Random.Range(0,2);
        // orderType = (OrderType) index;

        // if(orderType == OrderType.Random)
        // {
        //     GenerateRandomOrder(totalItemsToBuy);
        // }
        // // else if (orderType == OrderType.Budgeted)
        // // {
        // //     GenerateBudgetedOrder();
        // // }
        // else
        // {
        //     GenerateRandomOptionalOrder();
        // }
    }

    private void GenerateRandomOrder(int itemsNum)
    {
        int index;

        if (InventoryController.Instance.beerIsUnlocked && InventoryController.Instance.DoesItHaveStock(3))
        {
            if (IncludeUnlockedItem(3))
            {
                itemsNum--;
            }
        }

        if (InventoryController.Instance.ginIsUnlocked && InventoryController.Instance.DoesItHaveStock(14))
        {
            if (IncludeUnlockedItem(14))
            {
                itemsNum--;
            }
        }

        for (int i=0; i<itemsNum; i++)
        {
            index = Random.Range(0, paninda.Length);

            Item panindaItem = paninda[index].GetComponent<Item>();

            if (panindaItem.itemID == 3 || panindaItem.itemID == 14)
            {
                i--;    // already checked at the start whether to include or not
            }
            else
            {
                if (InventoryController.Instance.DoesItHaveStock(panindaItem.itemID))
                {
                    listToBuy.Add(paninda[index]);    
                }
                else
                {
                    i--;    // no stock
                }
            }
        }
    }

    // private void GenerateBudgetedOrder()
    // {
    //     int index = Random.Range(0,3);
    //     BudgetedOrderType budgetedOrder = (BudgetedOrderType) index;    // random
        
    //     // SARDINES ULAM            
    //     //  - Bawang
    //     //  - Sardines Green
    //     //  - Sibuyas
    //     //  - Kamatis
        
    // }

    // private void GenerateRandomOptionalOrder()
    // {
    //     GenerateRandomOrder(totalItemsToBuy-1);
        
        
    // }

    private bool IncludeUnlockedItem(int ID)
    {
        // 0 - add, 1 - don't add
        int index = Random.Range(0,2);
        if (index == 0)
        {
            listToBuy.Add(GetSpecificPaninda(ID));
            return true;
        }
        return false;
    }

    private GameObject GetSpecificPaninda(int ID)
    {
        foreach(GameObject specificPaninda in paninda)
        {
            Item item = specificPaninda.GetComponent<Item>();
            if (item.itemID == ID)
            {
                return specificPaninda;
            }
        }
        return null;
    }

    // shuffle list
    public GameObject[] GetItems()
    {
        GameObject[] shuffledList = itemsToBuy.ToArray();

        for (int i=0; i<shuffledList.Length; i++)
        {
            GameObject temp = shuffledList[i];
            int index = Random.Range(i, shuffledList.Length);
            shuffledList[i] = shuffledList[index]; 
            shuffledList[index] = temp;
        }

        return shuffledList;
    }   

    public void GetTotalPrice()
    {
        foreach(GameObject item in itemsToBuy)
        {
            Item itemComponent = item.GetComponent<Item>();
            totalPrice += itemComponent.sellingPrice;
        }

        Debug.Log("total price: " + totalPrice);
    }


}

// public enum OrderType
// {
//     Random,
//     // Budgeted,
//     RandomOptional
// }

// public enum BudgetedOrderType
// {
//     SardinesUlam,
//     NoodlesUlam,
//     AdoboStuff
// }