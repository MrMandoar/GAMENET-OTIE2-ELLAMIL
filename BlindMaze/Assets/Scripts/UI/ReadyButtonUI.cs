using UnityEngine;
using Mirror;

public class ReadyButtonUI : MonoBehaviour
{
    private RoomPlayer localRoomPlayer;

    public void SetReady()
    {
        // Get the local RoomPlayer only once
        if (localRoomPlayer == null)
        {
            if (NetworkClient.connection == null || NetworkClient.connection.identity == null)
            {
                Debug.LogWarning("Not connected yet");
                return;
            }

            localRoomPlayer = NetworkClient.connection.identity.GetComponent<RoomPlayer>();
            if (localRoomPlayer == null)
            {
                Debug.LogWarning("RoomPlayer component missing on the player prefab");
                return;
            }
        }

        // Call the command
        localRoomPlayer.CmdSetReady();
    }
}
