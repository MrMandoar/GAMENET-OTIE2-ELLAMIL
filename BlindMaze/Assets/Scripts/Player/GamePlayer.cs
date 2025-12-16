using UnityEngine;
using Mirror;

public class GamePlayer : NetworkBehaviour
{
    [SyncVar]
    public int playerIndex;

    [SyncVar]
    public string playerName;

    [SyncVar]
    public PlayerRole selectedRole;


}