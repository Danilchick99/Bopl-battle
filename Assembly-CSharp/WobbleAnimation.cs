using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000164 RID: 356
public class WobbleAnimation : MonoBehaviour
{
	// Token: 0x06000C47 RID: 3143 RVA: 0x00073F3E File Offset: 0x0007213E
	private void Awake()
	{
		this.idleImage.enabled = true;
		this.wobbleImage.enabled = false;
	}

	// Token: 0x06000C48 RID: 3144 RVA: 0x00073F58 File Offset: 0x00072158
	public void PlayWobbleAnimation()
	{
		if (!this.inIdle && this.timeSinceAnimSwap / this.wobble_timePerFrame < (float)this.tallSpriteIndex)
		{
			this.tallSpriteProgress = 0f;
		}
		this.timeSinceAnimSwap = 0f;
		this.inIdle = false;
	}

	// Token: 0x06000C49 RID: 3145 RVA: 0x00073F98 File Offset: 0x00072198
	private void Update()
	{
		Sprite[] array = this.inIdle ? this.idleAnimation : this.wobbleAnimation;
		float num = this.inIdle ? this.idle_timePerFrame : this.wobble_timePerFrame;
		float num2 = this.timeSinceAnimSwap / num;
		if (num2 > (float)array.Length)
		{
			this.inIdle = true;
			float num3 = num2 % (float)array.Length;
			this.timeSinceAnimSwap = num3 * num;
		}
		array = (this.inIdle ? this.idleAnimation : this.wobbleAnimation);
		Image image = this.inIdle ? this.idleImage : this.wobbleImage;
		num2 = this.timeSinceAnimSwap / num;
		int num4 = (int)num2;
		if (this.tallSpriteProgress < this.tallSpriteDuration)
		{
			image.sprite = array[this.tallSpriteIndex];
		}
		else
		{
			image.sprite = array[num4];
		}
		image.enabled = true;
		if (this.inIdle)
		{
			this.wobbleImage.enabled = false;
		}
		else
		{
			this.idleImage.enabled = false;
		}
		this.timeSinceAnimSwap += Time.deltaTime;
		this.tallSpriteProgress += Time.deltaTime;
	}

	// Token: 0x04000EBA RID: 3770
	public Image idleImage;

	// Token: 0x04000EBB RID: 3771
	public Image wobbleImage;

	// Token: 0x04000EBC RID: 3772
	private bool inIdle = true;

	// Token: 0x04000EBD RID: 3773
	public Sprite[] idleAnimation;

	// Token: 0x04000EBE RID: 3774
	public float idle_timePerFrame = 0.16f;

	// Token: 0x04000EBF RID: 3775
	public Sprite[] wobbleAnimation;

	// Token: 0x04000EC0 RID: 3776
	public float wobble_timePerFrame = 0.16f;

	// Token: 0x04000EC1 RID: 3777
	public int tallSpriteIndex = 2;

	// Token: 0x04000EC2 RID: 3778
	private float tallSpriteProgress;

	// Token: 0x04000EC3 RID: 3779
	public float tallSpriteDuration = 0.3f;

	// Token: 0x04000EC4 RID: 3780
	private float timeSinceAnimSwap;
}
