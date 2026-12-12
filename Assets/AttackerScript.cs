using UnityEngine;
using UnityEngine.InputSystem;

public class AttackerScript : CharacterScript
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
            GM.AttackerISAlive = false;
        }
        else if (Health >= 1)
        {
            GM.AttackerISAlive = true;
        }
    }

    public override void TakeTurn()
    {
        if(GM.AttackerISAlive == true)
        {
            GM.SupportPortraitTransform.position = new Vector3 (-6.68f, -20.34f, 0);
            GM.AttackPortraitTransform.position = new Vector3 (-6.68f, -3.34f, 0);

            Debug.Log("Attacker Time to Attack");
            if(Keyboard.current.aKey.wasPressedThisFrame)
            {
                Debug.Log("I should be attacking");
                GM.ActiveChar = GM.BossStat;
                GM.BossStat.Health -= 2;
                GM.MagicMeter ++;
                GM.BossUnitTarget = Random.Range(0,2);
                GM.AttackBlock = false;
            }
            if(Keyboard.current.sKey.wasPressedThisFrame && GM.MagicMeter > 0)
            {
                Debug.Log("I'm doing magic");
                GM.ActiveChar = GM.BossStat;
                GM.BossStat.Health -= 3;
                GM.MagicMeter --;
                GM.BossUnitTarget = Random.Range(0,2);
                GM.AttackBlock = false;
                
            }
            if(Keyboard.current.dKey.wasPressedThisFrame)
            {
                Debug.Log("I'm blocking");
                GM.ActiveChar = GM.BossStat;
                GM.AttackBlock = true;
                GM.MagicMeter ++;
                GM.BossUnitTarget = Random.Range(0,2);
            }
        }
        else
        {
            GM.ActiveChar = GM.BossStat;
        }
    }
}
