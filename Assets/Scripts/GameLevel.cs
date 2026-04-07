using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System;

using mvlib;

public class GameLevel : MonoBehaviour {

    [SerializeField]private MazeGrid _grid;
    public MazeGrid Grid { get{return _grid;}}
    [SerializeField]private PlayerSpawn playerStart;
    [SerializeField]private EnemySpawn enemyEntry;
    [SerializeField]private EnemySpawn holdEnemyA;
    [SerializeField]private EnemySpawn holdEnemyB;
    [SerializeField]private EnemySpawn holdEnemyC;
    [SerializeField]private GameObjectVariable LevelRoot;

    [SerializeField] private GameEvent LevelComplete;
    [SerializeField] private GameEvent LevelExit;
    [SerializeField] private GameEvent LevelEnter;


    void Awake() {
        LevelRoot.Value = null;
        //levelRoot = null;
    }

    public void InitLevel(int levelNumber) {
        Debug.Assert(LevelRoot.Value == null, "Attempted to initialize level twice");
        // Create level root as a child
        LevelRoot.Value = new GameObject("LevelInstance");
        LevelRoot.Value.transform.SetParent(this.transform);

        // Initialize level objects
        _grid.InitLevel(levelNumber, LevelRoot?.Value.transform);
        playerStart.SpawnPlayer();
        LevelEnter.Raise();
    }

    public void DestroyLevel() {
        if (LevelRoot.Value != null) {
            LevelExit.Raise();
            Destroy(LevelRoot.Value);
            LevelRoot.Value = null;
        }
    }
    
    public void CheckForLevelComplete() {
        foreach (Transform child in LevelRoot.Value.transform) {
            ICollectable collectable = child.GetComponent<ICollectable>();
            if (collectable != null && collectable.IsRequired())
                return;
        }
        // No remaining required collectables in the level
        LevelComplete?.Raise();
    }
}
