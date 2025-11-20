using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000169 RID: 361
[RequireComponent(typeof(Item))]
public class SmokeGrenadeExplode2 : MonoUpdatable, IGrenadeDetonation, ICollisionCallback
{
	// Token: 0x06000C58 RID: 3160 RVA: 0x00074304 File Offset: 0x00072504
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.grenade = base.GetComponent<Grenade>();
		this.idHolder = base.GetComponent<Item>();
		this.hitbox = base.GetComponent<DPhysicsCircle>();
		this.hitbox.RegisterCollisionCallback(this);
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x06000C59 RID: 3161 RVA: 0x00074354 File Offset: 0x00072554
	public void Detonate(Vec2 offset, bool isDuplicatedClone)
	{
		Fix rotation = Updater.RandomFix(Fix.Zero, Fix.PiTimes2);
		Vec2 pos = this.fixTrans.position + offset;
		FlammableSmoke flammableSmoke = FixTransform.InstantiateFixed<FlammableSmoke>(this.Smoke, pos, rotation);
		flammableSmoke.GetComponent<DPhysicsCircle>().Scale = this.hitbox.Scale;
		flammableSmoke.SetPlayerOwnerId(this.idHolder.OwnerId);
		if (this.grenade != null && !this.grenade.IsDestroyed && this.grenade.thrower != null && !this.grenade.thrower.IsDestroyed)
		{
			this.grenade.thrower.effectBuffer.Add(flammableSmoke);
		}
		if (isDuplicatedClone)
		{
			DetPhysics.Get().AddObjectToDeleteList(flammableSmoke.GetComponent<FixTransform>(), 1200);
		}
		FixTransform.InstantiateFixed(this.SmokeExplosion, pos, rotation).transform.localScale = Vector3.one * (float)this.hitbox.Scale;
	}

	// Token: 0x06000C5A RID: 3162 RVA: 0x00074458 File Offset: 0x00072658
	public void SpawnCloud()
	{
		for (int i = 0; i < this.cloudOffsets.Length; i++)
		{
			Vec2 offset = this.fixTrans.Scale * (this.cloudOffsets[i] + Updater.RandomInsideUnitCircle() * this.noise) * this.spread;
			this.Detonate(offset, this.fixTrans.IsDuplicated);
		}
		AudioManager.Get().Play("smokeBombExplosion");
	}

	// Token: 0x06000C5B RID: 3163 RVA: 0x000744D8 File Offset: 0x000726D8
	public void OnCollide(CollisionInformation collision)
	{
		if (!this.grenade.DetonatesOnOwner || base.IsDestroyed)
		{
			return;
		}
		if (collision.layer == LayerMask.NameToLayer("Projectile") && collision.colliderPP.fixTrans != null)
		{
			Projectile component = collision.colliderPP.fixTrans.GetComponent<Projectile>();
			if (component != null && !component.IgnitesExplosives)
			{
				return;
			}
		}
		this.Detonate();
	}

	// Token: 0x06000C5C RID: 3164 RVA: 0x00074549 File Offset: 0x00072749
	public override void Init()
	{
	}

	// Token: 0x06000C5D RID: 3165 RVA: 0x0007454B File Offset: 0x0007274B
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x06000C5E RID: 3166 RVA: 0x0007454D File Offset: 0x0007274D
	public void Detonate()
	{
		this.SpawnCloud();
		Updater.DestroyFix(base.gameObject);
	}

	// Token: 0x04000ED2 RID: 3794
	public FlammableSmoke Smoke;

	// Token: 0x04000ED3 RID: 3795
	public GameObject SmokeExplosion;

	// Token: 0x04000ED4 RID: 3796
	public Vec2[] cloudOffsets;

	// Token: 0x04000ED5 RID: 3797
	public Fix spread = Fix.One;

	// Token: 0x04000ED6 RID: 3798
	public Fix noise = Fix.One;

	// Token: 0x04000ED7 RID: 3799
	private Item idHolder;

	// Token: 0x04000ED8 RID: 3800
	private FixTransform fixTrans;

	// Token: 0x04000ED9 RID: 3801
	private DPhysicsCircle hitbox;

	// Token: 0x04000EDA RID: 3802
	private Grenade grenade;
}
