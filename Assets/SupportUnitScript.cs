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

        if(Health <= 0)
        {
            GM.SupportISAlive = false;
        }
        else if (Health >= 1)
        {
            GM.SupportISAlive = true;
        }
       
    }

    public override void TakeTurn()
    {
        if(GM.SupportISAlive == true)
        {
            GM.SupportPortraitTransform.position = new Vector3 (-6.68f, -3.34f, 0);
            GM.AttackPortraitTransform.position = new Vector3 (-6.68f, -20.34f, 0);

            Debug.Log("Supporter Time to Attack");

            if(Keyboard.current.aKey.wasPressedThisFrame)
            {
                Debug.Log("I should be attacking");
                GM.ActiveChar = GM.AttackerStat;
                GM.BossStat.Health --;
                GM.MagicMeter ++;
                GM.SupportBlock = false;
            }
            if(Keyboard.current.sKey.wasPressedThisFrame && GM.MagicMeter > 0)
            {
                Debug.Log("I'm doing magic");
                GM.ActiveChar = GM.AttackerStat;
                GM.SupportStat.Health += 2;
                GM.AttackerStat.Health += 2;
                GM.MagicMeter --;
                GM.SupportBlock = false;
                
            }
            if(Keyboard.current.dKey.wasPressedThisFrame)
            {
                Debug.Log("I'm blocking");
                GM.ActiveChar = GM.AttackerStat;
                GM.SupportBlock = true;
                GM.MagicMeter ++;
            }
        }
        else
        {
            GM.ActiveChar = GM.AttackerStat;
        }
    }
}
