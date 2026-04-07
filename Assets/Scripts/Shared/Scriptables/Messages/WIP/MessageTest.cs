using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using System;
using Sirenix.OdinInspector;

public class MessageTest : SerializedMonoBehaviour, IGameMessageCallbackReceiver {

    // [SerializeField] private MessageTypeReference message;

    // [SerializeField] private MessageCallback<MessageTest> callback;

    // [SerializeField] private SerializableType testType;
    


    public void Awake() {


        Action<int> inst1 = TestCallback;

        Delegate obj1 = inst1;

        Action<int> inst2 = TestCallback;
        Delegate obj2 = inst2;

        Debug.Log("Test equal: "+ (obj1 == obj2));


    }



    private void TestCallback(int i) {

    }
    //[SerializeField] private StaticMessageTable<MessageTest> messageTable;


    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PrintHello() {
        Debug.Log("Hello");
    }

}
