using System;
using UnityEngine;

// Token: 0x020000F5 RID: 245
public class AnimateInOutUI : MonoBehaviour
{
	// Token: 0x06000901 RID: 2305 RVA: 0x0005AB24 File Offset: 0x00058D24
	private void Awake()
	{
		this.originalHeights = new float[this.animatedTransforms.Length];
		for (int i = 0; i < this.animatedTransforms.Length; i++)
		{
			this.originalHeights[i] = (this.horizontalInstead ? this.animatedTransforms[i].anchoredPosition.x : this.animatedTransforms[i].anchoredPosition.y);
			if (this.horizontalInstead)
			{
				this.animatedTransforms[i].anchoredPosition = new Vector2(this.startHeight, this.animatedTransforms[i].anchoredPosition.y);
			}
			else
			{
				this.animatedTransforms[i].anchoredPosition = new Vector2(this.animatedTransforms[i].anchoredPosition.x, this.startHeight);
			}
		}
		this.reverse = true;
		this.animatingIn = true;
		this.timeSinceAnimateOut = -this.delay;
	}

	// Token: 0x06000902 RID: 2306 RVA: 0x0005AC0C File Offset: 0x00058E0C
	private void Start()
	{
		if (this.autoCallAnimateInOnStart)
		{
			this.AnimateIn();
		}
	}

	// Token: 0x06000903 RID: 2307 RVA: 0x0005AC1C File Offset: 0x00058E1C
	public void AnimateIn()
	{
		this.reverse = false;
		this.animatingIn = true;
		this.timeSinceAnimateIn = -this.delay;
		for (int i = 0; i < this.animatedTransforms.Length; i++)
		{
			if (this.horizontalInstead)
			{
				this.animatedTransforms[i].anchoredPosition = new Vector2(this.startHeight, this.animatedTransforms[i].anchoredPosition.y);
			}
			else
			{
				this.animatedTransforms[i].anchoredPosition = new Vector2(this.animatedTransforms[i].anchoredPosition.x, this.startHeight);
			}
		}
	}

	// Token: 0x06000904 RID: 2308 RVA: 0x0005ACB8 File Offset: 0x00058EB8
	public void AnimateOut()
	{
		this.animatingIn = false;
		this.reverse = false;
		this.timeSinceAnimateOut = -this.delay;
		for (int i = 0; i < this.animatedTransforms.Length; i++)
		{
			if (this.horizontalInstead)
			{
				this.animatedTransforms[i].anchoredPosition = new Vector2(this.originalHeights[i], this.animatedTransforms[i].anchoredPosition.y);
			}
			else
			{
				this.animatedTransforms[i].anchoredPosition = new Vector2(this.animatedTransforms[i].anchoredPosition.x, this.originalHeights[i]);
			}
		}
	}

	// Token: 0x06000905 RID: 2309 RVA: 0x0005AD58 File Offset: 0x00058F58
	public void AnimateIn_reverse()
	{
		this.reverse = true;
		this.animatingIn = true;
		this.timeSinceAnimateIn = this.animate01.Duration();
		for (int i = 0; i < this.animatedTransforms.Length; i++)
		{
			if (this.horizontalInstead)
			{
				this.animatedTransforms[i].anchoredPosition = new Vector2(this.originalHeights[i], this.animatedTransforms[i].anchoredPosition.y);
			}
			else
			{
				this.animatedTransforms[i].anchoredPosition = new Vector2(this.animatedTransforms[i].anchoredPosition.x, this.originalHeights[i]);
			}
		}
	}

	// Token: 0x06000906 RID: 2310 RVA: 0x0005ADFC File Offset: 0x00058FFC
	public void AnimateOut_reverse()
	{
		this.reverse = true;
		this.animatingIn = false;
		this.timeSinceAnimateOut = this.animate01.Duration();
		for (int i = 0; i < this.animatedTransforms.Length; i++)
		{
			if (this.horizontalInstead)
			{
				this.animatedTransforms[i].anchoredPosition = new Vector2(this.endHeight, this.animatedTransforms[i].anchoredPosition.y);
			}
			else
			{
				this.animatedTransforms[i].anchoredPosition = new Vector2(this.animatedTransforms[i].anchoredPosition.x, this.endHeight);
			}
		}
	}

