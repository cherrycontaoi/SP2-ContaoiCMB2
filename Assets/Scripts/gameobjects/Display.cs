using UnityEngine;

public class Display : MonoBehaviour
{
    public int stock;
    public int ID;
    private SpriteRenderer spriteRenderer;
    public GameObject itemPrefab;
    public DisplayType displayType;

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
}

public enum DisplayType
{
    Unlocked,
    Locked
}