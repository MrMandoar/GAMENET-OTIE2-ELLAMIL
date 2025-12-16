using UnityEngine;
using Mirror;

public class MenuUI : MonoBehaviour
{
    public void CreateLobby()
    {
        NetworkManager.singleton.StartHost();
    }

    public void JoinLobby()
    {
        NetworkManager.singleton.StartClient();
    }

    void Update()
    {
        if (NetworkClient.isConnected)
            gameObject.SetActive(false);
    }


}