using UnityEngine;

public class DoorScript : MonoBehaviour
{
    Vector3 position;

    
    public void OpenDoor()
    {
        position = transform.position;
        position.y += 10;
        transform.position = position;
    }
    public void CloseDoor()
    {
        position = transform.position;
        position.y -= 10;
        transform.position = position;
    }
}
