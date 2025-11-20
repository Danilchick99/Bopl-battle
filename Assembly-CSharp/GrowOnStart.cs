using System;
using BoplFixedMath;

// Token: 0x02000013 RID: 19
public class GrowOnStart : MonoUpdatable
{
	// Token: 0x0600007C RID: 124 RVA: 0x00007E98 File Offset: 0x00006098
	private void Awake()
	{
		this.physCollider = base.GetComponent<IPhysicsCollider>();
		Updater.RegisterUpdatable(this);
	}

	// Token: 0x0600007D RID: 125 RVA: 0x00007EAC File Offset: 0x000060AC
	public override void Init()
	{
		this.physCollider.Scale = this.scaleUp;
		StickyRoundedRectangle component = base.GetComponent<StickyRoundedRectangle>();
		if (component != null)
		{
			component.baseScaleForPlatform = this.scaleUp;
		}
		Updater.DestroyFix(this);
	}

	// Token: 0x0600007E RID: 126 RVA: 0x00007EEC File Offset: 0x000060EC
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x0600007F RID: 127 RVA: 0x00007EEE File Offset: 0x000060EE
	private void OnDrawGizmosSelected()
	{
	}

	// Token: 0x040000EF RID: 239
	public Fix scaleUp = Fix.One;

	// Token: 0x040000F0 RID: 240
	private IPhysicsCollider physCollider;
}
