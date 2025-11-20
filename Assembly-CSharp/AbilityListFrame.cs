using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000EE RID: 238
public class AbilityListFrame : MonoBehaviour
{
	// Token: 0x060008CC RID: 2252 RVA: 0x000591FE File Offset: 0x000573FE
	public void AnimateUpArrow()
	{
		this.timeSinceAnimateUp = 0.0;
	}

	// Token: 0x060008CD RID: 2253 RVA: 0x0005920F File Offset: 0x0005740F
	public void AnimateDownArrow()
	{
		this.timeSinceAnimateDown = 0.0;
	}

	// Token: 0x060008CE RID: 2254 RVA: 0x00059220 File Offset: 0x00057420
	private void Awake()
	{
		this.originalPosUp = this.ArrowUp.rectTransform.anchoredPosition;
		this.originalPosDown = this.ArrowDown.rectTransform.anchoredPosition;
	}

	// Token: 0x060008CF RID: 2255 RVA: 0x00059250 File Offset: 0x00057450
	private void Update()
	{
		this.timeSinceAnimateUp += (double)Time.deltaTime;
		this.timeSinceAnimateDown += (double)Time.deltaTime;
		this.ArrowUp.rectTransform.anchoredPosition = this.originalPosUp + Vector2.left * this.animation.Evaluate((float)this.timeSinceAnimateUp);
		this.ArrowDown.rectTransform.anchoredPosition = this.originalPosDown + Vector2.right * this.animation.Evaluate((float)this.timeSinceAnimateDown);
	}

	// Token: 0x04000B00 RID: 2816
	public Image ArrowUp;

	// Token: 0x04000B01 RID: 2817
	public Image ArrowDown;

	// Token: 0x04000B02 RID: 2818
	public AnimationCurve animation;

	// Token: 0x04000B03 RID: 2819
	private Vector2 originalPosUp;

	// Token: 0x04000B04 RID: 2820
	private Vector2 originalPosDown;

	// Token: 0x04000B05 RID: 2821
	private double timeSinceAnimateUp = 1.7014117331926443E+38;

	// Token: 0x04000B06 RID: 2822
	private double timeSinceAnimateDown = 1.7014117331926443E+38;
}
