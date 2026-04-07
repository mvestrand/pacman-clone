using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using mvlib;

public class EnemyBase : MonoBehaviour {

    [SerializeField] private EnemySpawn holdExit;
    [SerializeField] private EnemySpawn[] enemySpawns;

    [SerializeField] private GameEvent StageReset;
    [SerializeField] private float ghostWaitTime = 1;
    [SerializeField] private BoolVariable Paused;


    private float waitRemaining;


    void OnEnable() {
        StageReset.Register(OnStageReset);
        waitRemaining = ghostWaitTime;
    }

    void OnDisable() {
        StageReset.Deregister(OnStageReset);
    }

    void OnStageReset() {
        waitRemaining = ghostWaitTime;        
    }

    bool IsHoldingGhost() {
        foreach (var spawn in enemySpawns) {
            if (spawn.IsHoldingGhost)
                return true;
        }
        return false;
    }

    void ReleaseNextGhost() {
        for (int i = 0; i < enemySpawns.Length; i++) {
            if (enemySpawns[i].IsHoldingGhost) {
                enemySpawns[i].ReleaseGhost(holdExit.GetPosition());
                return;
            }
        }
    }

    void Update() {
        if (Paused.Value)
            return;
        if (IsHoldingGhost()) {
            waitRemaining -= Time.deltaTime;
            if (waitRemaining <= 0) {
                waitRemaining = ghostWaitTime;
                ReleaseNextGhost();
            }
        }        
    }

}
