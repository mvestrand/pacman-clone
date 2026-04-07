using System;
using System.Linq;

using UnityEngine;
using UnityEditor;

using Sirenix.OdinInspector.Editor;
using Sirenix.Serialization;
using Sirenix.Utilities;

public class MessageTypeReferenceDrawer : OdinValueDrawer<MessageTypeReference>  {

    private static string[] options;
    private static string[] optionsReadable;
    private static string[] invalidOptionsReadable;

    private static Type[] optionTypes;
    private static string gameMessageTypename;

    static MessageTypeReferenceDrawer() {
        // Populate the known types array
        var validTypes = AppDomain.CurrentDomain.GetAssemblies().SelectMany(x => x.GetTypes())
                .Where(x => typeof(IGameMessage).IsAssignableFrom(x) && !x.IsInterface && !x.IsAbstract)
                .Select(x => new Tuple<string,string,Type>(x.AssemblyQualifiedName, x.FullName, x))
                .OrderBy(x => x.Item2)
                .ToList();
        gameMessageTypename = typeof(GameMessage).AssemblyQualifiedName;
        validTypes = new Tuple<string,string,Type>[]{
            new Tuple<string,string,Type>(gameMessageTypename, typeof(GameMessage).FullName, typeof(GameMessage))}
            .Concat(validTypes).ToList();
        options = validTypes.Select(x => x.Item1).ToArray();
        optionsReadable = validTypes.Select(x => x.Item2).ToArray();
        optionTypes = validTypes.Select(x => x.Item3).ToArray();

        // Create a separate array to deal with typename errors
        var optionsList = optionsReadable.ToList();
        optionsList.Insert(0, "Invalid");
        invalidOptionsReadable = optionsList.ToArray();
    }

    protected override void DrawPropertyLayout(GUIContent label) {
        Rect rect = EditorGUILayout.GetControlRect();
        // Draw label if provided
        if (label != null)
            rect = EditorGUI.PrefixLabel(rect, label);

        bool dirty = false;
        MessageTypeReference value = this.ValueEntry.SmartValue;

        if (!value.UseDynamic) {
            // Find type index in options array
            int index = Array.BinarySearch(options, 1, options.Length-1, value._typename);

            // Unrecognized typename
            if (index < 0) {
                invalidOptionsReadable[0] = "Invalid: " + value._typename;
                index = 0;
                index = EditorGUI.Popup(rect, index, invalidOptionsReadable);
                if (index != 0) {
                    dirty = true;
                    value._typename = options[index - 1];
                    // Use dynamic message if type set to GameMessage
                    value._useDynamic = (index == 1);
                    value._messageType = optionTypes[index - 1];
                }
            } // Recognized typename 
            else {
                int oldIndex = index;
                index = EditorGUI.Popup(rect, index, optionsReadable);
                if (index != oldIndex) {
                    dirty = true;
                    value._typename = options[index];
                    // Use dynamic message if type set to GameMessage
                    value._useDynamic = (index == 0);
                    value._messageType = optionTypes[index];
                }
            }
        }
        else {
            // Use dynamic game message type
            int index = 0;
            index = EditorGUI.Popup(rect.AlignLeft(20), index, optionsReadable);
            
            // If index changed then switch to static message type
            if (index != 0) {
                dirty = true;
                value._typename = options[index];
                value._messageType = optionTypes[index];
                value._useDynamic = false;
            }

            GameMessageType oldType = value._dynamicMessageType;
            value._dynamicMessageType = (GameMessageType)EditorGUI.ObjectField(rect.AlignRight(rect.width-20), oldType, typeof(GameMessageType), false);
            if (oldType != value._dynamicMessageType) {
                dirty = true;
            }
        }

        if (dirty) {
            this.ValueEntry.SmartValue = value;
        }
    }
}

