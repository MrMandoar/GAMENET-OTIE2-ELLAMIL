using Mirror;
using UnityEngine;

public class CustomRoomManager : NetworkRoomManager
{
    public override void OnRoomServerPlayersReady()
    {
        ServerChangeScene(GameplayScene);
    }

    public override GameObject OnRoomServerCreateGamePlayer(
        NetworkConnectionToClient conn,
        GameObject roomPlayer
    )
    {
        RoomPlayer rp = roomPlayer.GetComponent<RoomPlayer>();

        GameObject gamePlayer = Instantiate(playerPrefab);
        GamePlayer gp = gamePlayer.GetComponent<GamePlayer>();

        gp.playerIndex = rp.playerIndex;
        gp.playerName = rp.playerName;
        gp.selectedRole = rp.selectedRole;

        return gamePlayer;
    }

    public override void OnServerAddPlayer(NetworkConnectionToClient conn)
    {
        Transform spawn = SpawnManager.instance.GetSpawnPoint(numPlayers);
        GameObject player = Instantiate(playerPrefab, spawn.position, spawn.rotation);
        NetworkServer.AddPlayerForConnection(conn, player);
    }
}