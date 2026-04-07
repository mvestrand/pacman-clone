using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;

using UnityEngine;
// using UnityEditor;


using Sirenix.OdinInspector;
using Sirenix.Serialization;
// using Sirenix.OdinInspector.Editor;
// using Sirenix.Utilities.Editor;


[AttributeUsage(AttributeTargets.Method, Inherited = false)]
public class FixedMessageCallbackAttribute : Attribute {}



[Serializable]
public class FixedMessageTable<T> : ISerializationCallbackReceiver where T : IGameMessageCallbackReceiver {

    [NonSerialized, HideInInspector] private Dictionary<Type, FixedMessageCallback<T>[]> callbackTable;
    [OdinSerialize, ShowInInspector] private FixedMessageCallbackIdentifier[] disabledCallbacks;
    [OdinSerialize, ShowInInspector] private int test;
    [OdinSerialize, ShowInInspector] private string[] testList;

    private bool dirty;
    


    public FixedMessageTable() {
        callbackTable = new Dictionary<Type, FixedMessageCallback<T>[]>();
        disabledCallbacks = new FixedMessageCallbackIdentifier[0];

        // Retrieve all methods of T that are tagged with the static message callback attribute
        MethodInfo[] methods = typeof(T).GetMethods(BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(x => x.GetCustomAttributes(typeof(FixedMessageCallbackAttribute), false).Length > 0)
            .ToArray();
        
        // Add each method as a callback for its received message type
        foreach (var method in methods) {
            Type messageType = method.GetParameters()[0].ParameterType;
            FixedMessageCallback<T>[] callbacks;
            if (this.callbackTable.TryGetValue(messageType, out callbacks)) {

                // Append the callback to the existing callbacks array for message type
                List<FixedMessageCallback<T>> callbackList = callbacks.ToList();
                callbackList.Add(new FixedMessageCallback<T>(method));
                this.callbackTable[messageType] = callbackList.ToArray();
            } else {
                // Add the callback to a new callback array for message type
                this.callbackTable[messageType] = new FixedMessageCallback<T>[]{new FixedMessageCallback<T>(method) };
            }
        }
    }

    public void SendMessage(T target, object message) {
        FixedMessageCallback<T>[] callbacks;
        if (callbackTable.TryGetValue(message.GetType(), out callbacks)) {
            for(int i = 0; i < callbacks.Length; i++) {
                callbacks[i].SendMessage(target, message);
            }
        }
    }

    public IReadOnlyCollection<FixedMessageCallback<T>> GetCallbacks(Type messageType) {
        FixedMessageCallback<T>[] callbacks;
        return (callbackTable.TryGetValue(messageType, out callbacks) ? callbacks : null);
    }

    public void SetEnabled(Type messageType, string methodName, bool enabled) {
        FixedMessageCallback<T>[] callbacks;
        callbackTable.TryGetValue(messageType, out callbacks);
        if (callbacks != null) {
            for (int i = 0; i < callbacks.Length; i++) {
                if (callbacks[i].Name.Equals(methodName) && callbacks[i].enabled != enabled) {
                    callbacks[i].enabled = enabled;
                    dirty = true;
                }
            }
        }
    }

    public void OnAfterDeserialize() {
        // Reset all callbacks to be enabled
        foreach (var callbackArray in callbackTable.Values) {
            for (int i = 0; i < callbackArray.Length; i++) {
                callbackArray[i].enabled = true;
            }
        }
        // Disable the specified callbacks
        foreach (var callbackIdentifier in disabledCallbacks) {
            Type messageType = Type.GetType(callbackIdentifier.messageTypeName);
            if (messageType == null) {
                Debug.LogError("Invalid message type: " + callbackIdentifier.messageTypeName);
                continue;
            }
            FixedMessageCallback<T>[] callbacks;
            if (!callbackTable.TryGetValue(messageType, out callbacks)) {
                Debug.LogError(typeof(T).FullName + " has no message callbacks for type: " + messageType.FullName);
                continue;
            }
            bool methodFound = false;
            // Search callbacks array for first matching method name
            for (int i = 0; i < callbacks.Length; i++) {
                if (callbacks[i].Name.Equals(callbackIdentifier.methodName)) {
                   callbacks[i].enabled = false;
                   methodFound = true;
                   break;
                }
            }
            if (!methodFound)
                Debug.LogError("Message callback " + typeof(T).FullName + "." + callbackIdentifier.methodName + "(" + messageType.FullName + ") was not found");
        }

    }

    public void OnBeforeSerialize() {
        if (dirty) {

            // Count how many callbacks are disabled
            int disabledCount = 0;
            foreach (var item in callbackTable) {
                for(int i = 0; i < item.Value.Length; i++) {
                    if (!item.Value[i].enabled) {
                        disabledCount++;
                    }
                }
            }

            // Resize the array if necessary
            if (disabledCallbacks.Length != disabledCount)
                disabledCallbacks = new FixedMessageCallbackIdentifier[disabledCount];

            // Add each disabled callback to the serialized array
            int currCallbackIndex = 0;
            foreach (var item in callbackTable) {
                for(int i = 0; i < item.Value.Length; i++) {
                    if (!item.Value[i].enabled) {
                        disabledCallbacks[currCallbackIndex] = new FixedMessageCallbackIdentifier(item.Value[i].Name, item.Key);
                        currCallbackIndex++;
                    }
                }
            }
        }
    }
}


[Serializable]
public struct FixedMessageCallbackIdentifier : IEquatable<FixedMessageCallbackIdentifier> {
    public string methodName;
    public string messageTypeName;
    public string messageTypeNameReadable;

