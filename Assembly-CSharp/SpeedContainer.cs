using System;
using BoplFixedMath;

// Token: 0x02000035 RID: 53
public class SpeedContainer
{
	// Token: 0x06000162 RID: 354 RVA: 0x0000F1C6 File Offset: 0x0000D3C6
	public void UpdateWithBody(PlayerBody body)
	{
		this.velocity = body.selfImposedVelocity;
		this.rotation = body.rotation;
	}

	// Token: 0x06000163 RID: 355 RVA: 0x0000F1E0 File Offset: 0x0000D3E0
	public SpeedContainer(Vec2 velocity, Fix rotation)
	{
		this.rotation = rotation;
		this.velocity = velocity;
	}

	// Token: 0x06000164 RID: 356 RVA: 0x0000F1F6 File Offset: 0x0000D3F6
	public SpeedContainer()
	{
	}

	// Token: 0x0400022D RID: 557
	public Vec2 velocity;

	// Token: 0x0400022E RID: 558
	public Fix rotation;
}
