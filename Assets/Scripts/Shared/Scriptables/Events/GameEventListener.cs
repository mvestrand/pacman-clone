using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


namespace mvlib {

public class GameEventListener : MonoBehaviour {

    public GameEvent Event;
    public UnityEvent Response;

    void OnEnable() {
        Event?.Register(OnRaise);
    }
    void OnDisable() {
        Event?.Deregister(OnRaise);
    }
    public void OnRaise() {
        Response.Invoke();
    }
}

}
