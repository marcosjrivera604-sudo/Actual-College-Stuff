using UnityEngine;

public class StaticObjectScript : MonoBehaviour
{
    public bool Destroyable = false;
    Vector3 startposition;
    void Start()
    {
        startposition = transform.position;
    }
    public void ResetPosition()
    {
        transform.position = startposition;
    }
}
