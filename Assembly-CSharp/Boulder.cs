using System;
using BoplFixedMath;

// Token: 0x0200000B RID: 11
public class Boulder : MonoUpdatable
{
	// Token: 0x06000040 RID: 64 RVA: 0x00004F14 File Offset: 0x00003114
	public override void Init()
	{
	}

	// Token: 0x06000041 RID: 65 RVA: 0x00004F16 File Offset: 0x00003116
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (!this.isDropped && this.shouldDrop && this.hitbox.initHasBeenCalled)
		{
			this.Drop();
			this.isDropped = true;
		}
		this.shouldDrop = true;
	}

	// Token: 0x06000042 RID: 66 RVA: 0x00004F49 File Offset: 0x00003149
	public void Hold()
	{
		this.shouldDrop = false;
	}

	// Token: 0x06000043 RID: 67 RVA: 0x00004F52 File Offset: 0x00003152
	public bool HasBeenDropped()
	{
		return this.isDropped;
	}

	// Token: 0x06000044 RID: 68 RVA: 0x00004F5C File Offset: 0x0000315C
	public void Drop()
	{
		if (this.hitbox == null || this.hitbox.IsDestroyed || !this.hitbox.initHasBeenCalled)
		{
			return;
		}
		this.hitbox.SetGravityScale(Fix.One);
		this.hitbox.SetBounciness(this.bouncinessWhenDropped01);
	}

	// Token: 0x06000045 RID: 69 RVA: 0x00004FB3 File Offset: 0x000031B3
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.shouldDrop = false;
		this.body = base.GetComponent<BoplBody>();
	}

	// Token: 0x0400007D RID: 125
	public Fix bouncinessWhenDropped01 = Fix.One;

	// Token: 0x0400007E RID: 126
	private bool isDropped;

	// Token: 0x0400007F RID: 127
	private bool shouldDrop;

	// Token: 0x04000080 RID: 128
	public DPhysicsRoundedRect hitbox;

	// Token: 0x04000081 RID: 129
	[NonSerialized]
	public BoplBody body;
}
