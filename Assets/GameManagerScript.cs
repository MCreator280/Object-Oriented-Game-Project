using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using TMPro;


public class GameManagerScript : MonoBehaviour
{
    public BossUnitScript BossStat;
    public SupportUnitScript SupportStat;
    public AttackerScript AttackerStat;

    public GameState State = GameState.CombatState;
    public SupportAction SupportAState = SupportAction.None;
    public AttackerAction AttackerAcState = AttackerAction.None;

   

    public TeamTurn TeammateCTurn = TeamTurn.SupportTurn;

    public BossAction BossActionState = BossAction.None;

    public int BossUnitTarget = 0;

    public int MagicMeter = 0;


    TeamTurn tt = TeamTurn.SupportTurn;

    BossAction ba = BossAction.None;

    public float PlayerTurnTimer = 2f;


    public bool ISPlayerTurn = true;
    
    public TextMeshPro SupportHealthTx;
    public TextMeshPro BossHealthTx;
    public TextMeshPro MagicMeterTx;
    public TextMeshPro AttackerHealthTx;

    //control Inputs
    private InputAction AttackInput;
    private InputAction BlockInput;
    private InputAction MagicInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        //BossUnitTarget = 1;
        //Debug.Log($"BossTarget {BossUnitTarget}");   

        AttackInput = InputSystem.actions.FindAction("Attack");
        BlockInput = InputSystem.actions.FindAction("Block");
        MagicInput = InputSystem.actions.FindAction("Magic");

    }

    // Update is called once per frame
    void Update()
    {



        if (ISPlayerTurn == true)
        {
            
        }
        else if (ISPlayerTurn == false && SupportAState != SupportAction.Block && BossUnitTarget == 0)
        {
            //Debug.Log("I'm done with my turn");
            SupportStat.Health--;
            ISPlayerTurn = true;
            tt = TeamTurn.SupportTurn;
        }
        else if( ISPlayerTurn == false && AttackerAcState != AttackerAction.Block && BossUnitTarget == 1)
        {
            AttackerStat.Health--;
            ISPlayerTurn = true;
            tt = TeamTurn.SupportTurn;
        }
        else if( ISPlayerTurn == false && AttackerAcState == AttackerAction.Block && BossUnitTarget == 1)
        {
            ISPlayerTurn = true;
            tt = TeamTurn.SupportTurn;
        }
        else if (ISPlayerTurn == false && SupportAState == SupportAction.Block && BossUnitTarget == 0)
        {
            //Debug.Log("Attack has been blocked");
            ISPlayerTurn = true;
            tt = TeamTurn.SupportTurn;
        }


        
    
        
        if(AttackInput.WasPressedThisFrame())
        {
            if(ISPlayerTurn == true && tt == TeamTurn.SupportTurn)
            {
                BossStat.Health --;
                SupportAState = SupportAction.Attack;
                tt = TeamTurn.AttackerTurn;
            }
            else if (ISPlayerTurn == true && tt == TeamTurn.AttackerTurn)
            {
                BossStat.Health -= 2;
                AttackerAcState = AttackerAction.Attack;
                tt = TeamTurn.None;
                ISPlayerTurn = false;
                BossUnitTarget = Random.Range(0,2);
            }
        }



        if(Keyboard.current.sKey.wasPressedThisFrame)
        {
            //Debug.Log("Time to block");
            if(ISPlayerTurn == true && tt == TeamTurn.SupportTurn)
            {
                SupportAState = SupportAction.Block;
                tt = TeamTurn.AttackerTurn;
            }
            else if(ISPlayerTurn == true && tt == TeamTurn.AttackerTurn)
            {
                AttackerAcState = AttackerAction.Block;
                tt = TeamTurn.None;
                ISPlayerTurn = false;
                BossUnitTarget = Random.Range(0,2);
            }
        
        }

        if(BossStat.Health <= 0)
        {
            SceneManager.LoadScene("WinScreen");
        }

        SupportHealthTx.text = "Support Health:" + SupportStat.Health;
        AttackerHealthTx.text = "Attacker Health" + AttackerStat.Health;
        BossHealthTx.text = "Boss Health:" + BossStat.Health;


        

        SetBossState(ba);

        SetTeamTurn(tt);

    }

    public void SetState(GameState gs)
    {
        State = gs;
        if(State == GameState.CombatState)
        {
            //Debug.Log("I'm in battle rightnow so lets fight");
        }
    }


    public void SetTeamTurn(TeamTurn tt)
    {
        TeammateCTurn = tt;
        if(TeammateCTurn == TeamTurn.SupportTurn)
        {
            Debug.Log("Support Turn");
        }
        else if (TeammateCTurn == TeamTurn.AttackerTurn)
        {
            Debug.Log("Attacker Turn");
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

public enum TeamTurn
{
    None = 0,
    SupportTurn = 1,
    AttackerTurn = 2,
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