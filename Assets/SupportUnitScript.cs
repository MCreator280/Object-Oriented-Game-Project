using UnityEngine;
using UnityEngine.InputSystem;

public class SupportUnitScript : CharacterScript
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        
       
    }

    public override void TakeTurn()
    {
        Debug.Log("Supporter Time to Attack");
        if(Keyboard.current.aKey.wasPressedThisFrame)
        {
            Debug.Log("I should be attacking");
            GM.ActiveChar = GM.BossStat;
            GM.BossStat.Health --;
            GM.MagicMeter ++;
        }
        if(Keyboard.current.sKey.wasPressedThisFrame && GM.MagicMeter > 0)
        {
            Debug.Log("I'm doing magic");
            GM.ActiveChar = GM.BossStat;
            GM.SupportStat.Health += 2;
            GM.AttackerStat.Health += 2;
            GM.MagicMeter --;
            
        }
        if(Keyboard.current.dKey.wasPressedThisFrame)
        {
            Debug.Log("I'm blocking");
            GM.ActiveChar = GM.BossStat;
            GM.SupportBlock = true;
            GM.MagicMeter ++;
        }
    }
}
