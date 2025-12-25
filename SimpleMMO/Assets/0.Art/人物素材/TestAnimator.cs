using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class TestAnimator : MonoBehaviour
{
    public Animator animator;

    //状态 idle 0， 跑1，攻击2，死亡3
    // private Playable aaa;
    // Start is called before the first frame update
    void Start()
    {
        
        // Playable
    }

    // Update is called once per frame
    void Update()
    {
        
        if(Input.GetKeyDown(KeyCode.Alpha0))
        {
            animator.SetInteger("State",0);
        }
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            Debug.Log("a");
            StartCoroutine(startAtack());

        }

        if(Input.GetKeyDown(KeyCode.Alpha2))
        {
            Debug.Log("s");
            StartCoroutine(startDIe());
        }
        
        if(Input.GetKeyDown(KeyCode.Alpha3))
        {
            Debug.Log("s");
            StartCoroutine(startDIe());
        }
        
        // if(Input.GetKeyDown(KeyCode.Alpha4))
        // {
        //     Debug.Log("s");
        //     StartCoroutine(startDIe());
        // }
    }

    IEnumerator startAtack()
    {
        animator.SetInteger("State",2);
        yield return new WaitForSeconds(0.1f);
        animator.SetInteger("State",0);
        yield break;

    }

    IEnumerator startRun()
    {
        animator.SetInteger("State",1);
        yield return new WaitForSeconds(0.1f);
        animator.SetInteger("State",0);
        yield break;

    }

    IEnumerator startDIe()
    {
        animator.SetInteger("State",3);
        // yield return new WaitForSeconds(0.1f);
        // animator.SetInteger("State",0);
        yield break;

    }
}