    public FixedMessageCallbackIdentifier(string method, Type messageType) {
        methodName = method;
        messageTypeName = messageType.AssemblyQualifiedName;
        messageTypeNameReadable = messageType.Name;
    }

    public FixedMessageCallbackIdentifier(MethodInfo method) {
        methodName = method.Name;
        Type messageType = method.GetParameters()[0].GetType();
        messageTypeName = messageType.AssemblyQualifiedName;
        messageTypeNameReadable = messageType.Name;
    }

    public bool Equals(FixedMessageCallbackIdentifier other) {
        return (methodName.Equals(other.methodName)
                && messageTypeName.Equals(other.messageTypeName));
    }

    public string GetReadablePrototype() {
        return methodName + "(" + messageTypeNameReadable + ")";
    }
}


public struct FixedMessageCallback<T> {
    public Action<T, object> callback { get;}
    public bool enabled;
    public string Name {get;}

    public FixedMessageCallback(MethodInfo method) {
        enabled = true;
        Name = method.Name;
        callback = CreateWeakDelegate(method);
    }

    public void SendMessage(T target, object message) {
        if (enabled)
            callback?.Invoke(target, message);
    }

    static Action<T, object> CreateWeakDelegate(MethodInfo method) {
        // Get generic helper method
        MethodInfo genericHelper = typeof(FixedMessageCallback<T>).GetMethod(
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






// public class StaticMessageTableDrawer<TTable, TTarget> : OdinValueDrawer<TTable>
//     where TTable : FixedMessageTable<TTarget>
//     where TTarget : IGameMessageCallbackReceiver {

//     static private string[] methodNames;
//     static private FixedMessageCallbackIdentifier[] identifiers;

//     static StaticMessageTableDrawer() {
//         // Get all static message callback methods
//         MethodInfo[] methods = typeof(TTarget).GetMethods(BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
//             .Where(x => x.GetCustomAttributes(typeof(FixedMessageCallbackAttribute), false).Length > 0)
//             .ToArray();

//         methodNames = new string[methods.Length];
//         identifiers = new FixedMessageCallbackIdentifier[methods.Length];
//         for (int i = 0; i < methods.Length; i++) {
//             identifiers[i] = new FixedMessageCallbackIdentifier(methods[i]);
//             methodNames[i] = identifiers[i].GetReadablePrototype();
//         }
//     }

//     protected override void DrawPropertyLayout(GUIContent label) {
//         bool dirty = false;

//         var disabledCallbacksProp = this.Property.Children[0];
//         var disabledCallbacks = ((FixedMessageCallbackIdentifier[])disabledCallbacksProp.ValueEntry.WeakSmartValue).ToList();

//         SirenixEditorGUI.BeginBox();
//         // Display list of methods tagged as static message callbacks
//         for (int i = 0; i < methodNames.Length; i++) {
//             bool isEnabled = !disabledCallbacks.Contains(identifiers[i]);
//             bool wasEnabled = isEnabled;

//             Rect rect = EditorGUILayout.GetControlRect();

//             isEnabled = EditorGUI.ToggleLeft(rect, methodNames[i], isEnabled);

//             // Update the disabled callbacks list if this changed status
//             if (wasEnabled && !isEnabled) {
//                 disabledCallbacks.Add(identifiers[i]);
//                 dirty = true;
//             }
//             else if (!wasEnabled && isEnabled) {
//                 disabledCallbacks.Remove(identifiers[i]);
//                 dirty = true;
//             }
//         }
//         SirenixEditorGUI.EndBox();

//         if (dirty) {
//             disabledCallbacksProp.ValueEntry.WeakSmartValue = disabledCallbacks.ToArray();
//         }        
//     }
        
//     // // Functional in unity inspector only
//     // protected override void DrawPropertyLayout(GUIContent label) {
//     //     this.Property.State.Expanded = EditorGUILayout.Foldout(this.Property.State.Expanded, label, true);
        
//     //     if (this.Property.State.Expanded) {
//     //         bool dirty = false;

//     //         var disabledCallbacksProp = this.Property.Children[0];
//     //         var disabledCallbacks = ((FixedMessageCallbackIdentifier[])disabledCallbacksProp.ValueEntry.WeakSmartValue).ToList();

//     //         // Display list of methods tagged as static message callbacks
//     //         for (int i = 0; i < methodNames.Length; i++) {
//     //             bool isEnabled = !disabledCallbacks.Contains(identifiers[i]);
//     //             bool wasEnabled = isEnabled;

//     //             isEnabled = EditorGUILayout.ToggleLeft(methodNames[i], isEnabled);

//     //             // Update the disabled callbacks list if this changed status
//     //             if (wasEnabled && !isEnabled) {
//     //                 disabledCallbacks.Add(identifiers[i]);
//     //                 dirty = true;
//     //             }
//     //             else if (!wasEnabled && isEnabled) {
//     //                 disabledCallbacks.Remove(identifiers[i]);
//     //                 dirty = true;
//     //             }
//     //         }

//     //         if (dirty) {
//     //             disabledCallbacksProp.ValueEntry.WeakSmartValue = disabledCallbacks.ToArray();
//     //         }
//     //     }
        
        
//     // }

// }

