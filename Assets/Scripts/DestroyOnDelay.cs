using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyOnDelay : MonoBehaviour {
    [SerializeField] private float delay = 1f;

    void Start() {
        Destroy(this.gameObject, delay);
    }
}
