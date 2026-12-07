using UnityEngine;

public class Tile : MonoBehaviour
{
    
    [SerializeField] private Color color;

    [SerializeField] private Color color2;

    [SerializeField] private Color color3;

    [SerializeField] private SpriteRenderer spriteRenderer;

    public Vector2Int gridPosition;
    public bool hasShip = false;

    public Ship assignedShip;

    public void setPos(Vector2Int pos) 
    {
        gridPosition = pos;
    }
    private void Awake()
{
    spriteRenderer = GetComponent<SpriteRenderer>();
    spriteRenderer.color = color;
}
    public void highlightTile()
    {
        spriteRenderer.color = color3;
    }

    public void setShipColor(Color color)
    {
        color3 = color;
        spriteRenderer.color = color3;
    }
    
    private void OnMouseEnter()
    {
        spriteRenderer.color = color2;
    }

    private void OnMouseExit()
    {
        if (!GridManager.Instance.computerTiles.Contains(this))
        {
            spriteRenderer.color = color;
        } else {
        spriteRenderer.color = color3;
        }
    }

    private void OnMouseDown()
    {
        if (hasShip && assignedShip != null)
        {
            Debug.Log($"Ship {assignedShip.id + 1}: {assignedShip.shipName} | HP: {assignedShip.currHealth}/{assignedShip.maxHealth} | Defense: {assignedShip.defense} | Strength: {assignedShip.strength} | Attack Speed: {assignedShip.attackSpeed} |");
        } else
        {
            Debug.Log("No Ship Found");
        }
    }
}
