using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;


public enum StateMons
{
    idle,run,attack,die
}

// public class CtrMons:MonoBehaviour
// {
//     public Animator ani;
//     public RectTransform hp;
// }

public class SMMonstor : MonoBehaviour
{

    // private StateMons _StateMons = StateMons.idle;

    [SerializeField]private Transform objHp;
    // Start is called before the first frame update
    // public static SMMonstor Ins;
    // public static List<SMMonstor> list = new List<SMMonstor>();


    [SerializeField] private Animator animator;
    [SerializeField] private Transform posPlayer;
    [SerializeField] private Transform posPlayerAtt;
    [SerializeField] private PlayerCtr player;

    public int hp = 3;
    private int hpMax = 3;
    private int id;
    public StateMons state = StateMons.idle;

    private static int MonsCount = 0;

    private Vector3 hpOffset;
    public void Init()
    {
        objHp = GameObject.Instantiate(objHp,objHp.parent);
        hpOffset = objHp.position - Camera.main.WorldToScreenPoint(transform.position) ;
        hpOffset = hpOffset - new Vector3(0,20,0);
        id = MonsCount;
        MonsCount++;
    }

    public void Reborn()
    {
        animator.SetInteger("State",0);
        gameObject.transform.position = _Conf0.PosMonsBorn + _Conf0.listRound12Pos[Random.Range(0, 12)]*5+
                                        new Vector3(Random.Range(-5f,5f),0,Random.Range(-5f,5f));
        objHp.gameObject.SetActive(true);
        state = StateMons.idle;
        changeState(StateMons.idle);
        setHp(hpMax);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
        objHp.position = screenPos + hpOffset;
        
        float distance = Vector3.Distance(posPlayer.position, this.transform.position);
        if (distance<2)
        {
            if (player.state != StatePlayer.die)
                changeState(StateMons.attack);
        }
        else if (distance<7)
        {
            changeState(StateMons.run);
        }
        else
        {
            changeState(StateMons.idle);
        }

        if (state!=StateMons.die)
        {
            float dis = (transform.position - posPlayer.position).magnitude;
            if (dis<3f)
            {
                player.TryAttack(this);
                Debug.Log("player attack"+hp);
            }
        }
        if (state == StateMons.run)
        {
            gameObject.transform.LookAt(posPlayer);
            Vector3 move = (gameObject.transform.position - posPlayer.position - _Conf0.listRound12Pos[runtoID]).normalized *_Conf0.SpeedMons * Time.deltaTime;
            gameObject.transform.Translate(move);
        }
    }

    private Coroutine curCoroutine;
    void changeState(StateMons statePlayer)
    {
        if (state == StateMons.die) 
            return;
        if (statePlayer != StateMons.die && state == StateMons.attack)
            return;
        
        curCoroutine = StartCoroutine(tryChangeState(statePlayer));
    }

    // private bool attacking = false;
    IEnumerator tryChangeState(StateMons statePlayer)
    {
        if (state == StateMons.die)
            yield break;
        if (statePlayer == StateMons.die)
        {
            // moveTo = Vector2.zero;
            state = StateMons.die;
            animator.SetInteger("State",3);
            objHp.gameObject.SetActive(false);
            yield return new WaitForSeconds(1f);
            gameObject.transform.DOMove(gameObject.transform.position - new Vector3(0, 3, 0), 2);
            yield return new WaitForSeconds(2f);
            Reborn();

            // yield return new WaitForSeconds(1f);
            // state = StatePlayer.idle;
        }
        else if(statePlayer == StateMons.attack)
        {
            if (state == StateMons.attack ||state == StateMons.die)
            {
                yield break;
            }
            state = StateMons.attack;
            // animator.SetInteger("State",0);
            animator.SetInteger("State",2);
            Debug.Log("!!!!!!!!!monstor attack");
            yield return new WaitForSeconds(0.7f);
            animator.SetInteger("State",0);
            // yield return new WaitForSeconds(0.5f);
            player.Attacked();
            yield return new WaitForSeconds(0.8f);
            if (state!=StateMons.die)
            {
                state = StateMons.idle;
                changeState(StateMons.idle);
            }
            
            yield break;
        }
        else
        {
            if (statePlayer == StateMons.run && state!=StateMons.run)
            {
                runtoID = Random.Range(0,12);
            }
            state = statePlayer;
            animator.SetInteger("State",(int)state);
        }
    }

    private int runtoID = 0;
    
    public void setHp(int _hp)
    {
        var trans = objHp.GetChild(0);
        trans.localScale = new Vector3(((float)_hp/(float)hpMax),1,1);
        if (hp!=_hp)
        {
            hp = _hp;
            objHp.localScale = Vector3.one*3;
            objHp.DOScale(Vector3.one, 0.2f);
        }
        if (hp<=0)
        {
            changeState(StateMons.die);
        }
    }
}