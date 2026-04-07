using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using mvlib;

public class EnemySpawn : MonoBehaviour {


    [SerializeField] private MazeGrid grid;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private GameEvent StageEnter;
    [SerializeField] private GameEvent StageReset;
    [SerializeField] private GameEvent StageExit;
    [SerializeField] private float gridScale = 2f;
    [SerializeField] private GameObjectVariable LevelRoot;
    [SerializeField] private Vector2 WiggleOffset1;
    [SerializeField] private Vector2 WiggleOffset2;
    [SerializeField] private EnemyBase ParentBase;
    [SerializeField] private float DeadMoveSpeed = 10;
    [SerializeField] private float ReleaseMoveSpeed = 0.5f;
    public bool IsHoldingGhost;
    public bool IsHoldCell = false;
    public bool WaitingOnGhost = false;
    public Ghost Child;

    void OnEnable() {
        StageEnter.Register(OnStageEnter);
        StageReset.Register(OnStageReset);
        StageExit.Register(OnStageExit);
    }

    void OnDisable() {
        StageEnter.Deregister(OnStageEnter);
        StageReset.Deregister(OnStageReset);
        StageExit.Deregister(OnStageExit);
    }

    void OnStageEnter(){ SpawnEnemy(); }
    void OnStageReset() { SpawnEnemy(); }
    void OnStageExit() { Child = null; }

    public void SpawnEnemy() {
        WaitingOnGhost = false;
        Child = null;
        if (enemyPrefab == null)
            return;
        GameObject enemyObj = Instantiate<GameObject>(enemyPrefab, transform.position, Quaternion.identity, LevelRoot.Value.transform);
        Ghost ghost = enemyObj.GetComponent<Ghost>();
        ghost.grid = grid;
        ghost.RespawnPoint = this;
        Child = ghost;
        if (IsHoldCell) {
            OnGhostArrival();
        }
    }

    void OnDrawGizmos() {
        if (grid != null)
            grid.SnapToGrid(gameObject, gridScale);
        Gizmos.matrix = Matrix4x4.identity;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, 1);
    }

    private void OnReleaseGhost() {
        IsHoldingGhost = false;
        WaitingOnGhost = false;
        Child.ReleaseGhost();
    }

    private void OnGhostArrival() { 
        WaitingOnGhost = false;
        if (IsHoldCell) {
            IsHoldingGhost = true;
            Child.HoldGhost();
            Vector2 pos = grid.ConvertToLocal(transform.position);
            Child.Wiggle(WiggleOffset1 + pos, WiggleOffset2 + pos);
        }
        else
            OnReleaseGhost();
    }

    public Vector2 GetPosition() {
        return grid.ConvertToLocal(transform.position);
    }

    public void StartRespawn() {
        WaitingOnGhost = true;
        Child.MoveToTarget(grid.ConvertToLocal(transform.position), OnGhostArrival, DeadMoveSpeed);
    }

    public void ReleaseGhost(Vector2 target) {
        Debug.Assert(Child != null);
        WaitingOnGhost = true;
        IsHoldingGhost = false;
        Child.MoveToTarget(target, OnReleaseGhost, ReleaseMoveSpeed);
    }

}
