
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Linq;

using UnityEngine;

using UnityEditor;

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;

public class StaticMessageTableDrawer<TTable, TTarget> : OdinValueDrawer<TTable>
    where TTable : FixedMessageTable<TTarget>
    where TTarget : IGameMessageCallbackReceiver {

    static private string[] methodNames;
    static private FixedMessageCallbackIdentifier[] identifiers;

    static StaticMessageTableDrawer() {
        // Get all static message callback methods
        MethodInfo[] methods = typeof(TTarget).GetMethods(BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
            .Where(x => x.GetCustomAttributes(typeof(FixedMessageCallbackAttribute), false).Length > 0)
            .ToArray();

        methodNames = new string[methods.Length];
        identifiers = new FixedMessageCallbackIdentifier[methods.Length];
        for (int i = 0; i < methods.Length; i++) {
            identifiers[i] = new FixedMessageCallbackIdentifier(methods[i]);
            methodNames[i] = identifiers[i].GetReadablePrototype();
        }
    }

    protected override void DrawPropertyLayout(GUIContent label) {
        bool dirty = false;

        var disabledCallbacksProp = this.Property.Children[0];
        var disabledCallbacks = ((FixedMessageCallbackIdentifier[])disabledCallbacksProp.ValueEntry.WeakSmartValue).ToList();

        SirenixEditorGUI.BeginBox();
        // Display list of methods tagged as static message callbacks
        for (int i = 0; i < methodNames.Length; i++) {
            bool isEnabled = !disabledCallbacks.Contains(identifiers[i]);
            bool wasEnabled = isEnabled;

            Rect rect = EditorGUILayout.GetControlRect();

            isEnabled = EditorGUI.ToggleLeft(rect, methodNames[i], isEnabled);

            // Update the disabled callbacks list if this changed status
            if (wasEnabled && !isEnabled) {
                disabledCallbacks.Add(identifiers[i]);
                dirty = true;
            }
            else if (!wasEnabled && isEnabled) {
                disabledCallbacks.Remove(identifiers[i]);
                dirty = true;
            }
        }
        SirenixEditorGUI.EndBox();

        if (dirty) {
            disabledCallbacksProp.ValueEntry.WeakSmartValue = disabledCallbacks.ToArray();
        }        
    }
        
    // // Functional in unity inspector only
    // protected override void DrawPropertyLayout(GUIContent label) {
    //     this.Property.State.Expanded = EditorGUILayout.Foldout(this.Property.State.Expanded, label, true);
        
    //     if (this.Property.State.Expanded) {
    //         bool dirty = false;

    //         var disabledCallbacksProp = this.Property.Children[0];
    //         var disabledCallbacks = ((FixedMessageCallbackIdentifier[])disabledCallbacksProp.ValueEntry.WeakSmartValue).ToList();

    //         // Display list of methods tagged as static message callbacks
    //         for (int i = 0; i < methodNames.Length; i++) {
    //             bool isEnabled = !disabledCallbacks.Contains(identifiers[i]);
    //             bool wasEnabled = isEnabled;

    //             isEnabled = EditorGUILayout.ToggleLeft(methodNames[i], isEnabled);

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

    //         if (dirty) {
    //             disabledCallbacksProp.ValueEntry.WeakSmartValue = disabledCallbacks.ToArray();
    //         }
    //     }
        
        
    // }

}

