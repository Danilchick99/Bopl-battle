using System;

// Token: 0x0200002F RID: 47
[Serializable]
public struct Animation
{
	// Token: 0x06000152 RID: 338 RVA: 0x0000EEC7 File Offset: 0x0000D0C7
	public Animation(string name, SpriteFrame[] animation)
	{
		this.name = name;
		this.animation = animation;
	}

	// Token: 0x04000219 RID: 537
	public string name;

	// Token: 0x0400021A RID: 538
	public SpriteFrame[] animation;
}
