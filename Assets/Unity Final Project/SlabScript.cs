using UnityEngine;

public class SlabScript : MonoBehaviour
{
    public GameObject door;

    void OnTriggerEnter(Collider other)
    {
        door.GetComponent<DoorScript>().OpenDoor();
    }

    void OnTriggerExit(Collider other)
    {
        door.GetComponent<DoorScript>().CloseDoor();
    }

}
