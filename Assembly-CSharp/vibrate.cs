using System;
using BoplFixedMath;

// Token: 0x02000160 RID: 352
public class vibrate : MonoUpdatable
{
	// Token: 0x06000C22 RID: 3106 RVA: 0x0006F1D1 File Offset: 0x0006D3D1
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.idHolder = base.GetComponent<IPlayerIdHolder>();
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x06000C23 RID: 3107 RVA: 0x0006F1F1 File Offset: 0x0006D3F1
	public override void Init()
	{
		this.startPos = this.fixTrans.position;
	}

	// Token: 0x06000C24 RID: 3108 RVA: 0x0006F204 File Offset: 0x0006D404
	public override void UpdateSim(Fix SimDeltaTime)
	{
		this.cTime += GameTime.FixedDeltaTime(this.idHolder, SimDeltaTime);
		Vec2 u = new Vec2(Fix.Zero, this.amplitude * Fix.Sin(this.Speed * this.cTime));
		this.fixTrans.position = this.startPos + u;
	}

	// Token: 0x04000E86 RID: 3718
	public Fix Speed;

	// Token: 0x04000E87 RID: 3719
	public Fix amplitude;

	// Token: 0x04000E88 RID: 3720
	private Vec2 startPos;

	// Token: 0x04000E89 RID: 3721
	private IPlayerIdHolder idHolder;

	// Token: 0x04000E8A RID: 3722
	private FixTransform fixTrans;

	// Token: 0x04000E8B RID: 3723
	private Fix cTime = Fix.Zero;
}
