using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000A6 RID: 166
public class GrenadeExplode : MonoUpdatable, IGrenadeDetonation, ICollisionCallback
{
	// Token: 0x0600063B RID: 1595 RVA: 0x000444CC File Offset: 0x000426CC
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.fixTrans = base.GetComponent<FixTransform>();
		this.item = base.GetComponent<Item>();
		this.grenade = base.GetComponent<Grenade>();
		this.hitbox = base.GetComponent<IPhysicsCollider>();
		this.hitbox.RegisterCollisionCallback(this);
	}

	// Token: 0x0600063C RID: 1596 RVA: 0x0004451C File Offset: 0x0004271C
	public void Detonate()
	{
		Explosion explosion = FixTransform.InstantiateFixed<Explosion>(this.explosion, this.fixTrans.position);
		explosion.GetComponent<IPhysicsCollider>().Scale = this.hitbox.Scale;
		explosion.PlayerOwnerId = this.item.OwnerId;
		Updater.DestroyFix(base.gameObject);
	}

	// Token: 0x0600063D RID: 1597 RVA: 0x00044570 File Offset: 0x00042770
	public void SetThrower(ThrowItem2 thrower)
	{
	}

	// Token: 0x0600063E RID: 1598 RVA: 0x00044574 File Offset: 0x00042774
	public void OnCollide(CollisionInformation collision)
	{
		if (collision.layer == LayerMask.NameToLayer("Player"))
		{
			IPlayerIdHolder component = collision.colliderPP.fixTrans.GetComponent<IPlayerIdHolder>();
			if (component != null)
			{
				if (this.hasBeenGustedBy != -1 && this.item.OwnerId != component.GetPlayerId())
				{
					if (GameLobby.isOnlineGame)
					{
						Player player = PlayerHandler.Get().GetPlayer(this.hasBeenGustedBy);
						if (player != null && player.IsLocalPlayer)
						{
							AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.GustAGrenadeIntoAPlayer);
						}
					}
					else
					{
						AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.GustAGrenadeIntoAPlayer);
					}
				}
				if ((this.item.OwnerId != component.GetPlayerId() || this.grenade.DetonatesOnOwner) && (!this.grenade.body.IsBeingHeld() || this.grenade.body.magnetGunHolder.hurtbox.HierarchyNumber != collision.colliderPP.hierarchyNumber))
				{
					this.Detonate();
					return;
				}
			}
		}
		else if (collision.layer == LayerMask.NameToLayer("Projectile"))
		{
			Projectile component2 = collision.colliderPP.fixTrans.GetComponent<Projectile>();
			if (component2 != null && component2.IgnitesExplosives)
			{
				this.Detonate();
				return;
			}
		}
		else if (collision.layer == LayerMask.NameToLayer("Explosion"))
		{
			this.Detonate();
		}
	}

	// Token: 0x0600063F RID: 1599 RVA: 0x000446B2 File Offset: 0x000428B2
	public override void Init()
	{
	}

	// Token: 0x06000640 RID: 1600 RVA: 0x000446B4 File Offset: 0x000428B4
	public override bool IsEnabled()
	{
		return false;
	}

	// Token: 0x06000641 RID: 1601 RVA: 0x000446B7 File Offset: 0x000428B7
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x040007F1 RID: 2033
	public Explosion explosion;

	// Token: 0x040007F2 RID: 2034
	private Item item;

	// Token: 0x040007F3 RID: 2035
	private Grenade grenade;

	// Token: 0x040007F4 RID: 2036
	private IPhysicsCollider hitbox;

	// Token: 0x040007F5 RID: 2037
	private FixTransform fixTrans;

	// Token: 0x040007F6 RID: 2038
	[HideInInspector]
	public int hasBeenGustedBy = -1;
}
