using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000A5 RID: 165
[RequireComponent(typeof(Item))]
public class Grenade : MonoUpdatable
{
	// Token: 0x17000070 RID: 112
	// (get) Token: 0x06000631 RID: 1585 RVA: 0x00044308 File Offset: 0x00042508
	// (set) Token: 0x06000632 RID: 1586 RVA: 0x00044310 File Offset: 0x00042510
	public bool DetonatesOnOwner { get; set; }

	// Token: 0x06000633 RID: 1587 RVA: 0x00044319 File Offset: 0x00042519
	public void Initialize(ThrowItem2 mu)
	{
		this.thrower = mu;
	}

	// Token: 0x06000634 RID: 1588 RVA: 0x00044322 File Offset: 0x00042522
	public override void Init()
	{
		if (this.timedExplosion)
		{
			this.selfDestructDelay = this.detonationTime;
		}
	}

	// Token: 0x06000635 RID: 1589 RVA: 0x00044338 File Offset: 0x00042538
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.body = base.GetComponent<BoplBody>();
		this.item = base.GetComponent<Item>();
		this.detonation = base.GetComponent<IGrenadeDetonation>();
	}

	// Token: 0x06000636 RID: 1590 RVA: 0x00044364 File Offset: 0x00042564
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (!this.hasBeenThrown && (this.thrower == null || !this.thrower.gameObject.activeSelf))
		{
			this.hasBeenThrown = true;
			this.hurtOwnerDelay = Fix.One;
			base.GetComponent<DPhysicsCircle>().ManualInit();
		}
		if (this.hasBeenThrown && this.hurtOwnerDelay > 0L)
		{
			this.hurtOwnerDelay -= simDeltaTime * GameTime.PlayerTimeScale;
			if (this.hurtOwnerDelay <= 0L)
			{
				this.DetonatesOnOwner = true;
			}
		}
		if (this.selfDestructDelay > 0L)
		{
			this.selfDestructDelay -= simDeltaTime * GameTime.PlayerTimeScale;
			if (this.selfDestructDelay <= 0L)
			{
				this.Detonate();
			}
		}
	}

	// Token: 0x06000637 RID: 1591 RVA: 0x0004443F File Offset: 0x0004263F
	public void DelayedEnableHurtOwner(Fix secondsDelay)
	{
		this.hurtOwnerDelay = secondsDelay;
	}

	// Token: 0x06000638 RID: 1592 RVA: 0x00044448 File Offset: 0x00042648
	private void OnDrawGizmos()
	{
		if (this.DetonatesOnOwner)
		{
			DPhysicsCircle component = base.GetComponent<DPhysicsCircle>();
			if (component)
			{
				Gizmos.DrawWireSphere(base.transform.position, (float)component.radius * 5f);
			}
		}
	}

	// Token: 0x06000639 RID: 1593 RVA: 0x0004448E File Offset: 0x0004268E
	public void Detonate()
	{
		this.detonation.Detonate();
	}

	// Token: 0x040007E7 RID: 2023
	[NonSerialized]
	public BoplBody body;

	// Token: 0x040007E8 RID: 2024
	private Item item;

	// Token: 0x040007EA RID: 2026
	public bool timedExplosion;

	// Token: 0x040007EB RID: 2027
	public Fix detonationTime;

	// Token: 0x040007EC RID: 2028
	private IGrenadeDetonation detonation;

	// Token: 0x040007ED RID: 2029
	[HideInInspector]
	public ThrowItem2 thrower;

	// Token: 0x040007EE RID: 2030
	public bool hasBeenThrown = true;

	// Token: 0x040007EF RID: 2031
	private Fix hurtOwnerDelay = -Fix.One;

	// Token: 0x040007F0 RID: 2032
	[HideInInspector]
	public Fix selfDestructDelay = -Fix.One;
}
