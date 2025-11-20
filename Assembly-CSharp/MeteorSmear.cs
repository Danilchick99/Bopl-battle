using System;
using BoplFixedMath;

// Token: 0x020000B3 RID: 179
public class MeteorSmear : MonoUpdatable
{
	// Token: 0x0600068B RID: 1675 RVA: 0x00045C61 File Offset: 0x00043E61
	public override void Init()
	{
	}

	// Token: 0x0600068C RID: 1676 RVA: 0x00045C63 File Offset: 0x00043E63
	public override void UpdateSim(Fix SimDeltaTime)
	{
		this.ticksPassed++;
		if (this.ticksPassed >= this.LifespanTicks)
		{
			Updater.DestroyFix(base.gameObject);
		}
	}

	// Token: 0x0600068D RID: 1677 RVA: 0x00045C8C File Offset: 0x00043E8C
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
	}

	// Token: 0x04000853 RID: 2131
	public int LifespanTicks = 2;

	// Token: 0x04000854 RID: 2132
	private int ticksPassed;

	// Token: 0x04000855 RID: 2133
	private int playerId;
}
