using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using Sirenix.Serialization;



[CreateAssetMenu(menuName ="Scriptables/GameMessageType")]
public class GameMessageType : ScriptableObject {
    
}

public struct GameMessage {
    public GameMessageType messageType;
    public object[] args;
}

public interface IGameMessage {}





// public struct MDamage : IGameMessage {
//     public int damage;
//     public string damageType;
// }
