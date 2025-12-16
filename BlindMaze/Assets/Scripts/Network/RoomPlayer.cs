using UnityEngine;
using Mirror;

public enum PlayerRole
{
    None,
    Blind,
    Observer
}

public class RoomPlayer : NetworkRoomPlayer
{
    [SyncVar]
    public int playerIndex;

    [SyncVar]
    public string playerName;

    [SyncVar]
    public PlayerRole selectedRole = PlayerRole.None;

    public override void OnStartServer()
    {
        playerIndex = connectionToClient.connectionId;
    }

    [Command]
    public void CmdSetReady()
    {
        CmdChangeReadyState(true);
    }

    [Command]
    public void CmdSetName(string newName)
    {
        playerName = newName;
    }


}