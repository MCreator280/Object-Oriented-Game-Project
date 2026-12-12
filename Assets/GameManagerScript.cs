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

    public Transform SupportPortraitTransform;
    public Transform AttackPortraitTransform;

   

    public TeamTurn TeammateCTurn = TeamTurn.SupportTurn;

    public BossAction BossActionState = BossAction.None;

    public int BossUnitTarget = 0;

    public int MagicMeter = 0;


    //TeamTurn tt = TeamTurn.SupportTurn;

    //BossAction ba = BossAction.None;

    public float PlayerTurnTimer = 2f;



   //public bool ISPlayerTurn = true;

    public bool SupportBlock = false;
    public bool AttackBlock = false;

    public bool SupportISAlive = true;
    public bool AttackerISAlive = true;
    
    public TextMeshPro SupportHealthTx;
    public TextMeshPro BossHealthTx;
    public TextMeshPro MagicMeterTx;
    public TextMeshPro AttackerHealthTx;

    //control Inputs
    private InputAction AttackInput;
    private InputAction BlockInput;
    private InputAction MagicInput;

    public CharacterScript ActiveChar;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        ActiveChar = SupportStat;

        //BossUnitTarget = 1;
        //Debug.Log($"BossTarget {BossUnitTarget}");   

        // AttackInput = InputSystem.actions.FindAction("Attack");
        // BlockInput = InputSystem.actions.FindAction("Block");
        // MagicInput = InputSystem.actions.FindAction("Magic");

    }

    // Update is called once per frame
    void Update()
    {

        if( SupportISAlive == false && AttackerISAlive == false)
        {
            SceneManager.LoadScene("GameOverScreen");
        }


        if(ActiveChar != null)
            ActiveChar.TakeTurn();


        MagicMeter = Mathf.Clamp(MagicMeter, 0, 3);
        SupportStat.Health = Mathf.Clamp(SupportStat.Health, 0, 10);
        AttackerStat.Health = Mathf.Clamp(AttackerStat.Health, 0, 12);

        // if (ISPlayerTurn == true)
        // {
            
        // }
        // else if (ISPlayerTurn == false && SupportAState != SupportAction.Block && BossUnitTarget == 0)
        // {
        //     //Debug.Log("I'm done with my turn");
        //     SupportStat.Health -= 2;
        //     ISPlayerTurn = true;
        //     tt = TeamTurn.SupportTurn;
        // }
        // else if( ISPlayerTurn == false && AttackerAcState != AttackerAction.Block && BossUnitTarget == 1)
        // {
        //     AttackerStat.Health -= 2;
        //     ISPlayerTurn = true;
        //     tt = TeamTurn.SupportTurn;
        // }
        // else if( ISPlayerTurn == false && AttackerAcState == AttackerAction.Block && BossUnitTarget == 1)
        // {
        //     AttackerStat.Health -= 1;
        //     ISPlayerTurn = true;
        //     tt = TeamTurn.SupportTurn;
        // }
        // else if (ISPlayerTurn == false && SupportAState == SupportAction.Block && BossUnitTarget == 0)
        // {
        //     //Debug.Log("Attack has been blocked");
        //     SupportStat.Health -= 1;
        //     ISPlayerTurn = true;
        //     tt = TeamTurn.SupportTurn;
        // }


        
    
        
        // if(AttackInput.WasPressedThisFrame())
        // {
        //     if(ISPlayerTurn == true && tt == TeamTurn.SupportTurn)
        //     {
        //         BossStat.Health --;
        //         SupportAState = SupportAction.Attack;
        //         tt = TeamTurn.AttackerTurn;
        //         MagicMeter ++;
        //     }
        //     else if (ISPlayerTurn == true && tt == TeamTurn.AttackerTurn)
        //     {
        //         BossStat.Health -= 2;
        //         AttackerAcState = AttackerAction.Attack;
        //         tt = TeamTurn.None;
        //         ISPlayerTurn = false;
        //         BossUnitTarget = Random.Range(0,2);
        //         MagicMeter ++;
        //     }
        // }



        // if(Keyboard.current.sKey.wasPressedThisFrame)
        // {
        //     //Debug.Log("Time to block");
        //     if(ISPlayerTurn == true && tt == TeamTurn.SupportTurn)
        //     {
        //         SupportAState = SupportAction.Block;
        //         tt = TeamTurn.AttackerTurn;
        //         MagicMeter ++;
        //     }
        //     else if(ISPlayerTurn == true && tt == TeamTurn.AttackerTurn)
        //     {
        //         AttackerAcState = AttackerAction.Block;
        //         tt = TeamTurn.None;
        //         ISPlayerTurn = false;
        //         BossUnitTarget = Random.Range(0,2);
        //         MagicMeter ++;
        //     }
        
        // }

        // if(Keyboard.current.dKey.wasPressedThisFrame)
        // {
        //     if(ISPlayerTurn == true && tt == TeamTurn.SupportTurn && MagicMeter > 0 && SupportStat.Health < 10 && AttackerStat.Health < 12)
        //     {
        //         SupportAState = SupportAction.Magic;
        //         SupportStat.Health += 2;
        //         AttackerStat.Health += 2;
        //         tt = TeamTurn.AttackerTurn;
        //         MagicMeter --;
        //     }
        //     else if(ISPlayerTurn == true && tt == TeamTurn.AttackerTurn && MagicMeter > 0)
        //     {
        //         AttackerAcState = AttackerAction.Magic;
        //         BossStat.Health -= 4;
        //         tt = TeamTurn.None;
        //         ISPlayerTurn = false;
        //         BossUnitTarget = Random.Range(0,2);
        //         MagicMeter --;

        //     }
        // }

        if(BossStat.Health <= 0)
        {
            SceneManager.LoadScene("WinScreen");
        }

        SupportHealthTx.text = "Spirit " + SupportStat.Health + "/10";
        AttackerHealthTx.text = "Caster" + AttackerStat.Health + "/12";
        BossHealthTx.text = "Boss Health:" + BossStat.Health;
        MagicMeterTx.text = "MP: " + MagicMeter;


        

        // SetBossState(ba);

        // SetTeamTurn(tt);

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
            SupportPortraitTransform.position = new Vector3 (-6.68f, -3.34f, 0);
            AttackPortraitTransform.position = new Vector3 (-6.68f, -20.34f, 0);
        }
    
        else if (TeammateCTurn == TeamTurn.AttackerTurn)
        {
            Debug.Log("Attacker Turn");
            SupportPortraitTransform.position = new Vector3 (-6.68f, -20.34f, 0);
            AttackPortraitTransform.position = new Vector3 (-6.68f, -3.34f, 0);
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
    Dead = 4,
}

public enum AttackerAction
{
    None = 0,
    Attack = 1,
    Block = 2,
    Magic = 3,
    Dead = 4,
}

public enum BossAction
{
    None = 0,
    Attack1 = 1,
    Attack2 = 2,
}