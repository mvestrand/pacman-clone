using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class MazeGrid : MonoBehaviour {
    [SerializeField]private float pixelsPerUnit = 8f;

    [SerializeField]private int width = 28, height = 31;
    [SerializeField]private float tileRadius = 0.5f;

    [SerializeField]private GameObject pelletPrefab;
    [SerializeField]private GameObject powerPelletPrefab;


    private const float SMALL_FLOAT = 0.000001f;

    public int Width {get {return width;}}
    public int Height {get {return height;}}

    private int _totalPellets = 0;
    public int TotalPellets {get {return _totalPellets;}}

    [Serializable]
    public enum MazeTile {
        WALL = 0,
        OPEN = 1,
        PELLET_SPAWN = 2,
        POWER_PELLET_SPAWN = 3
    }

    [Flags][SerializeField]
    public enum Directions {
        None = 0,
        Up = 1,
        Right = 2,
        Down = 4,
        Left = 8
    }

    private static readonly Dictionary<MazeTile, Color> tileColors
        = new Dictionary<MazeTile, Color> {
            {MazeTile.WALL, Color.gray},
            {MazeTile.OPEN, Color.green},
            {MazeTile.PELLET_SPAWN, Color.yellow},
            {MazeTile.POWER_PELLET_SPAWN, Color.magenta},
        };

    [SerializeField]
    private MazeTile[] tiles;



    private static float MoveTowards(float current, float target, ref float delta) {
        // If already there or delta is too small
        if (Mathf.Abs(delta) <= 0 || current == target)
            return current;
        
        // Will we reach the target?
        if (Mathf.Abs(target-current) <= delta) {            
            delta = delta - Mathf.Abs(target-current);
            return target;
        } else {
            current = current + Mathf.Sign(target-current) * delta;
            delta = 0;
            return current;
        }
    }

    private static float MoveTowardsWrapped(float current, float target, ref float delta, float dir, float minVal, float maxVal) {
        if (current == target || Mathf.Abs(delta) == 0)
            return current;
        current = Mathf.Clamp(current, minVal, maxVal);
        target = Mathf.Repeat(target-minVal, maxVal - minVal) + minVal;

        if (dir > 0) {
            // Move right
            if (current < target) {
                // Move straight towards target
                return MoveTowards(current, target, ref delta);
            } else {
                // Wrap around towards target
                current = MoveTowards(current, maxVal, ref delta);
                if (current >= maxVal) {
                    //Debug.Log("current:"+current+" max:"+maxVal);
                    current = minVal;
                    current = MoveTowards(current, target, ref delta);
                }
                return current;
            }
        } else if (dir < 0) {
            // Move left
            if (current > target) {
                // Move straight towards target
                return MoveTowards(current, target, ref delta);
            } else {
                // Wrap around towards target
                current = MoveTowards(current, minVal, ref delta);
                if (current <= minVal) {
                    current = maxVal;
                    current = MoveTowards(current, target, ref delta);
                }
                return current;
            }
        }
        // Don't move when dir is zero
        return current;
    }

    public Vector2 MoveTowards(Vector2 current, Vector2 target, ref float delta) {
        if (current == target || delta <= 0)
            return current;
        
        current.x = MoveTowardsWrapped(current.x, target.x, ref delta, target.x-current.x, -tileRadius, width + tileRadius-1);
        current.y = MoveTowardsWrapped(current.y, target.y, ref delta, target.y-current.y, -tileRadius, height + tileRadius-1);
        return current;
    }

    public Vector2 MoveDirection(Vector2 current, Directions dir, ref float delta) {

        Vector2 target = current;
        switch (dir) {
        case Directions.Right:
            target.x = Mathf.Ceil(current.x);
            if (target.x == current.x)
                target.x = Mathf.Ceil(target.x + .5f);
            current.x = MoveTowardsWrapped(current.x, target.x, ref delta, 1, -tileRadius, width+tileRadius-1);
            break;
        case Directions.Left:
            target.x = Mathf.Floor(current.x);
            if (target.x == current.x)
                target.x = Mathf.Floor(target.x - .5f);
            current.x = MoveTowardsWrapped(current.x, target.x, ref delta, -1, -tileRadius, width+tileRadius-1);
            break;
        case Directions.Up:
            target.y = Mathf.Ceil(current.y);
            if (target.y == current.y)
                target.y = Mathf.Ceil(target.y + .5f);
            current.y = MoveTowardsWrapped(current.y, target.y, ref delta, 1, -tileRadius, height+tileRadius-1);
            break;
        case Directions.Down:
            target.y = Mathf.Floor(current.y);
            if (target.y == current.y)
                target.y = Mathf.Floor(target.y - .5f);
            current.y = MoveTowardsWrapped(current.y, target.y, ref delta, -1, -tileRadius, height+tileRadius-1);
            break;
        }
        return current;
    }

    private Vector2Int WrapCoords(Vector2 coords) {
        return new Vector2Int(Mathf.RoundToInt(Mathf.Repeat(coords.x, width-1)),
                              Mathf.RoundToInt(Mathf.Repeat(coords.y, height-1)));
    }

    public Directions GetValidDirections(Vector2 current) {
        //Debug.Log("current: "+current.x + "  "+Mathf.Floor(current.x));
        // Moving along horizontal
        if (Mathf.Abs(current.x - Mathf.Floor(current.x)) > SMALL_FLOAT) {
            return Directions.Right | Directions.Left;
        }
        // Moving along vertical
        if (Mathf.Abs(current.y - Mathf.Floor(current.y)) > SMALL_FLOAT)
            return Directions.Up | Directions.Down;
        
        // Check the tile in each direction
        Directions dirs = Directions.None;
        if (IsWalkableTileType(tiles[GetIndex(WrapCoords(current + Vector2.up))])) dirs |= Directions.Up;
        if (IsWalkableTileType(tiles[GetIndex(WrapCoords(current + Vector2.right))])) dirs |= Directions.Right;
        if (IsWalkableTileType(tiles[GetIndex(WrapCoords(current + Vector2.down))])) dirs |= Directions.Down;
        if (IsWalkableTileType(tiles[GetIndex(WrapCoords(current + Vector2.left))])) dirs |= Directions.Left;

        return dirs;
    }

    public static bool IsWalkableTileType(MazeTile tileType) {
        return tileType != MazeTile.WALL;
    }

    public static Vector2 DirectionsToVector(Directions direction) {
        switch (direction) {
        case Directions.Up:
            return Vector2.up;
        case Directions.Right:
            return Vector2.right;
        case Directions.Down:
            return Vector2.down;
        case Directions.Left:
            return Vector2.left;
        default:
            return Vector2.zero;
        }
    }

    public static Directions VectorToDirections(Vector2 vec) {
        Directions dirs = Directions.None;

        if (vec.x > SMALL_FLOAT)
            dirs |= Directions.Right;
        else if (vec.x < -SMALL_FLOAT)
            dirs |= Directions.Left;

        if (vec.y > SMALL_FLOAT)
            dirs |= Directions.Up;
        else if (vec.y < -SMALL_FLOAT)
            dirs |= Directions.Down;

        return dirs;
    }

    public Vector3 ConvertFromLocal(Vector2 local) {
        Vector3 localPosition = new Vector3(local.x, local.y, 0);
        local.x = Mathf.Round(local.x * pixelsPerUnit) / pixelsPerUnit;
        local.y = Mathf.Round(local.y * pixelsPerUnit) / pixelsPerUnit;
        return transform.TransformPoint(localPosition);
    }

    public Vector2 ConvertToLocal(Vector3 world) {
        Vector3 localPosition = transform.InverseTransformPoint(world);
        return new Vector2(localPosition.x, localPosition.y);
    }

    public Vector2 ConvertFromLocal2D(Vector2 local) {
        Vector3 localPosition = new Vector3(local.x, local.y, 0);
        local.x = Mathf.Round(local.x * pixelsPerUnit) / pixelsPerUnit;
        local.y = Mathf.Round(local.y * pixelsPerUnit) / pixelsPerUnit;
        var global = transform.TransformPoint(localPosition);
        return new Vector2(global.x, global.y);
    }


    public static Directions PickDirection(Directions dirs, int index=0) {
        if (dirs == Directions.None)
            return Directions.None;
        int i = 0;
        int dirInt = (int)dirs;
        while (dirInt > 0) {
            // Check if current bit is set
            if ((dirInt & 1) == 1) {
                if (index <= 0) {
                    dirInt = 1;
                    break; // Set to only this bit
                } else {
                    index--; // Skip this bit
                }
            }
            dirInt = dirInt >> 1;
            i++;
        }
        dirInt = dirInt << i;
        return (Directions)dirInt;
    }

    public static Directions GetOpposite(Directions dirs) {
        dirs = PickDirection(dirs);
        switch (dirs) {
        case Directions.Up:
            return Directions.Down;
        case Directions.Right:
            return Directions.Left;
        case Directions.Down:
            return Directions.Up;
        case Directions.Left:
            return Directions.Right;
        }
        return Directions.None;
    }

    public static int CountDirections(Directions directions) {
        int count = 0;
        if ((directions & Directions.Up) == Directions.Up)
            count++;
        if ((directions & Directions.Right) == Directions.Right)
            count++;
        if ((directions & Directions.Down) == Directions.Down)
            count++;
        if ((directions & Directions.Left) == Directions.Left)
            count++;
        return count;
    }

    public Vector2Int GetGridIndex(Vector3 currentPosition, bool repeat = true) {
        Vector3 localPosition = transform.InverseTransformPoint(currentPosition);
        Vector2Int index = new Vector2Int(Mathf.RoundToInt(localPosition.x), 
                                          Mathf.RoundToInt(localPosition.y));
        if (repeat) {
            index.x = (index.x % width + width) % width;
            index.y = (index.y % height + height) % height; 
        }
        return index;
    }

    public void SetTileType(Vector2Int index, MazeTile tileType) {
        tiles[GetIndex(index.x, index.y)] = tileType;
    }

    public void SnapToGrid(GameObject gameObject, float snapScale) {
        gameObject.transform.position = GetSnapPosition(gameObject.transform.position, snapScale);
    }

    public Vector3 GetSnapPosition(Vector3 currentPosition, float snapScale) {
        Vector3 newPosition = transform.InverseTransformPoint(currentPosition);
        newPosition = new Vector3(Mathf.Round(snapScale * Mathf.Clamp(newPosition.x, 0, width-1)) / snapScale, 
                                  Mathf.Round(snapScale * Mathf.Clamp(newPosition.y, 0, height-1)) / snapScale, 0);
        return transform.TransformPoint(newPosition);
    }

    // Convert 2D grid coordinate into an array index
    public int GetIndex(int x, int y) {
        return x * height + y;
    }
    public int GetIndex(in Vector2Int coord) {
        return coord.x * height + coord.y;
    }

    public bool InBounds(in Vector2Int coord) {
        return coord.x < width && coord.x >= 0 && coord.y < height && coord.y >= 0;
    }

    public MazeTile GetTileType(Vector2Int coord) {
        
        if (!InBounds(coord)) {
            return MazeTile.WALL;
        }
        return tiles[GetIndex(coord)];
    }


    // Handle changes in inspector
    void OnValidate() {
        // Ignore impossible grid sizes
        if (width*height <= 0)
            return;

        // Initialize grid if empty
        if (tiles == null) {
            tiles = new MazeTile[width*height];
        }
        // Resize grid if its size changed
        if (tiles.Length != width*height) {
            Array.Resize(ref tiles, width*height);
        }
    }

    void OnDrawGizmosSelected() {
        Gizmos.matrix = transform.localToWorldMatrix;
        for (int i = 0; i < width; i++) {
            for (int j = 0; j < height; j++) {
                MazeTile currentTile = tiles[GetIndex(i,j)];
                Vector3 localPosition = new Vector3(i, j, 0);                
                Gizmos.color = tileColors[currentTile];
                if (currentTile == MazeTile.WALL)
                    Gizmos.DrawWireCube(localPosition, Vector3.one);
                else
                    Gizmos.DrawCube(localPosition, Vector3.one);
            }
        }
    }

    void SpawnPellet(Vector2Int coord, Transform levelRoot) {
        Instantiate(pelletPrefab, transform.TransformPoint(new Vector3(coord.x, coord.y, 0)), transform.rotation, levelRoot);
    }

    void SpawnPowerPellet(Vector2Int coord, Transform levelRoot) {
        Instantiate(powerPelletPrefab, transform.TransformPoint(new Vector3(coord.x, coord.y, 0)), transform.rotation, levelRoot);
    }

    // Start is called before the first frame update
    void Start() {

    }

    public void InitLevel(int levelNumber, Transform levelRoot) {
        for (int i = 0; i < width; i++) {
            for (int j = 0; j < height; j++) {
                switch (tiles[GetIndex(i,j)]) {
                case MazeTile.PELLET_SPAWN:
                    SpawnPellet(new Vector2Int(i,j), levelRoot);
                    break;
                case MazeTile.POWER_PELLET_SPAWN:
                    SpawnPowerPellet(new Vector2Int(i,j), levelRoot);
                    break;
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
