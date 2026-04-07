using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TextHandler : MonoBehaviour {

    private Text text;

    void Start() {
        text = GetComponent<Text>();
    }

    public void TestFunc(string s) {
        text.text = s;
    }

    public void TestIntFunc(int i) {
        text.text = i.ToString();
    }
}
