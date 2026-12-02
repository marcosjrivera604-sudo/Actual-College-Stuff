using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonManager : MonoBehaviour
{
    string MainMenu="Lab9_MainMenu";
    string Soccer="Lab5_Level";
    string Plinko = "Lab6_Level";
    string Combat = "Lab7_Level";
   
    public void GoToMainMenu()
    {
        Debug.Log("Main Menu");
        SceneManager.LoadScene(MainMenu);

    }
    public void GoToSoccer()
    {
        Debug.Log("Soccer");
        SceneManager.LoadScene(Soccer);

    }
    public void GoToPlinko()
    {
        Debug.Log("Plinko");
        SceneManager.LoadScene(Plinko);

    }
    public void GoToCombat()
    {
        Debug.Log("Combat");
        SceneManager.LoadScene(Combat);

    }
    
}
