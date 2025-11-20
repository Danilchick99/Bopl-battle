using System;

// Token: 0x02000031 RID: 49
[Serializable]
public struct Animation2D
{
	// Token: 0x06000154 RID: 340 RVA: 0x0000EEE7 File Offset: 0x0000D0E7
	public Animation2D(string name, Animation2DFrame[] animation2D)
	{
		this.animation2D = animation2D;
		this.name = name;
	}

	// Token: 0x0400021D RID: 541
	public Animation2DFrame[] animation2D;

	// Token: 0x0400021E RID: 542
	public string name;
}
