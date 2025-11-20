using System;
using BoplFixedMath;

// Token: 0x02000138 RID: 312
public class UnstableProjectile : MonoUpdatable
{
	// Token: 0x06000AF7 RID: 2807 RVA: 0x000693AA File Offset: 0x000675AA
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.body = base.GetComponent<BoplBody>();
	}

	// Token: 0x06000AF8 RID: 2808 RVA: 0x000693BE File Offset: 0x000675BE
	public override void Init()
	{
		this.currentOffset = Vec2.zero;
	}

	// Token: 0x06000AF9 RID: 2809 RVA: 0x000693CC File Offset: 0x000675CC
	public override void UpdateSim(Fix SimDeltaTime)
	{
		this.frame++;
		if (this.frame % this.vibrationFreq != 0)
		{
			return;
		}
		this.body.position -= this.currentOffset;
		Vec2 u = this.vibrationAmplitude * Updater.RandomUnitVector();
		this.body.position += u;
		this.currentOffset = u;
	}

	// Token: 0x04000DAC RID: 3500
	public Fix vibrationAmplitude = Fix.One;

	// Token: 0x04000DAD RID: 3501
	public int vibrationFreq = 1;

	// Token: 0x04000DAE RID: 3502
	private BoplBody body;

	// Token: 0x04000DAF RID: 3503
	private Vec2 currentOffset;

	// Token: 0x04000DB0 RID: 3504
	private int frame;
}
