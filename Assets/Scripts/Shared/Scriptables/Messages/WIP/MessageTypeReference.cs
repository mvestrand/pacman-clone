using System;
using System.Linq;

using UnityEngine;
// using UnityEditor;

// using Sirenix.OdinInspector.Editor;
using Sirenix.Serialization;
using Sirenix.Utilities;

[Serializable]
public struct MessageTypeReference : ISerializationCallbackReceiver {
    public Type _messageType;
    public Type MessageType { get {return _messageType;}}

    [SerializeField] public GameMessageType _dynamicMessageType;
    public GameMessageType DynamicMessageType { get {return _dynamicMessageType;}}

    [SerializeField] public string _typename;

    [SerializeField] public bool _useDynamic;
    public bool UseDynamic { get {return _useDynamic;}}

    public void OnBeforeSerialize() {
        if (MessageType != null) {
            _typename = MessageType.AssemblyQualifiedName;
            _useDynamic = (_messageType == typeof(GameMessage));
        }
    }
    public void OnAfterDeserialize() {
        _messageType = (_typename != null ? System.Type.GetType(_typename) : null);
        _useDynamic = (_messageType == typeof(GameMessage));
    }

    public void SetType(Type staticMessageType) {
        this._messageType = staticMessageType;
        _useDynamic = (this._messageType == typeof(GameMessage));
    }

    public void SetType(Type staticMessageType, GameMessageType dynamicMessageType) {
        this._messageType = staticMessageType;
        _useDynamic = (this._messageType == typeof(GameMessage));
        if (_useDynamic)
            this._dynamicMessageType = dynamicMessageType;
    }

    public void Set(GameMessageType dynamicMessageType) {
        this._messageType = typeof(GameMessage);
        _useDynamic = true;
        this._dynamicMessageType = dynamicMessageType;
    }

    public void CopySerialized(MessageTypeReference other) {
        _dynamicMessageType = other._dynamicMessageType;
        _typename = other._typename;
        _useDynamic = other._useDynamic;
    }

}

// [CustomPropertyDrawer(typeof(MessageTypeReference))]
// public class MessageTypeReferenceDrawer : PropertyDrawer {
//     private static string[] options;
//     private static string[] optionsReadable;
//     private static Type[] optionTypes;

//     static MessageTypeReferenceDrawer() {
//         var validTypes = AppDomain.CurrentDomain.GetAssemblies().SelectMany(x => x.GetTypes())
//                 .Where(x => typeof(IGameMessage).IsAssignableFrom(x) && !x.IsInterface && !x.IsAbstract)
//                 .OrderBy(x => x.AssemblyQualifiedName);
//         var optionTypesList = validTypes.ToList();
//         optionTypesList.Insert(0, null);
//         optionTypes = optionTypesList.ToArray();
//         var optionsList = validTypes.Select(x => x.AssemblyQualifiedName).ToList();
//         optionsList.Insert(0, "null");
//         options = optionsList.ToArray();
//         var optionsReadableList = validTypes.Select(x => x.FullName).ToList();
//         optionsReadableList.Insert(0, "null");
//         optionsReadable = optionsReadableList.ToArray();
//     }

//     public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
//         EditorGUI.BeginProperty(position, label, property);
//         // Draw property label
//         position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);

//         var isScriptableRect = new Rect(position.x, position.y, position.height, position.height);
//         var valueRect = new Rect(position.x + position.height + 2, position.y, position.width - (position.height + 2), position.height);
    


//         var useScriptable = property.FindPropertyRelative("_useDynamic");
//         EditorGUI.PropertyField(isScriptableRect, useScriptable, GUIContent.none);

//         if (useScriptable.boolValue) {            
//             EditorGUI.PropertyField(valueRect, property.FindPropertyRelative("_dynamicMessageType"), GUIContent.none);
//         }
//         else {
//             var typenameField = property.FindPropertyRelative("_typename");

//             string typename = typenameField.stringValue;
//             int index = 0;
//             if (!typename.Equals("null")) {
//                 index = Array.BinarySearch(options, 1, options.Length-1, typename);
//             }
//             index = (index >= 0 ? index : 0);
//             index = EditorGUI.Popup(valueRect, index, optionsReadable);
//             typenameField.stringValue = options[index];
//         }
//         EditorGUI.EndProperty();
//     }

// }