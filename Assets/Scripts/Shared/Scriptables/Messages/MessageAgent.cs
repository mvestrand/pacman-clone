using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System;

[DisallowMultipleComponent]
public class MessageAgent : MonoBehaviour {
    private event Action<object> onReceive;

    public void RegisterListener(Action<object> listener) {
        onReceive += listener;
    }

    public void DeregisterListener(Action<object> listener) {
        onReceive -= listener;
    }

    public void Message(object message) {
        onReceive?.Invoke(message);
    }
}
