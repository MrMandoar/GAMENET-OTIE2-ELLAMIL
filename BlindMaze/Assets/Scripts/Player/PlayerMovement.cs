using UnityEngine;
using Mirror;

public class PlayerMovement : NetworkBehaviour
{
    public float moveSpeed = 5f;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (!isLocalPlayer)
            return;
    }

    void FixedUpdate()
    {
        if (!isLocalPlayer)
            return;

        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");

        Vector3 move = new Vector3(h, 0f, v) * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + move);

        if (Input.GetKey(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * 1f, ForceMode.Impulse);
        }
    }

    [SyncVar]
    public bool isBlindPlayer;

    public override void OnStartServer()
    {
        isBlindPlayer = NetworkServer.connections.Count == 1;
    }


}