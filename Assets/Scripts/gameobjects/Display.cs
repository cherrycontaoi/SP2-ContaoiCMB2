using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Display : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public int stock;
    public int ID;
    private SpriteRenderer spriteRenderer;
    public GameObject itemPrefab;
    public DisplayType displayType;

    [SerializeField] GameObject infoPanel;
    [SerializeField] TMP_Text itemName;
    [SerializeField] TMP_Text itemPrice;
    [SerializeField] TMP_Text displayStock;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        itemPrefab = gameObject.GetComponent<DisplayDragHandler>().itemPrefab;
        ID = itemPrefab.GetComponent<Item>().itemID;
    }

    private void Update()
    {
        if (stock == 0 || displayType == DisplayType.Locked)
        {
            // Color newCol;
            // if(ColorUtility.TryParseHtmlString("#393939", out newCol)){
            //     spriteRenderer.color = newCol;
            // }

            Color color = spriteRenderer.color;
            color.a = 0f;
            spriteRenderer.color = color;
            
        }
        else
        {
            spriteRenderer.color = Color.white;
        }
    }

    public void DecreaseStock()
    {
        stock--;
    }

    public void IncreaseStock(int qty)
    {
        stock += qty;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // right click on the display to show info
        if (displayType == DisplayType.Locked || eventData.button == PointerEventData.InputButton.Left) return;
        
        if (eventData.position.x >= Screen.width * 0.7f)
        {
            infoPanel.transform.position = eventData.position + new Vector2(-150f, -50f);
        }
        else
        {
            infoPanel.transform.position = eventData.position + new Vector2(150f, -50f);
        }
        
        itemName.text = itemPrefab.GetComponent<Item>().displayName;
        itemPrice.text = itemPrefab.GetComponent<Item>().sellingPrice.ToString("F2");
        displayStock.text = stock.ToString();
        
        infoPanel.SetActive(true);   
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (displayType == DisplayType.Locked || eventData.button == PointerEventData.InputButton.Left) return;
        infoPanel.SetActive(false);
    }
}

public enum DisplayType
{
    Unlocked,
    Locked
}