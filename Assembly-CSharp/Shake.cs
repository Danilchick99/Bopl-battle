using System;
using BoplFixedMath;

// Token: 0x02000166 RID: 358
public class Shake : MonoUpdatable
{
	// Token: 0x06000C4E RID: 3150 RVA: 0x00074129 File Offset: 0x00072329
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x06000C4F RID: 3151 RVA: 0x0007413D File Offset: 0x0007233D
	public override void Init()
	{
	}

	// Token: 0x06000C50 RID: 3152 RVA: 0x00074140 File Offset: 0x00072340
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (GameTime.IsTimeStopped())
		{
			return;
		}
		Vec2 u = Updater.RandomInsideUnitCircle() * this.strength;
		this.fixTrans.position -= this.prevShake;
		this.fixTrans.position += u;
		this.prevShake = u;
	}

	// Token: 0x04000EC7 RID: 3783
	private FixTransform fixTrans;

	// Token: 0x04000EC8 RID: 3784
	public Fix strength = Fix.One;

	// Token: 0x04000EC9 RID: 3785
	private Vec2 prevShake;
}
