using System;
using UnityEngine;

namespace mvlib {
    [Serializable][CreateAssetMenu(menuName ="Scriptables/Event/Int", order = 3)] 
    public class IntEvent : GameEvent<int> {}
}
