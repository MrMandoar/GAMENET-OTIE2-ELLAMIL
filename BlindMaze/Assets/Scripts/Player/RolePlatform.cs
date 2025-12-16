using UnityEngine;
using Mirror;

public class RolePlatform : NetworkBehaviour
{
    public PlayerRole role;

    private Renderer rend;

    [SyncVar(hook = nameof(OnOccupiedChanged))]
    private bool isOccupied;

    void Start()
    {
        rend = GetComponent<Renderer>();
        rend.material.color = Color.red;
    }

    public override void OnStartServer()
    {
        isOccupied = false;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!isServer)
            return;

        GamePlayer gp = other.GetComponent<GamePlayer>();
        if (gp == null)
            return;

        if (isOccupied)
            return;

        gp.selectedRole = role;
        isOccupied = true;
    }

    void OnOccupiedChanged(bool oldValue, bool newValue)
    {
        if (rend == null)
            rend = GetComponent<Renderer>();

        rend.material.color = newValue ? Color.green : Color.red;
    }


}