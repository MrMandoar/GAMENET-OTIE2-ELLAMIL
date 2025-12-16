using UnityEngine;
using Mirror;

public class NetworkChat : NetworkBehaviour
{
    [Command]
    public void CmdSendMessage(string msg)
    {
        RpcReceiveMessage(msg);
    }

    [ClientRpc]
    void RpcReceiveMessage(string msg)
    {
        Debug.Log(msg);
    }


}