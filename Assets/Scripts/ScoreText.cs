using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

using mvlib;


public class ScoreText : MonoBehaviour {

    [SerializeField] private IntVariable Score;

    private Text text;

    void Awake() {
        text = GetComponent<Text>();
    }

    void OnEnable() {
        Score.Register(UpdateScoreText);
    }

    void OnDisable() {
        Score.Deregister(UpdateScoreText);
    }

    void UpdateScoreText(int score) {
        text.text = score.ToString();
    }

}
