using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000174 RID: 372
public class TutorialTargetDummy : MonoUpdatable, ICollisionCallback
{
	// Token: 0x06000CA0 RID: 3232 RVA: 0x000763E7 File Offset: 0x000745E7
	private void Awake()
	{
		this.hitbox = base.GetComponent<DPhysicsBox>();
		Updater.RegisterUpdatable(this);
		this.hitbox.RegisterCollisionCallback(this);
	}

	// Token: 0x06000CA1 RID: 3233 RVA: 0x00076407 File Offset: 0x00074607
	public override void Init()
	{
	}

	// Token: 0x06000CA2 RID: 3234 RVA: 0x0007640C File Offset: 0x0007460C
	public void OnCollide(CollisionInformation collision)
	{
		if (collision.layer == LayerMask.NameToLayer("wall") || this.hasReversed)
		{
			return;
		}
		if ((this.layerMask.value & 1 << collision.layer) != 0)
		{
			if (this.animateGround == null)
			{
				return;
			}
			this.animateGround.Reverse();
			this.hasReversed = true;
			if (this.unlockGrenadeOnDeath)
			{
				TutorialGameHandler.SpawnGrenadePickup();
			}
			if (this.unlockDashOnDeath)
			{
				TutorialGameHandler.SpawnDashPickup();
			}
		}
	}

	// Token: 0x06000CA3 RID: 3235 RVA: 0x00076488 File Offset: 0x00074688
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x04000F38 RID: 3896
	private DPhysicsBox hitbox;

	// Token: 0x04000F39 RID: 3897
	public AnimateGround animateGround;

	// Token: 0x04000F3A RID: 3898
	private bool hasReversed;

	// Token: 0x04000F3B RID: 3899
	public LayerMask layerMask;

	// Token: 0x04000F3C RID: 3900
	public bool unlockGrenadeOnDeath;

	// Token: 0x04000F3D RID: 3901
	public bool unlockDashOnDeath;
}
