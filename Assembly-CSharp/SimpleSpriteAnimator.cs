using System;
using UnityEngine;

// Token: 0x02000168 RID: 360
public class SimpleSpriteAnimator : MonoBehaviour
{
	// Token: 0x06000C54 RID: 3156 RVA: 0x000741EA File Offset: 0x000723EA
	private void Awake()
	{
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.currentAnimation = this.animData.GetAnimation(this.animationToPlay);
	}

	// Token: 0x06000C55 RID: 3157 RVA: 0x0007420F File Offset: 0x0007240F
	public void SetAnimation(SpriteFrame[] newAnim)
	{
		this.currentAnimation = newAnim;
	}

	// Token: 0x06000C56 RID: 3158 RVA: 0x00074218 File Offset: 0x00072418
	private void Update()
	{
		if (this.autoPlay)
		{
			this.timePassed += Time.deltaTime;
			float num = (float)GameTime.FixedTimeStep;
			while (this.timePassed > num)
			{
				this.currentFrame++;
				this.timePassed -= num;
			}
		}
		int num2 = 0;
		for (int i = 0; i < this.currentAnimation.Length; i++)
		{
			num2 += this.currentAnimation[i].frameDuration;
		}
		int num3 = this.currentFrame % num2;
		int num4 = 0;
		for (int j = 0; j < this.currentAnimation.Length; j++)
		{
			num4 += this.currentAnimation[j].frameDuration;
			if (num4 > num3)
			{
				num4 = j;
				break;
			}
		}
		this.spriteRen.sprite = this.currentAnimation[num4].sprite;
	}

	// Token: 0x04000ECB RID: 3787
	[NonSerialized]
	public int currentFrame;

	// Token: 0x04000ECC RID: 3788
	[NonSerialized]
	public SpriteRenderer spriteRen;

	// Token: 0x04000ECD RID: 3789
	public AnimationData animData;

	// Token: 0x04000ECE RID: 3790
	public string animationToPlay;

	// Token: 0x04000ECF RID: 3791
	private SpriteFrame[] currentAnimation;

	// Token: 0x04000ED0 RID: 3792
	public bool autoPlay;

	// Token: 0x04000ED1 RID: 3793
	private float timePassed;
}
