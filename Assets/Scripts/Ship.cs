using System.Collections.Generic;
using UnityEngine;

public class Ship : MonoBehaviour
{
    public int id;
    public string shipName;
    public float maxHealth;
    public float currHealth;
    public float defense;
    public float strength;
    public float attackSpeed;

    public Color shipColor;

    public List<Tile> tiles = new List<Tile>();

    public void CreateShip(int id, string shipName, float maxHealth, float currHealth, float defense, float strength, float attackSpeed, Color shipColor, List<Tile> tiles)
    {
        this.id = id;
        this.shipName = shipName;
        this.maxHealth = maxHealth;
        this.currHealth = currHealth;
        this.defense = defense;
        this.strength = strength;
        this.attackSpeed = attackSpeed;
        this.shipColor = shipColor;
        this.tiles = tiles;

        foreach (Tile tile in tiles)
        {
            tile.hasShip = true;
            tile.assignedShip = this;
            tile.setShipColor(shipColor);
        }
    }


}
