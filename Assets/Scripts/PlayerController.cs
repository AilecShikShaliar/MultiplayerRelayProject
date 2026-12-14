using UnityEngine;
using Unity.Netcode;

public class PlayerController : NetworkBehaviour
{
    [SerializeField] private float moveSpeed = 6;
    private Rigidbody rb;
    private Vector3 input;

    void Start()
    {
        rb = GetComponent<Rigidbody>();

        if(IsLocalPlayer == true)
        {
            GetComponent<Renderer>().material.color = Color.darkMagenta;
        }
    }

    void Update()
    {
        if (IsLocalPlayer == false) return;
        input = new Vector3 (Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        //BOTÓN DE EMERGENCIA BRA
        if(Input.GetKeyDown(KeyCode.F1))
        {
            rb.linearVelocity = Vector3.zero;
            transform.position = new Vector3(0, 10, 0);
        }
    }
    private void FixedUpdate()
    {
        if (IsLocalPlayer == false) return;

        Vector3 velocity = input.normalized * moveSpeed;
        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }


}
