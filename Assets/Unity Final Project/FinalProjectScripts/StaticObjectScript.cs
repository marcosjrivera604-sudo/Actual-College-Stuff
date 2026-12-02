using UnityEngine;

public class StaticObjectScript : MonoBehaviour
{
    public bool Destroyable = false;
    Vector3 startposition;
    void Start()
    {
        if (Destroyable)
        {
            startposition = transform.position;
        }
            
    }
    public void ResetPosition()
    {
        if (Destroyable)
        {
            transform.position = startposition;
        }
    }
}
