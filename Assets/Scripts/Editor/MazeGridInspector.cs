using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(MazeGrid))]
public class MazeGridEditor : Editor {
    MazeGrid grid;
    int selectedTileType = 0;
    string[] tileStrings = {"WALL", "OPEN", "PEL", "POW"};

    void OnEnable() {
        grid = (MazeGrid)target;
    }

    public override void OnInspectorGUI() {
        DrawDefaultInspector();
    }

    void OnSceneGUI() {





        Handles.BeginGUI();

        GUILayout.BeginVertical();

        GUILayout.BeginArea(new Rect(20, 20, 250, 500));

        selectedTileType = GUILayout.Toolbar(selectedTileType, tileStrings, GUILayout.MinHeight(50));


        GUILayout.EndArea();

        GUILayout.EndVertical();


        Handles.EndGUI();

        HandleMouseEvents();
    }

    void HandleMouseEvents() {
        Event e = Event.current;

        if (e.button == 0 && selectedTileType != -1) {
            int controlID = GUIUtility.GetControlID (FocusType.Passive);

            // Give up if we don't have hot control
            // if (GUIUtility.hotControl != 0 && GUIUtility.hotControl != controlID)
            //     return;
            switch (e.GetTypeForControl(controlID)) {
            case EventType.MouseUp:
                GUIUtility.hotControl = 0;
                e.Use();
                break;    
            case EventType.MouseDown:
            case EventType.MouseDrag:
                // if (controlID != GUIUtility.hotControl) // This shouldn't happen ????
                //     Debug.Log("ControlID "+controlID+" : hotControl "+GUIUtility.hotControl);
                GUIUtility.hotControl = controlID;

                // Project click onto the grid
                Ray worldRay = HandleUtility.GUIPointToWorldRay(e.mousePosition);
                Plane horizontalPlane = new Plane(Vector3.forward, Vector3.zero);
                float distance = 0;
                if (horizontalPlane.Raycast(worldRay, out distance)) {
                    
                    Vector3 worldPosition = worldRay.GetPoint(distance);
                    Vector2Int gridIndex = grid.GetGridIndex(worldPosition, false);
                    
                    if (grid.InBounds(gridIndex)) {                        
                        grid.SetTileType(gridIndex, (MazeGrid.MazeTile)selectedTileType);
                    }
                }
                e.Use();
                break;    
            }
        }
    }
}
