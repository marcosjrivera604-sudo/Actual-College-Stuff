using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
public class ScoreKeeper : MonoBehaviour
{
    public TextMeshProUGUI Player1;
    public TextMeshProUGUI Player2;
    public CombatController pc1;
    public CombatController pc2;
    
    void Start()
    {
       
  
    }

    // Update is called once per frame
    void Update()
    {
        UpdateUI();
    }
    public void UpdateUI()
    {
        Player1.text = pc1.kills.ToString();
        Player2.text = pc2.kills.ToString();
    }
}
