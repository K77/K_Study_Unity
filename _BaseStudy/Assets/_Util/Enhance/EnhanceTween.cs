using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;

public static class EnhanceTween
{

	public static Sequence DOSwag(this Transform target, Vector3 endValue, float jumpPower, int numJumps, float duration, bool snapping = false)
	{
		if (numJumps < 1)
		{
			numJumps = 1;
		}
		duration = duration / 3 / numJumps;
		float startPosY = 0f;
		float offsetY = -1f;
		bool offsetYSet = false;
		Sequence s = DOTween.Sequence();
		Tween yTween = DOTween.To(() => target.position, delegate (Vector3 x)
		{
			target.position = x;
		}, new Vector3(jumpPower, 0f, 0f), duration).SetOptions(AxisConstraint.X, snapping).SetEase(Ease.OutQuad)
			.SetRelative()
			.SetLoops(numJumps * 2, LoopType.Yoyo)
			.OnStart(delegate
			{
				startPosY = (target.position).y;
			});

		s.Append(DOTween.To(() => target.position, delegate (Vector3 x)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			target.position = x;
		}, new Vector3(-jumpPower, 0f, 0f), duration).SetOptions(AxisConstraint.X, snapping).SetEase(Ease.OutQuad)
			.SetRelative()
			.SetLoops(numJumps * 2, LoopType.Yoyo));

		s.Append(DOTween.To(() => target.position, delegate (Vector3 x)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			target.position = x;
		}, new Vector3(endValue.x, 0f, 0f), duration).SetOptions(AxisConstraint.X, snapping).SetEase(Ease.Linear)).Join(DOTween.To(() => target.position, delegate (Vector3 x)
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			target.position = x;
		}, new Vector3(0f, 0f, endValue.z), duration).SetOptions(AxisConstraint.Z, snapping).SetEase(Ease.Linear)).Join(yTween)
			.SetTarget(target)
			.SetEase(DOTween.defaultEaseType);
		yTween.OnUpdate(delegate
		{
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			//IL_004c: Unknown result type (might be due to invalid IL or missing references)
			//IL_007b: Unknown result type (might be due to invalid IL or missing references)
			if (!offsetYSet)
			{
				offsetYSet = true;
				offsetY = (s.isRelative ? endValue.y : (endValue.y - startPosY));
			}
			Vector3 position = target.position;
			position.x += DOVirtual.EasedValue(0f, offsetY, yTween.ElapsedPercentage(), Ease.OutQuad);
			target.position = position;
		});
		return s;
	}

	/// <summary>Tweens a CanvasGroup's alpha color to the given value.
	/// Also stores the canvasGroup as the tween's target so it can be used for filtered operations</summary>
	/// <param name="endValue">The end value to reach</param><param name="duration">The duration of the tween</param>
	public static Tweener DOFade(this CanvasGroup target, float endValue, float duration)
	{
		return DOTween.To(() => target.alpha, x => target.alpha = x, endValue, duration)
			.SetTarget(target);
	}

	public static Sequence DoScore(this Text currentScoreText, int mOldScore, int newScore, float duration)
	{
		//函数内初始化
		Sequence mScoreSequence = DOTween.Sequence();
		//函数内设置属性
		mScoreSequence.SetAutoKill(false);
		mScoreSequence.Append(DOTween.To(delegate (float value)
		{
			//向下取整
			var temp = Math.Floor(value);
			//向Text组件赋值
			currentScoreText.text = temp + "";
		}, mOldScore, newScore, duration));
		return mScoreSequence;
	}
}
