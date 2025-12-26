using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEditor;
using UnityEngine;

public enum StatePlayer
{
    idle,
    run,
    die
}
//idle的时候自动转向攻击
//移动的时候，只攻击前面的怪
public class PlayerCtr : MonoBehaviour
{
    public StatePlayer state { get; private set; }
    [SerializeField] private GameObject objPlayer;
    [SerializeField] private Animator animator;
    [SerializeField] private Transform MainCam;
    [SerializeField] private Transform objHp;
    private Vector3 hpOffset;
    private int hpMax = 5;
    private int hp = 5;

    private Vector3 posMainCam;
    // Start is called before the first frame update
    void Start()
    {
        posMainCam = MainCam.position;
        hpOffset = objHp.position - Camera.main.WorldToScreenPoint(transform.position) ;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
        objHp.position = screenPos + hpOffset;
        
        Vector3 posLast = objPlayer.transform.position;
        float distanse = _Conf0.SpeedPlayer * Time.deltaTime;
        // Vector3 disMove = moveTo
        objPlayer.transform.position = new Vector3(posLast.x + moveTo.x*distanse, 0, posLast.z + moveTo.y*distanse);
        MainCam.transform.DOMove(objPlayer.transform.position + posMainCam, 1f);
        // MainCam.position = objPlayer.transform.position + posMainCam;
    }
    
    Vector2 moveTo = Vector2.zero;

    public void moveOrStop(Vector2 pos)
    {
        if (state == StatePlayer.die)
        {
            return;
        }
        moveTo = pos.normalized;
        
        if (pos == Vector2.zero)
        {
            StartCoroutine(tryChangeState(StatePlayer.idle));
            return;
        }
        StartCoroutine(tryChangeState(StatePlayer.run));

        Vector3 rotateTo = new Vector3(moveTo.x,0,moveTo.y);
        Vector3 vector3 = objPlayer.transform.position;
        // objPlayer.transform.forward = rotateTo;
        // objPlayer.transform.DORotate(rotateTo,0.3f,RotateMode.Fast);
        objPlayer.transform.DOLookAt(rotateTo*100+vector3, 0.2f);
    }

    private bool attacking = false;
    public void TryAttack(SMMonstor monstor)
    {
        if (attacking || state == StatePlayer.die) return;
        monstor.setHp(monstor.hp-1);
        StartCoroutine(startAttack());
    }

    public void Attacked()
    {
        if (state == StatePlayer.die) return;
        setHp(hp-1);
        if (hp <= 0) StartCoroutine(tryChangeState(StatePlayer.die));
    }

    IEnumerator startAttack()
    {
        attacking = true;
        animator.SetBool("Attack",true);
        yield return new WaitForSeconds(1f);
        attacking = false;
    }

    void setHp(int _hp)
    {
        hp = _hp;
        var trans = objHp.GetChild(0);
        trans.localScale = new Vector3(((float)hp/(float)hpMax),1,1);
        objHp.localScale = Vector3.one*4;
        objHp.DOScale(Vector3.one, 0.2f);
    }

    IEnumerator tryChangeState(StatePlayer statePlayer)
    {
        if (statePlayer == StatePlayer.die)
        {
            moveTo = Vector2.zero;
            state = StatePlayer.die;
            animator.SetInteger("State",3);
            yield return new WaitForSeconds(3f);
            animator.SetInteger("State",0);
            gameObject.transform.position = Vector3.zero;
            setHp(hpMax);
            yield return new WaitForSeconds(1f);
            state = StatePlayer.idle;
        }
        else 
        {
            if (state == StatePlayer.die) yield break;
            state = statePlayer;
            animator.SetInteger("State",(int)state);
            yield break;
        }
    }
}