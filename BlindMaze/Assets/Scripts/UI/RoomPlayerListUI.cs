using UnityEngine;
using Mirror;
using TMPro;
using System.Text;

public class RoomPlayerListUI : MonoBehaviour
{
    public TMP_Text playerListText;

    void Update()
    {
        if (!NetworkClient.isConnected)
            return;

        CustomRoomManager roomManager = NetworkManager.singleton as CustomRoomManager;
        if (roomManager == null)
            return;

        StringBuilder sb = new StringBuilder();

        foreach (NetworkRoomPlayer roomPlayer in roomManager.roomSlots)
        {
            RoomPlayer rp = roomPlayer as RoomPlayer;
            if (rp == null)
                continue;

            string name = string.IsNullOrEmpty(rp.playerName)
                ? "Player " + rp.playerIndex
                : rp.playerName;

            string status = rp.readyToBegin ? "READY" : "NOT READY";

            sb.AppendLine(name + "  |  " + status);
        }

        playerListText.text = sb.ToString();
    }


}