using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// using UnityEditor;

using System;
using System.Reflection;
using System.Linq;

[Serializable]
public class MessageTableSerializable {
    [SerializeField] private string targetTypeStr;
    [SerializeField] private string[] messageTypenames;
    [SerializeField] private string[] messageConverters;
    [SerializeField] private string[] messageHandlers;

    private Type targetType;
    private Dictionary<string, string[]> handlerPrototypes;

    public MessageTableSerializable(Type targetType) {
        this.targetType = targetType;
        targetTypeStr = targetType.AssemblyQualifiedName;
        MethodInfo[] methods = targetType.GetMethods()
            .Where(x => x.GetCustomAttributes(typeof(FixedMessageCallbackAttribute), false).Length > 0)
            .ToArray();
        
    }

}

// [CustomPropertyDrawer(typeof(MessageTableSerializable))]
// public class MessageTableSerializableDrawer : PropertyDrawer {


//         public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
//             EditorGUI.BeginProperty(position, label, property);

// //            this.

//             EditorGUI.EndProperty();
//         }

// }
