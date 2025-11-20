using System;
using UnityEngine;

// Token: 0x020000F8 RID: 248
public class AnimateTransformUI : MonoBehaviour
{
	// Token: 0x06000915 RID: 2325 RVA: 0x0005B55D File Offset: 0x0005975D
	private void Start()
	{
		if (this.callOnStart)
		{
			this.Animate();
		}
	}

	// Token: 0x06000916 RID: 2326 RVA: 0x0005B56D File Offset: 0x0005976D
	private void Awake()
	{
		if (this.targets == null)
		{
			this.targets = new RectTransform[]
			{
				base.GetComponent<RectTransform>()
			};
		}
	}

	// Token: 0x06000917 RID: 2327 RVA: 0x0005B58C File Offset: 0x0005978C
	public void Animate()
	{
		this.progress = 0f;
		base.enabled = true;
	}

	// Token: 0x06000918 RID: 2328 RVA: 0x0005B5A0 File Offset: 0x000597A0
	public void SetToFinalState()
	{
		this.progress = this.scaleAnim.Duration();
		this.Update();
	}

	// Token: 0x06000919 RID: 2329 RVA: 0x0005B5BC File Offset: 0x000597BC
	private void Update()
	{
		this.progress += Time.deltaTime;
		float num = this.scaleAnim.Evaluate(this.progress * this.speed);
		float z = this.rotationAnimDEGREES.Evaluate(this.progress * this.speed);
		for (int i = 0; i < this.targets.Length; i++)
		{
			Vector3 localScale = this.targets[i].localScale;
			localScale.x = num;
			localScale.y = num;
			this.targets[i].localScale = localScale;
			Vector3 localEulerAngles = this.targets[i].localEulerAngles;
			localEulerAngles.z = z;
			this.targets[i].localEulerAngles = localEulerAngles;
		}
		if (this.progress > this.scaleAnim.Duration() && this.progress > this.rotationAnimDEGREES.Duration())
		{
			base.enabled = false;
		}
	}

	// Token: 0x04000B5B RID: 2907
	public float speed = 1f;

	// Token: 0x04000B5C RID: 2908
	public AnimationCurve scaleAnim;

	// Token: 0x04000B5D RID: 2909
	public AnimationCurve rotationAnimDEGREES;

	// Token: 0x04000B5E RID: 2910
	private float progress;

	// Token: 0x04000B5F RID: 2911
	public RectTransform[] targets;

	// Token: 0x04000B60 RID: 2912
	public bool callOnStart;
}
