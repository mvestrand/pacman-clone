using UnityEngine.Events;
using UnityEngine;
//using System;

namespace mvlib {
[System.Serializable] public class UnityObjectEvent : UnityEvent<Object> {}
[System.Serializable] public class UnityIntEvent : UnityEvent<int> {}
[System.Serializable] public class UnityFloatEvent : UnityEvent<float> {}
[System.Serializable] public class UnityStringEvent : UnityEvent<string> {}
[System.Serializable] public class UnityBoolEvent : UnityEvent<bool> {}
}
