using UnityEngine;
using UnityEngine.EventSystems;

public class MoneyDragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public GameObject counterAreaPanel;
    private Transform originalParent;
    private Vector3 originalPosition;
    private RectTransform counterArea;
    private RectTransform moneyDisplayArea;
    private CanvasGroup canvasGroup;
    private Money moneyComponent;
    public bool freshMoney;

    void Start()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        moneyComponent = GetComponent<Money>();
        
        counterArea = GameObject.FindGameObjectWithTag("Counter Area").GetComponent<RectTransform>();
        moneyDisplayArea = moneyComponent.moneyDisplay.GetComponent<RectTransform>();
    }

    // to add: player can't drag if dialogue is active
    // player can drag anytime except when dialogue is active, 
    // if player is not giving change, money won't stay on the counter
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;

        originalParent = transform.parent;  // save original parent 
        originalPosition = GetComponent<RectTransform>().anchoredPosition;   
        
        freshMoney = false;       

        GetComponent<RectTransform>().localScale = new Vector3(0.5f, 0.5f, 1f);
        transform.SetParent(transform.root);

        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (PauseController.IsGamePaused) return;

        
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1f;

        bool droppedInCounterArea = RectTransformUtility.RectangleContainsScreenPoint(
            counterArea, eventData.position, null
        );

        bool droppedInMoneyDisplay = RectTransformUtility.RectangleContainsScreenPoint(
            moneyDisplayArea, eventData.position, GetComponentInParent<Canvas>().worldCamera
        );

        if (freshMoney)
        {
            if (droppedInCounterArea)
            {
                transform.SetParent(counterArea);
                GetComponent<RectTransform>().localScale = new Vector3(0.2f, 0.2f, 1.0f);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        else
        {
            if (droppedInCounterArea)
            {
                transform.SetParent(counterArea);
                GetComponent<RectTransform>().localScale = new Vector3(0.2f, 0.2f, 1.0f);
            }
            else if (droppedInMoneyDisplay) // dropped back into the money display tray
            {
                Destroy(gameObject);
            }
            else
            {
                transform.SetParent(originalParent); // snap back to original parent
                GetComponent<RectTransform>().anchoredPosition = originalPosition;
                GetComponent<RectTransform>().localScale = new Vector3(0.2f, 0.2f, 1.0f);
            }
        }
    }
}
