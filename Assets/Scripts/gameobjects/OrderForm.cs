using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OrderForm : MonoBehaviour
{
    public static OrderForm Instance { get; private set; }
    public GameObject orderForm;
    
    public OrderFormItem fieldPrefab;
    public OrderFormLockedItem lockedFieldPrefab;
    public Button buyButton;
    public Button cancelButton;
    public Transform itemsContainer;
    public TMP_Text totalAmount;

    public float totalAmountToPay;
    public bool isActive;

    // to be passed to the inventory controller
    public Dictionary<int, int> supplierOrder = new Dictionary<int, int>(); // <ID, qty>

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);   // make only 1 instance
    }

    private void Update()
    {
        if (!isActive) return;

        GetTotalAmountToPay();
        totalAmount.text = totalAmountToPay.ToString();
    }

    public void OnBuyClick()
    {
        OrderFormItem[] formFields = orderForm.GetComponentsInChildren<OrderFormItem>();
        OrderFormLockedItem[] lockedFormFields = orderForm.GetComponentsInChildren<OrderFormLockedItem>();

        
        foreach(OrderFormItem formField in formFields)
        {
            int qty = int.Parse(formField.quantity.text);
            if (qty > 0)
            {
                // add checker: if key already exists in the dictionary, just update the qty
                supplierOrder.Add(formField.itemID, qty);   
                
            }  
        }

        foreach(OrderFormLockedItem lockedFormField in lockedFormFields)
        {
            if (lockedFormField.unlockItem.isOn)
            {
                supplierOrder.Add(lockedFormField.itemID, 3);   // add 3 initially
                // InventoryController.Instance.UnlockDisplay(lockedFormField.itemID); // unlock the display
            }
        }

        // add validation -> does the player have enough money to buy

        foreach(KeyValuePair<int, int> order in supplierOrder)
        {
            Debug.Log($"ID: {order.Key}, Qty: {order.Value}");
        }
        
        GameStats.Instance.hasDelivery = true;
        CloseOrderForm();
    }

    public void OnCancelClick()
    {
        orderForm.SetActive(false);
        isActive = false;
    }

    public void OpenOrderForm()
    {
        orderForm.SetActive(true);
        FillOrderForm();
        isActive = true;
    }

    public void CloseOrderForm()
    {
        orderForm.SetActive(false);
        isActive = false;
    }

    public void ResetOrderForm()
    {
        foreach(Transform child in itemsContainer)
        {
            Destroy(child.gameObject);
        }
    }
    
    private void FillOrderForm()
    {
        ResetOrderForm();
        Display[] displays = InventoryController.Instance.displays;

        foreach(Display display in displays)
        {
            if (display.displayType == DisplayType.Unlocked)
            {
                var orderFormItem = Instantiate(fieldPrefab, itemsContainer);
                orderFormItem.SetFormItem(display.itemPrefab);  
            }
            else
            {
                var orderFormLockedItem = Instantiate(lockedFieldPrefab, itemsContainer);
                orderFormLockedItem.SetFormItem(display.itemPrefab);
            }

        }
        
    }
    
    private void GetTotalAmountToPay()
    {
        totalAmountToPay = 0;

        OrderFormItem[] formFields = orderForm.GetComponentsInChildren<OrderFormItem>();
        OrderFormLockedItem[] lockedFormFields = orderForm.GetComponentsInChildren<OrderFormLockedItem>();

        foreach(OrderFormItem formField in formFields)
        {
            int qty = int.Parse(formField.quantity.text);
            if (qty > 0)
            {
                float price = InventoryController.Instance.GetItemWholesalePrice(formField.itemID);
                totalAmountToPay += price * qty;  
            }    
        }

        foreach(OrderFormLockedItem lockedFormField in lockedFormFields)
        {
            if (lockedFormField.unlockItem.isOn)
            {
                float price = InventoryController.Instance.GetItemUnlockPrice(lockedFormField.itemID);
                totalAmountToPay += price;
            }
        }
    }
    
}
