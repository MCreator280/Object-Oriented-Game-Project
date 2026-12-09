using UnityEngine;

public class CharacterScript : MonoBehaviour
{
    public GameManagerScript GM;
    public float Health = 0;
    public float Attack = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        TakeTurn();
    }

    public virtual void TakeTurn()
    {
        //Debug.Log("It's gonna be someone's turn");
    }
}
