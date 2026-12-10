using UnityEngine;
public class PlayerController : MonoBehaviour
{
    public float speed = 15f;
    public float turnSpeed = 60f;
    public float minX = -8f;
    public float maxX = 8f;
    private float horizontalInput;
    private float forwardInput;
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        forwardInput = Input.GetAxis("Vertical");
        transform.Translate(Vector3.forward * speed * forwardInput * Time.deltaTime);
        transform.Rotate(Vector3.up, turnSpeed * horizontalInput * forwardInput * Time.deltaTime);
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x, minX, maxX);
        transform.position = position;
    }
}
