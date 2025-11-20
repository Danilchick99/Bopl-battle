using System;
using BoplFixedMath;

// Token: 0x02000148 RID: 328
public class Gravity : MonoUpdatable
{
	// Token: 0x06000B88 RID: 2952 RVA: 0x0006C83F File Offset: 0x0006AA3F
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.body = base.GetComponent<PlayerBody>();
	}

	// Token: 0x06000B89 RID: 2953 RVA: 0x0006C853 File Offset: 0x0006AA53
	public override void Init()
	{
	}

	// Token: 0x06000B8A RID: 2954 RVA: 0x0006C858 File Offset: 0x0006AA58
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (this.body.selfImposedVelocity.y > -this.maxFallSpeed)
		{
			this.body.selfImposedVelocity = new Vec2(this.body.selfImposedVelocity.x, this.body.selfImposedVelocity.y - this.accel * this.modifier);
		}
		if (this.body.selfImposedVelocity.y < -this.maxFallSpeed)
		{
			this.body.selfImposedVelocity = new Vec2(this.body.selfImposedVelocity.x, -this.maxFallSpeed);
		}
	}

	// Token: 0x04000E12 RID: 3602
	public Fix accel;

	// Token: 0x04000E13 RID: 3603
	public Fix maxFallSpeed;

	// Token: 0x04000E14 RID: 3604
	public Fix modifier = Fix.One;

	// Token: 0x04000E15 RID: 3605
	private PlayerBody body;
}
