using UnityEngine;

public class ResetScript : MonoBehaviour
{
    public MoveableObstacleScript[] moveableObstaclesList;
    public StaticObjectScript[] staticObjectList;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveableObstaclesList = GameObject.FindObjectsByType<MoveableObstacleScript>(FindObjectsSortMode.None);
        staticObjectList = GameObject.FindObjectsByType<StaticObjectScript>(FindObjectsSortMode.None);
    }
    public void ResetEverything()
    {
        foreach (MoveableObstacleScript rp in moveableObstaclesList)
        {
            rp.ResetPosition();
        }
        foreach (StaticObjectScript rp in staticObjectList)
        {
            
            {
                rp.ResetPosition();
            }
            
        }





    }
}
