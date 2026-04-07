using System;
using UnityEngine;

namespace mvlib {
    [Serializable][CreateAssetMenu(menuName ="Scriptables/Event/Float", order = 4)] 
    public class FloatEvent : GameEvent<float> {}
}