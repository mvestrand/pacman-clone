using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PelletOuter : MonoBehaviour, ICollectable {

    bool Eaten = false;

    void OnTriggerEnter2D(Collider2D other) {
        if (other.CompareTag("player")) {
            Player player = other.GetComponent<Player>();
            player.BeginEating();

        }
    }

    void OnTriggerStay2D(Collider2D other) {
        if (other.CompareTag("player") && transform.childCount == 0 && !Eaten) {
            Player player = other.GetComponent<Player>();
            player.EndEating();
            Eaten = true;
            GameController.Instance.currentLevel.CheckForLevelComplete();
            Destroy(gameObject);
        }
    }

    void OnTriggerExit2D(Collider2D other) {
        if (other.CompareTag("player")) {
            Player player = other.GetComponent<Player>();
            if (!Eaten)
                player.EndEating();
        }
    }

    public void Collect() {}

    public bool IsRequired() { return !Eaten;}
}
