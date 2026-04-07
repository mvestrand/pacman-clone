using UnityEngine;
// using UnityEditor;

using System;


namespace mvlib {
[CreateAssetMenu(menuName="Scriptables/Event/Event", order = 1)]
public class GameEvent : ScriptableObject {
    private event Action e;

    public virtual void Raise() {
        e?.Invoke();
    }

    public void Register(Action listener) {
        e += listener;
    }

    public void Deregister(Action listener) {
        e -= listener;
    }
}

public class GameEvent<T> : GameEvent {
    private event Action<T> e_arg;

    // Field for raising event from editor
    [SerializeField] private T value;

    public override void Raise() {
        Raise(value);
    }

    public void Raise(T obj) {
        e_arg?.Invoke(obj);
        base.Raise();
    }

    public void Register(Action<T> listener) {
        e_arg += listener;
    }

    public void Deregister(Action<T> listener) {
        e_arg -= listener;
    }

}


// [CustomEditor(typeof(GameEvent),true)]
// public class GameEventEditor : Editor {

//     public override void OnInspectorGUI() {
//         DrawDefaultInspector();

//         GameEvent targetEvent = (GameEvent)target;

//         if (GUILayout.Button("Raise()")) {
//             targetEvent.Raise();
//         }
//     }
// }

// public class GameEventEditor<TEvent, T> : Editor where TEvent : GameEvent<T> {

//     public override void OnInspectorGUI() {
//         DrawDefaultInspector();

//         TEvent targetEvent = (TEvent)target;

//         if (GUILayout.Button("Raise(value)")) {
//             targetEvent.Raise(targetEvent.Value);
//         }
//     }
// }


}
