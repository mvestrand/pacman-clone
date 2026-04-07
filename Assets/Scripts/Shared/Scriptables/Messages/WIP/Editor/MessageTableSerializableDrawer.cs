using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

using System;
using System.Reflection;
using System.Linq;

[CustomPropertyDrawer(typeof(MessageTableSerializable))]
public class MessageTableSerializableDrawer : PropertyDrawer {


        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            EditorGUI.BeginProperty(position, label, property);

//            this.

            EditorGUI.EndProperty();
        }

}
