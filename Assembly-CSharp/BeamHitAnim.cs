using System;
using UnityEngine;

// Token: 0x02000009 RID: 9
public class BeamHitAnim : MonoBehaviour
{
	// Token: 0x06000037 RID: 55 RVA: 0x00004C97 File Offset: 0x00002E97
	public void SetFrame(int age)
	{
		this.white.currentFrame = age;
		this.yellow.currentFrame = age;
		this.orange.currentFrame = age;
		this.red.currentFrame = age;
	}

	// Token: 0x06000038 RID: 56 RVA: 0x00004CCC File Offset: 0x00002ECC
	public void SetColors(DetPhysics.BeamColors colors)
	{
		this.white.spriteRen.color = colors.white;
		this.yellow.spriteRen.color = colors.yellow;
		this.orange.spriteRen.color = colors.orange;
		this.red.spriteRen.color = colors.red;
		if ((double)colors.white.r < 0.5 && (double)colors.white.g < 0.5 && (double)colors.white.b < 0.5)
		{
			this.white.spriteRen.sortingOrder = 10;
			return;
		}
		this.white.spriteRen.sortingOrder = 4;
	}

	// Token: 0x0400006F RID: 111
	public SimpleSpriteAnimator white;

	// Token: 0x04000070 RID: 112
	public SimpleSpriteAnimator yellow;

	// Token: 0x04000071 RID: 113
	public SimpleSpriteAnimator orange;

	// Token: 0x04000072 RID: 114
	public SimpleSpriteAnimator red;
}
