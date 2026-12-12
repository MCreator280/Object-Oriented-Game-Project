using UnityEngine;

public class BossUnitScript : CharacterScript
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Debug.Log($"Boss Health: {Health}");
        if(GM.SupportISAlive == false)
        {
            GM.BossUnitTarget = 1;
        }
        // else
        // {
        //     GM.BossUnitTarget = Random.Range(0,2)
        // }
        if(GM.AttackerISAlive == false)
        {
            GM.BossUnitTarget = 0;
        }
    }
    public override void TakeTurn()
    {
        Debug.Log("I'm Attacking, the boss");

        if(GM.BossUnitTarget == 0)
        {
            if(GM.SupportBlock == false)
            {
                GM.ActiveChar = GM.SupportStat;
                GM.SupportStat.Health -= 4;
            }
            else if (GM.SupportBlock == true)
            {
                GM.ActiveChar = GM.SupportStat;
                GM.SupportStat.Health -= 2;
            }
        }
        else if (GM.BossUnitTarget == 1)
        {
            if(GM.AttackBlock == false)
            {
                GM.ActiveChar = GM.SupportStat;
                GM.AttackerStat.Health -= 3;
            }
            else if(GM.AttackBlock == true)
            {
                GM.ActiveChar = GM.SupportStat;
                GM.AttackerStat.Health -= 2;
            }
        }

    }
    
}
