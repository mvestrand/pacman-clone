using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using mvlib;

public class PlayerSpawn : MonoBehaviour {


    [SerializeField]private MazeGrid grid;
    [SerializeField]private GameObject playerPrefab;
    [SerializeField]private float gridScale = 2f;

    [SerializeField] private GameEvent StageReset;
    [SerializeField] private GameObjectVariable LevelRoot;

    void OnEnable() {
        StageReset?.Register(OnStageReset);
    }

    void OnDisable() {
        StageReset?.Deregister(OnStageReset);
    }

    public void OnStageReset() {
        SpawnPlayer();
    }
    public void SpawnPlayer() {
        GameObject playerObj = Instantiate<GameObject>(playerPrefab, transform.position, Quaternion.identity, LevelRoot.Value.transform);
        Player player = playerObj.GetComponent<Player>();
        player.grid = grid;
    }

    void OnDrawGizmos() {
        if (grid != null)
            grid.SnapToGrid(gameObject, gridScale);
        Gizmos.matrix = Matrix4x4.identity;
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, 1);
    }
}
