using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using mvlib;

public class LivesCounter : MonoBehaviour {

    [SerializeField] private GameObject[] livesSprites;
    
    [SerializeField] private IntVariable Lives;

    void Start() {
        OnLivesChange(Lives.Value);
    }

    void OnEnable() {
        Lives.Register(OnLivesChange);
    }

    void OnDisable() {
        Lives.Deregister(OnLivesChange);
    }


    void OnLivesChange(int lives) {
        for (int i = 0; i < livesSprites.Length; i++) {
            livesSprites[i].SetActive(i < lives);
        }
    }


}
