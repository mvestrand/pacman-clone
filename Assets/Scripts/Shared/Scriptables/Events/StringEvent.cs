using System;
using UnityEngine;

namespace mvlib {
    [Serializable][CreateAssetMenu(menuName ="Scriptables/Event/String", order = 5)] 
    public class StringEvent : GameEvent<string> {}

}