	// Token: 0x06000907 RID: 2311 RVA: 0x0005AE99 File Offset: 0x00059099
	private void UpdatePos(RectTransform rt, float newHeight)
	{
		if (this.horizontalInstead)
		{
			rt.anchoredPosition = new Vector2(newHeight, rt.anchoredPosition.y);
			return;
		}
		rt.anchoredPosition = new Vector2(rt.anchoredPosition.x, newHeight);
	}

	// Token: 0x06000908 RID: 2312 RVA: 0x0005AED4 File Offset: 0x000590D4
	private void Update()
	{
		float num = this.horizontalInstead ? this.animatedTransforms[0].anchoredPosition.x : this.animatedTransforms[0].anchoredPosition.y;
		if (this.reverse)
		{
			if (this.animatingIn && (num <= this.originalHeights[0] || this.timeSinceAnimateIn > 0f))
			{
				this.timeSinceAnimateIn -= Time.deltaTime;
				float t = this.animate01.Evaluate(this.timeSinceAnimateIn);
				for (int i = 0; i < this.animatedTransforms.Length; i++)
				{
					float newHeight = Mathf.LerpUnclamped(this.startHeight, this.originalHeights[i], t);
					this.UpdatePos(this.animatedTransforms[i], newHeight);
				}
				return;
			}
			if (!this.animatingIn && (num <= this.endHeight || this.timeSinceAnimateOut > 0f))
			{
				this.timeSinceAnimateOut -= Time.deltaTime;
				float t2 = this.animate01.Evaluate(this.timeSinceAnimateOut);
				for (int j = 0; j < this.animatedTransforms.Length; j++)
				{
					float newHeight2 = Mathf.LerpUnclamped(this.originalHeights[j], this.endHeight, t2);
					this.UpdatePos(this.animatedTransforms[j], newHeight2);
				}
				return;
			}
		}
		else
		{
			if (this.animatingIn && (num > this.originalHeights[0] || this.timeSinceAnimateIn < this.animate01.Duration()))
			{
				this.timeSinceAnimateIn += Time.deltaTime;
				float t3 = this.animate01.Evaluate(this.timeSinceAnimateIn);
				for (int k = 0; k < this.animatedTransforms.Length; k++)
				{
					float newHeight3 = Mathf.LerpUnclamped(this.startHeight, this.originalHeights[k], t3);
					this.UpdatePos(this.animatedTransforms[k], newHeight3);
				}
				return;
			}
			if (!this.animatingIn && (num > this.endHeight || this.timeSinceAnimateOut < this.animate01.Duration()))
			{
				this.timeSinceAnimateOut += Time.deltaTime;
				float t4 = this.animate01.Evaluate(this.timeSinceAnimateOut);
				for (int l = 0; l < this.animatedTransforms.Length; l++)
				{
					float newHeight4 = Mathf.LerpUnclamped(this.originalHeights[l], this.endHeight, t4);
					this.UpdatePos(this.animatedTransforms[l], newHeight4);
				}
			}
		}
	}

	// Token: 0x04000B46 RID: 2886
	public RectTransform[] animatedTransforms;

	// Token: 0x04000B47 RID: 2887
	public float startHeight = 1000f;

	// Token: 0x04000B48 RID: 2888
	public float endHeight = -1000f;

	// Token: 0x04000B49 RID: 2889
	public AnimationCurve animate01 = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x04000B4A RID: 2890
	public bool horizontalInstead;

	// Token: 0x04000B4B RID: 2891
	public float delay;

	// Token: 0x04000B4C RID: 2892
	private float[] originalHeights;

	// Token: 0x04000B4D RID: 2893
	public bool autoCallAnimateInOnStart;

	// Token: 0x04000B4E RID: 2894
	private bool animatingIn = true;

	// Token: 0x04000B4F RID: 2895
	private bool reverse;

	// Token: 0x04000B50 RID: 2896
	private float timeSinceAnimateIn;

	// Token: 0x04000B51 RID: 2897
	private float timeSinceAnimateOut;
}
