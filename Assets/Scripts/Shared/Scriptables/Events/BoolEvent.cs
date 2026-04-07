using System;
using UnityEngine;

namespace mvlib {
    [Serializable][CreateAssetMenu(menuName ="Scriptables/Event/Bool", order = 6)] 
    public class BoolEvent : GameEvent<bool> {}
}