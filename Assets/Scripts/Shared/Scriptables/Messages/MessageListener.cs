using UnityEngine;

using Sirenix.OdinInspector;
using Sirenix.Serialization;

[RequireComponent(typeof(MessageAgent))]
public class MessageListener : SerializedMonoBehaviour, IGameMessageCallbackReceiver {   

    

    [OdinSerialize] private static FixedMessageTable<MessageListener> fixedMessageTable;

    [OdinSerialize] private static int TestInt;


    void Awake() {
        fixedMessageTable = new FixedMessageTable<MessageListener>();
    }

    void OnEnable() {
        var messenger = GetComponent<MessageAgent>();
        messenger.RegisterListener(AcceptMessage);
    }
    void OnDisable() {
        var messenger = GetComponent<MessageAgent>();
        messenger.DeregisterListener(AcceptMessage);        
    }

    void AcceptMessage(object message) {
        fixedMessageTable.SendMessage(this, message);
    }

    // [FixedMessageCallback]
    // public void OnDamage(mvlib.MDamage damage) {

    // }


}




