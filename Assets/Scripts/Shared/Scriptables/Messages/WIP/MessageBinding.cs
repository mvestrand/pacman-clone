using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using System.Reflection;
using System.Linq;


// [Serializable]
// public class MessageBinding {


//     private Type targetType;
//     // Unserialized
//     private string[] inspectorVoidHandlerMethodNames;
//     private MethodInfo[] inspectorVoidHandlerMethods;
//     // private string[] inspectorDynamicHandlerMethodNames;
//     // private MethodInfo[] inspectorDynamicHandlerMethods;
//     private Dictionary<string,Tuple<string[],MethodInfo[]>> targetTypeMethods;


//     // private string[] inspectorHandlerMethodNames;
//     // private MethodInfo[] inspectorHandlerMethods;
//     private string[] inspectorConversionMethodNames;
//     private MethodInfo[] messageConversionMethods;

//     private int[] messageConversionIndices;

//     private string messageParams;

//     // Serialized
//     [SerializeField] private string targetTypename;
//     [SerializeField] private MessageTypeReference message;
//     public MessageTypeReference Message { get { return message;} }




//     private static string ReturnTypeAsString(MethodInfo method) {
//         return method.ReturnType.FullName;
//     }

//     private static string GetParamsAsString(MethodInfo method) {
//         return String.Join(",", method.GetParameters().Select(x => x.ParameterType.FullName).ToArray());
//     }


// }



