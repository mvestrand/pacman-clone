using System;
using System.Reflection;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// using UnityEditor;

using System.Linq;
using System.Linq.Expressions;
using UnityEngine.UIElements;

// using Sirenix.OdinInspector.Editor;
// using Sirenix.Utilities.Editor;

public interface IGameMessageCallbackReceiver {}

[Serializable]
public class MessageCallback<T> : ISerializationCallbackReceiver where T : IGameMessageCallbackReceiver {

    private Action<T,object> _callback;
    public Action<T,object> Callback { get{return _callback;}}
    [SerializeField] internal string name;
    [SerializeField] internal string typename;

    // [SerializeField] private bool _hasError;
    //public bool HasError { get {return _hasError;}}

    public MessageCallback() {
        name = "";
        typename = "";
        _callback = null;
    }

    public MessageCallback(MethodInfo method) {
        Initialize(method);
    }

    public void OnBeforeSerialize() {
        //Debug.Log("Serialize");
    }
    public void OnAfterDeserialize() {
        //_hasError = false;
        Type paramType;
        MethodInfo method;
        if (typename.Length == 0) {
            if (name.Length == 0) {
                Debug.LogWarning("Deserialize: Null Function");
                _callback = null;
                return;
            }
            method = typeof(T).GetMethod(name, new Type[]{});
        } else {
            paramType = System.Type.GetType(typename);
            if (paramType == null) {
                _callback = null;
                // _hasError = true;
                Debug.LogWarning("Deserialize: Invalid Param Type");
                return;
            }
            method = typeof(T).GetMethod(name, new Type[]{paramType});
        }
        if (method == null) {
            _callback = null;
            // _hasError = true;
            Debug.LogWarning("Deserialize: Method Not Found");
            return;
        }
        Initialize(method);
    }

    private void Initialize(MethodInfo method) {
        // Empty message callback
        if (method == null) {
            _callback = null;
            name = "";
            typename = "";
            return;
        }
        name = method.Name;
        var parameters = method.GetParameters();
        if (parameters.Length == 0) {
            // Create wrapper for functions with no arguments
            typename = "";
            _callback = CreateWrapperDelegate(method);
        } else if (parameters.Length == 1) {
            // Create wrapper for functions with one argument
            typename = parameters[0].ParameterType.AssemblyQualifiedName;
            _callback = CreateWeakDelegate(method);
        } else {
            throw new NotImplementedException("MessageCallback with too many arguments");
        }
    }



    static Action<T, object> CreateWrapperDelegate(MethodInfo method) {
        // Create method delegate and wrap with dummy parameter
        Action<T> action = (Action<T>)Delegate.CreateDelegate(typeof(Action<T>), method);
        return (T target, object dummy) => action(target);
    }

    static Action<T, object> CreateWeakDelegate(MethodInfo method) {
        // Get generic helper method
        MethodInfo genericHelper = typeof(MessageCallback<T>).GetMethod(
            "CreateWeakDelegateHelper", BindingFlags.Static | BindingFlags.NonPublic);
        // Supply param type argument to construct helper
        MethodInfo constructedHelper = genericHelper.MakeGenericMethod(
            typeof(T), method.GetParameters()[0].ParameterType);
                
        return (Action<T, object>)constructedHelper.Invoke(null, new object[]{method});
    }

    static Action<TTarget, object> CreateWeakDelegateHelper<TTarget, TParam> (MethodInfo method) where TTarget : class {
        // Create strongly typed delegate from MethodInfo
        Action<TTarget, TParam> action = (Action<TTarget,TParam>)Delegate.CreateDelegate(typeof(Action<TTarget,TParam>), method);

        // Wrap the delegate in a weakly typed lambda function
        return (TTarget target, object param) => action(target, (TParam)param);
    }

}




// public class MessageCallbackDrawer<TCallback, TTarget> : OdinValueDrawer<TCallback>
//     where TCallback : MessageCallback<TTarget>
//     where TTarget : IGameMessageCallbackReceiver {

//     private static string[] methodsReadable;
//     private static string[] methodNames;
//     private static string[] typeNames;
//     private static string[] typeNamesReadable;
    

//     protected override void DrawPropertyLayout(GUIContent label) {
//         Rect rect = EditorGUILayout.GetControlRect();

//         // Draw label if given
//         if (label != null) 
//             rect = EditorGUI.PrefixLabel(rect, label);
        
        
//     }
        

// }









// [CustomPropertyDrawer(typeof(MessageCallback<>))]
// public class MessageCallbackDrawer : PropertyDrawer {

//     //static Dictionary<Type, object>  

//     static MessageCallbackDrawer() {
//     }

//     public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
//         //property.typ
//         EditorGUI.BeginProperty(position, label, property);
//         // Draw property label
//         //position = EditorGUI.PrefixLabel(position, GUIUtility.GetControlID(FocusType.Passive), label);
//         var childProperties = property.GetChildren().ToArray();
//         string childPropertiesString = String.Join("\n    ", childProperties.Select(x => x.name).ToArray());
//         EditorGUILayout.HelpBox(Enum.GetName(property.propertyType.GetType(), property.propertyType) + ":\n    " + childPropertiesString, MessageType.Info);
//         // var isScriptableRect = new Rect(position.x, position.y, position.height, position.height);
//         // var valueRect = new Rect(position.x + position.height + 2, position.y, position.width - (position.height + 2), position.height);
    


//         // var useScriptable = property.FindPropertyRelative("useDynamic");
//         // EditorGUI.PropertyField(isScriptableRect, useScriptable, GUIContent.none);

//         // if (useScriptable.boolValue) {            
//         //     EditorGUI.PropertyField(valueRect, property.FindPropertyRelative("dynamicMessageType"), GUIContent.none);
//         // }
//         // else {
//         //     var typenameField = property.FindPropertyRelative("typename");

//         //     string typename = typenameField.stringValue;
//         //     int index = 0;
//         //     if (!typename.Equals("null")) {
//         //         index = Array.BinarySearch(options, 1, options.Length-1, typename);
//         //     }
//         //     index = (index >= 0 ? index : 0);
//         //     index = EditorGUI.Popup(valueRect, index, optionsReadable);
//         //     typenameField.stringValue = options[index];
//         // }
//         EditorGUI.EndProperty();
//     }

// }