using System.Collections;
using System.Collections.Generic;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class TransactionController : MonoBehaviour
{
    public static TransactionController Instance { get; private set; } // Singleton
    public Customer customer;
    private int playerScore;
    private BagController bagController;
    // private ScoreChecker scoreChecker;
    private List<GameObject> itemsInBasket = new List<GameObject>();
    private GameObject[] customerOrder;
    private CustomerState finalExpression;
    
    // TO DO IN TRANSACTION CONTROLLER
    // - remove every rule checking
    // - focus on money stuff

    void Start()
    {
        bagController = gameObject.GetComponent<BagController>();
        // scoreChecker = gameObject.GetComponent<ScoreChecker>();

        if (bagController == null)
        {
            Debug.Log("No basket found");
        }

    }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }

    public void SetCustomer(Customer newCustomer)
    {
        customer = newCustomer;
    }


    public void Checkout()
    {

        itemsInBasket = bagController.GetActualItemsInBag();
        customerOrder = customer.order.GetItems();

        // Debug.Log("Customer ordered " + customerOrder.Length + " items");
        // Debug.Log("The basket has " + itemsInBasket.Length + " items");

        List<GameObject> itemsToCheck = new List<GameObject>(customerOrder);

        CheckIfSame(itemsInBasket, customerOrder);

        // compare by name, check if the orders match with the basket content
        foreach(GameObject item in itemsInBasket)
        {
            GameObject matchedItem = null;

            foreach(GameObject toCheck in itemsToCheck)
            {
                if (toCheck.name == item.name)
                {
                    matchedItem = toCheck;
                    break;
                }
            }

            if (matchedItem != null)
            {
                itemsToCheck.Remove(matchedItem);
            }
        }

        InventoryController.Instance.DeductCustomerOrderFromStock(itemsInBasket);
        CounterDisplayController.Instance.DisplayPlasticBag(customerOrder.Length);
        CompleteTransaction();
    }

    // instead of deducting score, just put back in the inventory, don't deduct..
    // checking dialogue should handle it
    // "ay bat may ganto, di ako bumili nito. balik ko nalang at sayang."
    private void CheckIfSame(List<GameObject> basketItems, GameObject[] orders)
    {
        List<string> basketCopy = new List<string>();

        foreach(GameObject basketItem in basketItems)
        {
            basketCopy.Add(basketItem.name);
        }

        foreach (GameObject orderItem in orders)
        {
            if (basketCopy.Contains(orderItem.name))
            {
                basketCopy.Remove(orderItem.name);
            }
            // else
            // {
            //     // customer.orderErrors["notSameCount"] = true;    
            //     // scoreChecker.DeductScore(10);   // 10 per item not in the bag
            // }
        }

        // if (basketCopy.Count != 0) scoreChecker.DeductScore(5); // may item sa bag na di order
    }

    private void CompleteTransaction()
    {
        // just make customer happy when walking away
        finalExpression = CustomerState.HappyExpression;


        bagController.ResetBag();
        // scoreChecker.ResetScore();

        StartCoroutine(ByeCustomer());
        
    }

    private IEnumerator ByeCustomer()
    {
        yield return StartCoroutine(CounterDisplayController.Instance.WaitAndClearCoroutine());

        customer.StartEndingDialogue();
        // Destroy(customer.gameObject);
    }

    public CustomerState GetFinalExpression()
    {
        return finalExpression;
    }

}
