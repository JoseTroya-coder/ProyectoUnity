using UnityEngine;
public class FollowPlayer : MonoBehaviour
{
    public GameObject player;
    public Vector3 offset = new Vector3(0, 5, -8);
    public Vector3 driverOffset = new Vector3(0, 2.4f, 0.8f);
    public float driverLookDistance = 20f;
    private bool driverView;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C))
        {
            driverView = !driverView;
        }
    }
    void LateUpdate()
    {
        if (player == null) return;
        if (driverView)
        {
            transform.position = player.transform.TransformPoint(driverOffset);
            transform.rotation = player.transform.rotation;
            transform.LookAt(player.transform.TransformPoint(new Vector3(0, driverOffset.y, driverLookDistance)));
        }
        else
        {
            transform.position = player.transform.position + player.transform.rotation * offset;
            transform.LookAt(player.transform.position + Vector3.up * 1.5f);
        }
    }
}
