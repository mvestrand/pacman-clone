using UnityEngine;
using UnityEditor;

using System;


namespace mvlib {
[CustomEditor(typeof(GameEvent),true)]
public class GameEventEditor : Editor {

    public override void OnInspectorGUI() {
        DrawDefaultInspector();

        GameEvent targetEvent = (GameEvent)target;

        if (GUILayout.Button("Raise()")) {
            targetEvent.Raise();
        }
    }
}
}