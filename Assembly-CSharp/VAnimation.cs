using System;

// Token: 0x02000032 RID: 50
[Serializable]
public struct VAnimation
{
	// Token: 0x06000155 RID: 341 RVA: 0x0000EEF7 File Offset: 0x0000D0F7
	public VAnimation(string name, VelocityFrame[] animation)
	{
		this.name = name;
		this.animation = animation;
	}

	// Token: 0x0400021F RID: 543
	public string name;

	// Token: 0x04000220 RID: 544
	public VelocityFrame[] animation;
}
