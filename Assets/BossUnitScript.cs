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
    }
    public override void TakeTurn()
    {
        Debug.Log("I'm Attacking, the boss");

        if(GM.SupportBlock != true)
        {
            GM.ActiveChar = GM.SupportStat;
            GM.SupportStat.Health--;
        }
        else
        {
            GM.ActiveChar = GM.SupportStat;
            GM.SupportBlock = false;
        }
    }
}
