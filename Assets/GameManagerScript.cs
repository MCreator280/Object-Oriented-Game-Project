using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;


public class GameManagerScript : MonoBehaviour
{
    public BossUnitScript BossStat;
    public SupportUnitScript SupportStat;

    public GameState State = GameState.CombatState;
    public PlayerTurn PlayerTState = PlayerTurn.ActiveTurn;
    public SupportAction SupportAState = SupportAction.None;
    public AttackerAction AttackerAcState = AttackerAction.None;

    public SupportTurn SupportATurn = SupportTurn.ActiveTurn;
    public AttackerTurn AttackerATurn = AttackerTurn.None;


    public BossAction BossActionState = BossAction.None;

    public int BossUnitTarget = 0;

    PlayerTurn pt = PlayerTurn.ActiveTurn;
    SupportTurn st = SupportTurn.ActiveTurn;
    AttackerTurn at = AttackerTurn.None;

    BossAction ba = BossAction.None;

    public float PlayerTurnTimer = 2f;


    public bool SupportISActive = false;
    
    public TextMeshPro SupportHealthTx;
    public TextMeshPro BossHealthTx;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        BossUnitTarget = Random.Range(0,1);
        //Debug.Log($"BossTarget {BossUnitTarget}");   

    }

    // Update is called once per frame
    void Update()
    {


        if (State == GameState.CombatState)
        {
            //Debug.Log("I'm in a fight");
        }

        if (pt == PlayerTurn.ActiveTurn)
        {
            
        }
        else if (pt == PlayerTurn.None && SupportAState != SupportAction.Block )
        {
            Debug.Log("I'm done with my turn");
            SupportStat.Health--;
            pt = PlayerTurn.ActiveTurn;
            st = SupportTurn.ActiveTurn;
        }
        else if (pt == PlayerTurn.None && SupportAState == SupportAction.Block)
        {
            Debug.Log("Attack has been blocked");
            pt = PlayerTurn.ActiveTurn;
            st = SupportTurn.ActiveTurn;
        }


        
    
        
        if(Keyboard.current.aKey.wasPressedThisFrame )
        {
            if(pt == PlayerTurn.ActiveTurn && st == SupportTurn.ActiveTurn)
            {
                BossStat.Health --;
                SupportAState = SupportAction.Attack;
                st = SupportTurn.None;
                at = AttackerTurn.ActiveTurn;
            }
            else if (pt == PlayerTurn.ActiveTurn && at == AttackerTurn.ActiveTurn)
            {
                BossStat.Health -= 2;
                pt = PlayerTurn.None;
                at = AttackerTurn.None;
                BossUnitTarget = Random.Range(0,7);
            }
        }



        if(Keyboard.current.sKey.wasPressedThisFrame)
        {
            //Debug.Log("Time to block");
            if(pt == PlayerTurn.ActiveTurn && st == SupportTurn.ActiveTurn)
            {
                SupportAState = SupportAction.Block;
                st = SupportTurn.None;
                at = AttackerTurn.ActiveTurn;
            }
        
        }

        if(BossStat.Health <= 0)
        {
            SceneManager.LoadScene("WinScreen");
        }

        SupportHealthTx.text = "Support Health:" + SupportStat.Health;
        BossHealthTx.text = "Boss Health:" + BossStat.Health;

        
        SetPlayerState(pt);

        SetSupportTurnState(st);

        SetAttackerTurnState(at);

        SetBossState(ba);

    }

    public void SetState(GameState gs)
    {
        State = gs;
        if(State == GameState.CombatState)
        {
            //Debug.Log("I'm in battle rightnow so lets fight");
        }
    }

    public void SetPlayerState(PlayerTurn pt)
    {
        PlayerTState = pt;
        if(PlayerTState == PlayerTurn.ActiveTurn)
        {
            //Debug.Log("My chance to attack now");
        }
        else if (PlayerTState == PlayerTurn.None)
        {
            //Debug.Log("It's the boss turn");
        }
    }

    public void SetSupportTurnState(SupportTurn st)
    {
        SupportATurn = st;
        if(SupportATurn == SupportTurn.ActiveTurn)
        {
            Debug.Log("Support Turn");
        }
        else if (SupportATurn == SupportTurn.None)
        {
            Debug.Log("Support Turn has ended");
        }
    }

    public void SetAttackerTurnState(AttackerTurn at)
    {
        AttackerATurn = at;
        if(AttackerATurn == AttackerTurn.ActiveTurn)
        {
            Debug.Log("Attacker Turn");
        }
        else if (AttackerATurn == AttackerTurn.None)
        {
            Debug.Log("Attacker Turn has ended");
        }
    }

    public void SetBossState(BossAction ba)
    {
        BossActionState = ba;
        if(BossActionState == BossAction.None)
        {
            //Debug.Log("I'm about to attack, from boss");
        }
        if(BossActionState == BossAction.Attack1)
        {
            //BossStat.Health--;
        }
    }

}

public enum GameState
{
    None = 0,
    CombatState = 1,
    WorldWalkingState = 2,

}

public enum PlayerTurn
{
    None = 0,
    ActiveTurn = 1,
}

public enum SupportTurn
{
    None = 0,
    ActiveTurn = 1,
}

public enum AttackerTurn
{
    None = 0,
    ActiveTurn = 1,
}

public enum SupportAction
{
    None = 0,
    Attack = 1,
    Block = 2,
    Magic = 3,
}

public enum AttackerAction
{
    None = 0,
    Attack = 1,
    Block = 2,
    Magic = 3,
}

public enum BossAction
{
    None = 0,
    Attack1 = 1,
    Attack2 = 2,
}