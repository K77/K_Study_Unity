//Animation Layers
//RuntimeAnimatorController
//AnimatorOverrideController 
//AnimationClip 
//Animator
//Animation
using UnityEngine;
using System.Collections;

public class TestAnimator1 : MonoBehaviour {
	
	public GameObject playerNan;
	public GameObject playerNv;
//	public AnimatorOverrideController control;
	public AnimationClip clip;

	private Animator aniNv;
	private Animator aniNan;

	// Use this for initialization
	void Start () {
		Application.targetFrameRate = 30;
		aniNv = playerNv.GetComponent<Animator> ();
		aniNan = playerNan.GetComponent<Animator> ();
//		control ["attack"] = clip;
//		aniNan.runtimeAnimatorController = control;
//		aniNv.runtimeAnimatorController = control;
	}
	
	// Update is called once per frame
	void Update () {
		Debug.Log ((88888888^10)+"Update");
	}

	void OnGUI(){
		if (GUI.Button (new Rect(20,40,80,20), "Level 1")) {
//			ani.SetBool ("attack",true);
//			ani.SetBool ("attack",false);
			aniNv.Play("attack",0);
		}

		if (GUI.Button (new Rect(20,70,80,20), "Level 1")) {
			//			ani.SetBool ("attack",true);
			//			ani.SetBool ("attack",false);
			//control.animationClips.("attack",0);
			aniNan.Play("attack",0);
		}
	}
	void OnPostRender(){
		Debug.Log ((88888888^10)+"OnPostRender");
	}
	void OnRenderImage(RenderTexture src, RenderTexture dest){
		Graphics.Blit(src, dest);
		Debug.Log ((88888888^10)+"OnRenderImage");
	}
}
