using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;
    [SerializeField] private int width, height;
    [SerializeField] private float tileHeight, tileWidth;
    [SerializeField] private GameObject tilePrefab;
    public List<Tile> tilesClicked = new List<Tile>();
    public int maxShips;

    [System.NonSerialized]
    public Tile[,] gridTiles;

    public int ships = 0;
    public List<Tile> computerTiles = new List<Tile>();

    public int tries = 0;
    public int maxTries;
    private void Awake()
    {
        gridTiles = new Tile[width, height];
        
        if (Instance == null)
        {
            Instance = this;
        } else
        {
            Destroy(gameObject);
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                float xPos = x * tileWidth - (width * tileWidth / 2 - tileWidth / 2);
                float yPos = y * tileHeight - (height * tileHeight / 2 - tileHeight); 

                Vector3 spawnPos = new Vector3(xPos, yPos, 0);
                GameObject newTile = Instantiate(tilePrefab, spawnPos, Quaternion.identity, transform);

                newTile.name = $"Tile_{x}{y}";

                Tile tileClass = newTile.GetComponent<Tile>();
                if (tileClass != null)
                {
                    tileClass.setPos(new Vector2Int(x, y));
                    gridTiles[x, y] = tileClass;
                }
            }
        }
    }

    private void Start()
    {
        placeRandomShape();
    }

    private void placeRandomShape()
    {
        int[,] twoWide = new int[,] {
            {1, 1},
        };

        int[,] twoTall = new int[,] {
            {1},
            {1},
        };

        int[,] threeWide = new int[,] {
            {1, 1, 1},
        };

        int[,] threeTall = new int[,] {
            {1},
            {1},
            {1},
        };

        int[,] fourWide = new int[,] {
            {1, 1, 1, 1},
        };

        int[,] fourTall = new int[,] {
            {1},
            {1},
            {1},
            {1},
        };

        int[,] fiveWide = new int[,] {
            {1, 1, 1, 1, 1},
        };

        int[,] fiveTall = new int[,] {
            {1},
            {1},
            {1},
            {1},
            {1},
        };

        List<int[,]> shapeList = new List<int[,]>() 
        { twoWide, twoTall, threeWide, threeTall, 
        fourWide, fourTall, fiveWide, fiveTall };

        string[] shipNames = {"Assault", "Juggernaut", "Support", "Frontliner", "Skirmisher", "Recon", "Controller", "Parasitic", "Specialist"};
        Color[] shipColors = {Color.red, Color.magenta, Color.green, Color.yellow, Color.blue, Color.violet, Color.white, Color.purple, Color.black};
        float[] shipMaxHPs = {25f, 60f, 25f, 30f, 40f, 35f, 35f, 45f, 35f};
        float[] shipDefs = {6f, 18f, 8f, 12f, 7f, 6f, 4f, 5f, 6f};
        float[] shipStrs = {18f, 8f, 5f, 15f, 10f, 6f, 7f, 6f, 9f};
        float[] shipAttSpds = {1f, 0.8f, 1.2f, 1.4f, 2.0f, 2.5f, 1.1f, 3.0f, 1.2f};

        int specialistInt = Random.Range(0, 3);
        float[] specialistBoost = {15f, 4f, 6f, 0.8f};

        while (ships < maxShips && tries < maxTries)
        {
            tries++;

            int randomIndex = Random.Range(0, shapeList.Count);
            int[,] chosenShape = shapeList[randomIndex];

            int shapeRows = chosenShape.GetLength(0);
            int shapeCols = chosenShape.GetLength(1);

            int randSpawnX = Random.Range(0, width - shapeCols + 1);
            int randSpawnY = Random.Range(0, height - shapeRows + 1);

            bool validSpawn = true;
            List<Tile> tempTiles = new List<Tile>();

            for (int row = 0; row < shapeRows; row++)
            {
                for (int col = 0; col < shapeCols; col++)
                {
                    if (chosenShape[row, col] == 1)
                    {
                        int targetX = randSpawnX + col;
                        int targetY = randSpawnY + row;

                        if (targetX < width && targetY < height)
                        {
                            Tile tile = gridTiles[targetX, targetY];
                            if (tile == null || computerTiles.Contains(tile))
                            {
                                validSpawn = false;
                                break;
                            }
                            tempTiles.Add(tile);
                        } else
                        {
                            validSpawn = false;
                            break;
                        }
                    }
                }
                if (validSpawn == false) {
                    break;
                }
            }

            if (validSpawn == true)
            {
                
                int randInt = Random.Range(0, shipNames.Length);

                string shipName = shipNames[randInt];
                Color shipColor = shipColors[randInt];
                float shipMaxHP = shipMaxHPs[randInt];
                float shipDef = shipDefs[randInt];
                float shipStr = shipStrs[randInt];
                float shipAttSpd = shipAttSpds[randInt];

                GameObject shipGO = new GameObject($"Ship_{ships}");
                Ship ship = shipGO.AddComponent<Ship>();

                if (randInt == 8)
                {
                    if (specialistInt == 0)
                    {
                        shipMaxHP = shipMaxHP + specialistBoost[0];
                    } 
                    else if (specialistInt == 1)
                    {
                        shipDef = shipDef + specialistBoost[1];
                    }
                    else if (specialistInt == 2)
                    {
                        shipStr = shipStr + specialistBoost[2];
                    }
                    else if (specialistInt == 3)
                    {
                        shipAttSpd = shipAttSpd + specialistBoost[3];
                    }
                }

                ship.CreateShip(ships, shipName, shipMaxHP, shipMaxHP, shipDef, shipStr, shipAttSpd, shipColor, tempTiles);
                
                foreach (Tile tile in tempTiles)
                {
                    tile.highlightTile();
                    computerTiles.Add(tile);
                }
                ships++;
            }
        }
    }
}
