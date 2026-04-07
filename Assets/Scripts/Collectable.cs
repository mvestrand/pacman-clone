using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System;

using mvlib;

public interface ICollectable {

    void Collect();
    bool IsRequired();
}

public class Collectable : MonoBehaviour, ICollectable {

    [SerializeField] int pointValue = 0;
    [SerializeField] bool required = false;
    [SerializeField] bool activatesPower = false;
    [SerializeField] float powerTime = 0f;
    [SerializeField] bool spawnScoreText = false;
    [SerializeField] private FloatEvent powerUpEvent;
    [SerializeField] private IntEvent scoreEvent;
    [SerializeField] private DynamicGameEvent scoreWithText;
    [SerializeField] private GameEvent ItemCollected;


    public void Collect() {
        Vector2 pos = new Vector2(transform.position.x, transform.position.y);
        // GameController.Instance.ScorePoints(pointValue, pos, spawnScoreText);
        if (spawnScoreText) {
            scoreWithText?.Raise<int, Vector2>(pointValue, pos);
        } else {
            scoreEvent?.Raise(pointValue);
        }
        if (activatesPower) {
            powerUpEvent?.Raise(powerTime);
        }
        required = false; // This item is no longer required
        ItemCollected?.Raise();
        Destroy(this.gameObject);
    }

    public bool IsRequired() {
        return required;
    }
}
