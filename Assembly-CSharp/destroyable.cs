using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000141 RID: 321
public class destroyable : MonoUpdatable, ICollisionCallback
{
	// Token: 0x06000B2B RID: 2859 RVA: 0x0006ACC1 File Offset: 0x00068EC1
	public void OnCollide(CollisionInformation collision)
	{
		if (collision.layer == LayerMask.NameToLayer("Explosion") || collision.layer == LayerMask.NameToLayer("Projectile"))
		{
			Updater.DestroyFix(base.gameObject);
		}
	}

	// Token: 0x06000B2C RID: 2860 RVA: 0x0006ACF2 File Offset: 0x00068EF2
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.physCol = base.GetComponent<IPhysicsCollider>();
		this.physCol.RegisterCollisionCallback(this);
	}

	// Token: 0x06000B2D RID: 2861 RVA: 0x0006AD12 File Offset: 0x00068F12
	public override void Init()
	{
	}

	// Token: 0x06000B2E RID: 2862 RVA: 0x0006AD14 File Offset: 0x00068F14
	public override bool IsEnabled()
	{
		return false;
	}

	// Token: 0x06000B2F RID: 2863 RVA: 0x0006AD17 File Offset: 0x00068F17
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x04000DF7 RID: 3575
	private IPhysicsCollider physCol;
}
