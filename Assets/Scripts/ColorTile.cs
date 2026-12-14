using System.Collections;
using UnityEngine;

public class ColorTile : MonoBehaviour
{
    public TileColor assignedColor;
    [SerializeField] private Renderer rend;


    private Rigidbody rb;
    private Vector3 startingPos;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        startingPos = transform.position;
    }

    //Asigna a este tile eun color y cambie su material acorde al color asignado
    public void SetupColor(TileColor color, Material colorMaterial)
    {
        assignedColor = color;
        rend.sharedMaterial = colorMaterial;
    }

    public void Fall()
    {
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.linearVelocity = -Vector3.up;
        StartCoroutine(ResartCrt());
    }

    IEnumerator ResartCrt()
    {
        yield return new WaitForSeconds(3);
        BackToPosition();
    }

    public void BackToPosition()
    {
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = startingPos;
        transform.rotation = Quaternion.Euler(0,0,0);
    }


}
