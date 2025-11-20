using System;
using BoplFixedMath;

// Token: 0x0200013D RID: 317
public class AnimateRotation : MonoUpdatable
{
	// Token: 0x06000B11 RID: 2833 RVA: 0x0006A108 File Offset: 0x00068308
	public override void Init()
	{
	}

	// Token: 0x06000B12 RID: 2834 RVA: 0x0006A10A File Offset: 0x0006830A
	private void Update()
	{
	}

	// Token: 0x06000B13 RID: 2835 RVA: 0x0006A10C File Offset: 0x0006830C
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.body = base.GetComponent<BoplBody>();
	}

	// Token: 0x06000B14 RID: 2836 RVA: 0x0006A120 File Offset: 0x00068320
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.cTime += simDeltaTime * GameTime.PlayerTimeScale;
		Fix rotation = this.Rotation.Evaluate(this.cTime) * this.multiplier;
		this.body.rotation = rotation;
	}

	// Token: 0x04000DCF RID: 3535
	public AnimationCurveFixed Rotation;

	// Token: 0x04000DD0 RID: 3536
	public Fix multiplier = Fix.One;

	// Token: 0x04000DD1 RID: 3537
	private BoplBody body;

	// Token: 0x04000DD2 RID: 3538
	private Fix cTime = Fix.Zero;
}
