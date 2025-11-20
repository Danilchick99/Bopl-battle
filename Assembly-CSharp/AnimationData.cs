using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000033 RID: 51
[CreateAssetMenu(fileName = "Data", menuName = "2DAnimation/AnimationData", order = 1)]
public class AnimationData : ScriptableObject
{
	// Token: 0x06000156 RID: 342 RVA: 0x0000EF08 File Offset: 0x0000D108
	private void OnEnable()
	{
		if (this.animations != null && this.animations.Length != 0)
		{
			for (int i = 0; i < this.animations.Length; i++)
			{
				this.spriteFrames.Add(this.animations[i].name, this.animations[i].animation);
			}
		}
		if (this.velocityAnimations != null && this.velocityAnimations.Length != 0)
		{
			for (int j = 0; j < this.velocityAnimations.Length; j++)
			{
				this.velocityFrames.Add(this.velocityAnimations[j].name, this.velocityAnimations[j].animation);
			}
		}
		if (this.animation2Ds != null && this.animation2Ds.Length != 0)
		{
			for (int k = 0; k < this.animation2Ds.Length; k++)
			{
				this.animation2DFrames.Add(this.animation2Ds[k].name, this.animation2Ds[k].animation2D);
			}
		}
	}

	// Token: 0x06000157 RID: 343 RVA: 0x0000F008 File Offset: 0x0000D208
	public SpriteFrame[] GetAnimation(string animationName)
	{
		SpriteFrame[] result;
		if (this.spriteFrames.TryGetValue(animationName, out result))
		{
			return result;
		}
		throw new Exception("animation '" + animationName + " is not specified");
	}

	// Token: 0x06000158 RID: 344 RVA: 0x0000F03C File Offset: 0x0000D23C
	public VelocityFrame[] GetVelocityMap(string animationName)
	{
		VelocityFrame[] result;
		if (this.velocityFrames.TryGetValue(animationName, out result))
		{
			return result;
		}
		throw new Exception("Velocity animation '" + animationName + "' is not specified");
	}

	// Token: 0x06000159 RID: 345 RVA: 0x0000F070 File Offset: 0x0000D270
	public Animation2DFrame[] Get2DAnimation(string animationName)
	{
		Animation2DFrame[] result;
		if (this.animation2DFrames.TryGetValue(animationName, out result))
		{
			return result;
		}
		throw new Exception("2danimation '" + animationName + " is not specified");
	}

	// Token: 0x04000221 RID: 545
	public int defaultFrameDuration;

	// Token: 0x04000222 RID: 546
	public global::Animation[] animations;

	// Token: 0x04000223 RID: 547
	public VAnimation[] velocityAnimations;

	// Token: 0x04000224 RID: 548
	public Animation2D[] animation2Ds;

	// Token: 0x04000225 RID: 549
	private Dictionary<string, SpriteFrame[]> spriteFrames = new Dictionary<string, SpriteFrame[]>();

	// Token: 0x04000226 RID: 550
	private Dictionary<string, VelocityFrame[]> velocityFrames = new Dictionary<string, VelocityFrame[]>();

	// Token: 0x04000227 RID: 551
	private Dictionary<string, Animation2DFrame[]> animation2DFrames = new Dictionary<string, Animation2DFrame[]>();
}
