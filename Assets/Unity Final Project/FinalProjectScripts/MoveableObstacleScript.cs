using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class MoveableObstacleScript : MonoBehaviour
{
    Vector3 startPosition;
    bool move =true;
    public bool slideable = false;
    void Start()
    {
        startPosition = gameObject.transform.position;
    }
    public void CanItMove(Vector3 moveDirection)
    {
        
        PerformRayCast(gameObject.transform.position, moveDirection);
        if (move==true)
        {
            gameObject.transform.position += moveDirection;
            if (slideable)
            {
                CanItMove(moveDirection);
            }

        }
        else
        {
            move = true;
        }
    }
    void PerformRayCast(Vector3 start, Vector3 direction)
    {
        RaycastHit hit;
        bool hashit = Physics.Raycast(start, direction, out hit, 10);
        if (hashit)
        {
            MoveableObstacleScript moveable = hit.collider.gameObject.GetComponentInParent<MoveableObstacleScript>();
            StaticObjectScript nonMoveable = hit.collider.gameObject.GetComponentInParent<StaticObjectScript>();
            if (moveable)
            {
                move = false;
            }
            else if(nonMoveable)
            {
                move = false;
                if(nonMoveable.Destroyable)
                {
                    Vector3 position = transform.position;
                    position.y -= 10;
                    transform.position = position;
                    nonMoveable.transform.position = position;
                }
            }
            else
            {
                move = true;
                
            }
        }  
    }
    public void ResetPosition()
    {
        gameObject.transform.position = startPosition;
        Debug.Log("Position Reset");
    }
}
