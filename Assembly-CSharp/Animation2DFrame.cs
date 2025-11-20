using System;

// Token: 0x02000030 RID: 48
[Serializable]
public struct Animation2DFrame
{
	// Token: 0x06000153 RID: 339 RVA: 0x0000EED7 File Offset: 0x0000D0D7
	public Animation2DFrame(string name, SpriteFrame[] animation, int frameDuration)
	{
		this.animation = animation;
		this.frameDuration = frameDuration;
	}

	// Token: 0x0400021B RID: 539
	public SpriteFrame[] animation;

	// Token: 0x0400021C RID: 540
	public int frameDuration;
}
