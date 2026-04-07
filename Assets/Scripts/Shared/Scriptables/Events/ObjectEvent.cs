using System;
using UnityEngine;

namespace mvlib {
    [Serializable][CreateAssetMenu(menuName ="Scriptables/Event/Object", order = 2)] 
    public class ObjectEvent : GameEvent<UnityEngine.Object> {}

}