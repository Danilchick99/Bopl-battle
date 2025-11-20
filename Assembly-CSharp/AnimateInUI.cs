using System;
using UnityEngine;

// Token: 0x020000F6 RID: 246
public class AnimateInUI : MonoBehaviour
{
	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x0600090A RID: 2314 RVA: 0x0005B18B File Offset: 0x0005938B
	public RectTransform RecTrans
	{
		get
		{
			return this.trans;
		}
	}

	// Token: 0x0600090B RID: 2315 RVA: 0x0005B194 File Offset: 0x00059394
	private void Awake()
	{
		this.trans = base.GetComponent<RectTransform>();
		if (this.trans == null)
		{
			this.OriginalPos = base.transform.position;
			return;
		}
		this.OriginalPos = this.trans.anchoredPosition;
	}

	// Token: 0x0600090C RID: 2316 RVA: 0x0005B1E4 File Offset: 0x000593E4
	private void Update()
	{
		if (this.trans == null)
		{
			base.transform.position = this.OriginalPos + this.direction.normalized * this.animateIn.Evaluate(Time.timeSinceLevelLoad);
			if (Time.timeSinceLevelLoad >= this.animateIn.keys[this.animateIn.length - 1].time)
			{
				base.enabled = false;
			}
			base.transform.position = this.OriginalPos + this.direction.normalized * this.animateIn.Evaluate(Time.timeSinceLevelLoad);
			if (Time.timeSinceLevelLoad >= this.animateIn.keys[this.animateIn.length - 1].time)
			{
				base.enabled = false;
				return;
			}
		}
		else
		{
			this.trans.anchoredPosition = this.OriginalPos + this.direction.normalized * this.animateIn.Evaluate(Time.timeSinceLevelLoad);
			if (Time.timeSinceLevelLoad >= this.animateIn.keys[this.animateIn.length - 1].time)
			{
				base.enabled = false;
			}
			this.trans.anchoredPosition = this.OriginalPos + this.direction.normalized * this.animateIn.Evaluate(Time.timeSinceLevelLoad);
			if (Time.timeSinceLevelLoad >= this.animateIn.keys[this.animateIn.length - 1].time)
			{
				base.enabled = false;
			}
		}
	}

	// Token: 0x0600090D RID: 2317 RVA: 0x0005B3A8 File Offset: 0x000595A8
	public void AnimateOut(float progress, AnimationCurve animateOut)
	{
		if (this.trans == null)
		{
			base.transform.position = this.OriginalPos + this.direction.normalized * animateOut.Evaluate(progress);
			return;
		}
		this.trans.anchoredPosition = this.OriginalPos + this.direction.normalized * animateOut.Evaluate(progress);
	}

	// Token: 0x0600090E RID: 2318 RVA: 0x0005B424 File Offset: 0x00059624
	private void OnDrawGizmosSelected()
	{
		if (this.trans == null)
		{
			Gizmos.DrawRay(base.transform.position, this.direction.normalized * 10f);
			return;
		}
		Gizmos.DrawRay(base.GetComponent<RectTransform>().position, this.direction.normalized * 10f);
	}

	// Token: 0x04000B52 RID: 2898
	private RectTransform trans;

	// Token: 0x04000B53 RID: 2899
	private Vector2 OriginalPos;

	// Token: 0x04000B54 RID: 2900
	public AnimationCurve animateIn;

	// Token: 0x04000B55 RID: 2901
	public Vector2 direction;
}
