using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000D2 RID: 210
[RequireComponent(typeof(IPhysicsCollider), typeof(PlayerBody))]
public class PlayerCollision : MonoUpdatable, ICollisionCallback
{
	// Token: 0x170000B3 RID: 179
	// (get) Token: 0x060007AF RID: 1967 RVA: 0x00050273 File Offset: 0x0004E473
	public bool IsInvulnerable
	{
		get
		{
			return this.isInvulnerableMask > 0U;
		}
	}

	// Token: 0x060007B0 RID: 1968 RVA: 0x0005027E File Offset: 0x0004E47E
	public void SetInvulnerable(bool toInvulnerable, uint effectedVulnerabilityMask)
	{
		if (toInvulnerable)
		{
			this.isInvulnerableMask |= effectedVulnerabilityMask;
			return;
		}
		this.isInvulnerableMask &= ~effectedVulnerabilityMask;
	}

	// Token: 0x060007B1 RID: 1969 RVA: 0x000502A1 File Offset: 0x0004E4A1
	public override void Init()
	{
	}

	// Token: 0x060007B2 RID: 1970 RVA: 0x000502A3 File Offset: 0x0004E4A3
	public override void UpdateSim(Fix SimDeltaTime)
	{
		this.wasKilledThisFrame = false;
	}

	// Token: 0x060007B3 RID: 1971 RVA: 0x000502AC File Offset: 0x0004E4AC
	public override void LateUpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x060007B4 RID: 1972 RVA: 0x000502B0 File Offset: 0x0004E4B0
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.playerIdHolder = base.GetComponent<IPlayerIdHolder>();
		this.body = base.GetComponent<PlayerBody>();
		this.hurtBox = base.GetComponent<IPhysicsCollider>();
		this.hurtBox.RegisterCollisionCallback(this);
		this.ability = base.GetComponent<IAbilityComponent>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.layerMask = 1 << LayerMask.NameToLayer("Projectile");
		this.layerMask += 1 << LayerMask.NameToLayer("Explosion");
		this.layerMask += 1 << LayerMask.NameToLayer("LethalTerrain");
	}

	// Token: 0x060007B5 RID: 1973 RVA: 0x00050358 File Offset: 0x0004E558
	public int GetPlayerId()
	{
		return this.playerIdHolder.GetPlayerId();
	}

	// Token: 0x060007B6 RID: 1974 RVA: 0x00050368 File Offset: 0x0004E568
	public bool killPlayer(int killerId, bool spawnEffect, bool ignoreInvulnerability = false, CauseOfDeath causeOfDeath = CauseOfDeath.Other)
	{
		if (this.body.ropeBody != null)
		{
			this.body.AttachRope(null, this.body.topAttachment);
		}
		Player player = PlayerHandler.Get().GetPlayer(this.playerIdHolder.GetPlayerId());
		if ((this.IsInvulnerable && !ignoreInvulnerability) || !base.gameObject.activeSelf)
		{
			return false;
		}
		if ((player == null && spawnEffect) || (spawnEffect && player.ExtraLife != ReviveStatus.isbeingRevived))
		{
			GameObject gameObject = FixTransform.InstantiateFixed(this.deathEffect, this.body.position);
			gameObject.transform.localScale *= (float)this.body.fixtrans.Scale;
			gameObject.GetComponent<SpriteRenderer>().material = this.playerIdHolder.GetPlayerMaterial();
		}
		if (this.ability != null)
		{
			AbilityExitInfo info = default(AbilityExitInfo);
			info.position = this.body.position;
			info.isDead = true;
			info.killerId = killerId;
			info.causeOfDeath = causeOfDeath;
			this.ability.ExitAbility(info);
			return true;
		}
		GameObject.FindGameObjectWithTag("ShakableCamera").GetComponent<ShakableCamera>().AddTrauma(this.deathTrauma);
		if (player == null)
		{
			Updater.DestroyFix(base.gameObject);
			return true;
		}
		if (player.RespawnPositions.Count > 0)
		{
			this.physics.UnGround(true, true);
			player.ExtraLife = ReviveStatus.isbeingRevived;
			SlimeController component = base.GetComponent<SlimeController>();
			List<ReviveEffect.SlimeControllerRevival> list = new List<ReviveEffect.SlimeControllerRevival>(player.RespawnPositions.Count);
			for (int i = 0; i < player.RespawnPositions.Count; i++)
			{
				list.Add(new ReviveEffect.SlimeControllerRevival
				{
					sm = this.SpawnClone(player, component, player.RespawnPositions[i].GetPos()),
					reviveIndicator = player.RespawnPositions[i]
				});
			}
			player.Kill(killerId, (long)Updater.SimulationTicks, causeOfDeath);
			player.RespawnPositions.Clear();
			FixTransform.InstantiateFixed<ReviveEffect>(this.reviveEffectPrefab, this.body.position).Init(player, list);
			for (int j = 0; j < component.abilities.Count; j++)
			{
				if (component.abilities[j] != null)
				{
					Updater.DestroyFix(component.abilities[j].gameObject);
				}
			}
			component.abilities.Clear();
			Updater.DestroyFix(component.gameObject);
			AudioManager.Get().Play("reviveOnDeath");
		}
		else if (player.ExtraLife == ReviveStatus.NoRevive || player.ExtraLife == ReviveStatus.isbeingRevived)
		{
			SlimeController component2 = base.GetComponent<SlimeController>();
			if (player.playersAndClonesStillAlive == 1)
			{
				component2.DropAbilities();
			}
			player.Kill(killerId, (long)Updater.SimulationTicks, causeOfDeath);
			for (int k = 0; k < component2.abilities.Count; k++)
			{
				if (component2.abilities[k] != null && !component2.abilities[k].IsDestroyed)
				{
					Updater.DestroyFix(component2.abilities[k].gameObject);
				}
			}
			component2.abilities.Clear();
			Updater.DestroyFix(base.gameObject);
		}
		else if (player.ExtraLife == ReviveStatus.permanentRevive)
		{
			this.physics.UnGround(true, true);
			player.ExtraLife = ReviveStatus.isbeingRevived;
			SlimeController component3 = base.GetComponent<SlimeController>();
			component3.PrepareToRevive(player.SpawnPosition);
			component3.ReSpawn(player.SpawnPosition);
		}
		return true;
	}

	// Token: 0x060007B7 RID: 1975 RVA: 0x000506D8 File Offset: 0x0004E8D8
	public SlimeController SpawnAbilityLessClone(Player player, SlimeController slimeContToRevive, Vec2 targetPosition)
	{
		if (player.playersAndClonesStillAlive < Constants.MaxClones + 1)
		{
			int playersAndClonesStillAlive = player.playersAndClonesStillAlive;
			player.playersAndClonesStillAlive = playersAndClonesStillAlive + 1;
			SlimeController slimeController = FixTransform.InstantiateFixed<SlimeController>(this.reviveEffectPrefab.emptyPlayerPrefab, targetPosition);
			slimeController.playerNumber = player.Id;
			slimeController.GetPlayerSprite().sprite = null;
			slimeController.GetPlayerSprite().material = player.Color;
			List<AbilityMonoBehaviour> abilities = new List<AbilityMonoBehaviour>();
			slimeController.abilities = abilities;
			AbilityReadyIndicator[] abilityReadyIndicators = new AbilityReadyIndicator[0];
			slimeController.AbilityReadyIndicators = abilityReadyIndicators;
			slimeController.PrepareToRevive(targetPosition);
			return slimeController;
		}
		return null;
	}

	// Token: 0x060007B8 RID: 1976 RVA: 0x00050764 File Offset: 0x0004E964
	public SlimeController SpawnClone(Player player, SlimeController slimeContToRevive, Vec2 targetPosition)
	{
		if (player.playersAndClonesStillAlive < Constants.MaxClones + 1)
		{
			int playersAndClonesStillAlive = player.playersAndClonesStillAlive;
			player.playersAndClonesStillAlive = playersAndClonesStillAlive + 1;
			SlimeController slimeController = FixTransform.InstantiateFixed<SlimeController>(this.reviveEffectPrefab.emptyPlayerPrefab, targetPosition);
			slimeController.playerNumber = player.Id;
			slimeController.GetPlayerSprite().sprite = null;
			slimeController.GetPlayerSprite().material = player.Color;
			List<AbilityMonoBehaviour> list = new List<AbilityMonoBehaviour>();
			for (int i = 0; i < slimeContToRevive.abilities.Count; i++)
			{
				int index = slimeContToRevive.abilityIcons.IndexOf(slimeContToRevive.AbilityReadyIndicators[i].GetPrimarySprite());
				GameObject gameObject = FixTransform.InstantiateFixed(slimeContToRevive.abilityIcons.sprites[index].associatedGameObject, Vec2.zero);
				gameObject.gameObject.SetActive(false);
				list.Add(gameObject.GetComponent<AbilityMonoBehaviour>());
			}
			slimeController.abilities = list;
			AbilityReadyIndicator[] array = new AbilityReadyIndicator[3];
			for (int j = 0; j < slimeContToRevive.AbilityReadyIndicators.Length; j++)
			{
				if (!(slimeContToRevive.AbilityReadyIndicators[j] == null))
				{
					array[j] = UnityEngine.Object.Instantiate<GameObject>(this.reviveEffectPrefab.AbilityReadyIndicators[j]).GetComponent<AbilityReadyIndicator>();
					array[j].SetSprite(slimeContToRevive.AbilityReadyIndicators[j].GetPrimarySprite(), true);
					array[j].Init();
					array[j].SetColor(this.reviveEffectPrefab.teamColors.teamColors[player.Team].fill);
					array[j].GetComponent<FollowTransform>().Leader = slimeController.transform;
					array[j].gameObject.SetActive(false);
				}
			}
			slimeController.AbilityReadyIndicators = array;
			slimeController.PrepareToRevive(targetPosition);
			return slimeController;
		}
		return null;
	}

	// Token: 0x060007B9 RID: 1977 RVA: 0x0005091F File Offset: 0x0004EB1F
	public void IgnoreCollider(IPhysicsCollider collider, PlayerCollision.IgnoreColliderInd ignoreType)
	{
		this.ignoredCollider[(int)ignoreType] = collider;
	}

	// Token: 0x060007BA RID: 1978 RVA: 0x0005092C File Offset: 0x0004EB2C
	public void CopyIgnoredColliderFrom(PlayerCollision copyFromMe)
	{
		for (int i = 0; i < this.ignoredCollider.Length; i++)
		{
			this.ignoredCollider[i] = copyFromMe.ignoredCollider[i];
		}
	}

	// Token: 0x060007BB RID: 1979 RVA: 0x0005095C File Offset: 0x0004EB5C
	public void IgnoreBeamId(int beamIdToIgnore)
	{
		this.ignoredBeamId = beamIdToIgnore;
	}

	// Token: 0x060007BC RID: 1980 RVA: 0x00050968 File Offset: 0x0004EB68
	public bool KillPlayerOnCollision(CollisionInformation collision)
	{
		if (this.IsInvulnerable)
		{
			return false;
		}
		int playerId = this.playerIdHolder.GetPlayerId();
		Player player = PlayerHandler.Get().GetPlayer(playerId);
		if ((player != null && !player.IsAlive) || collision.colliderPP.fixTrans == null || collision.colliderPP.fixTrans.IsDestroyed)
		{
			return false;
		}
		bool flag = false;
		for (int i = 0; i < this.ignoredCollider.Length; i++)
		{
			if (this.ignoredCollider[i] != null && !this.ignoredCollider[i].IsDestroyed && this.ignoredCollider[i].GetPhysicsParent().hierarchyNumber == collision.colliderPP.hierarchyNumber && collision.colliderPP.hierarchyNumber != 0)
			{
				return false;
			}
		}
		if (collision.layer == LayerMask.NameToLayer("wall"))
		{
			StickyRoundedRectangle component = collision.colliderPP.fixTrans.GetComponent<StickyRoundedRectangle>();
			if (this.isSquishable && component != null && this.physics != null && this.physics.IsGrounded() && this.physics.getAttachedGround() != null && !this.physics.getAttachedGround().IsDestroyed && !this.physics.getAttachedGround().GetGroundBody().GetInstanceID().Equals(component.GetGroundBody().GetInstanceID()))
			{
				if (component.pickUpPlayersInsteadOfSquish)
				{
					PlayerPhysics component2 = base.GetComponent<PlayerPhysics>();
					if (component2 != null)
					{
						component2.AttachToGround(component, this.body.position);
					}
				}
				else if (collision.collider.OverlapPoint(this.body.position + Vec2.ComplexMul(this.body.right, this.platformSquishPointOffset)))
				{
					if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.GetAKillWithTheEngineAbility))
					{
						RocketEngine componentInChildren = component.transform.GetComponentInChildren<RocketEngine>();
						if (componentInChildren != null && !componentInChildren.IsDestroyed && componentInChildren.IsEngineOn() && componentInChildren.ownerId != player.Id && PlayerHandler.Get().GetPlayer(componentInChildren.ownerId).IsLocalPlayer)
						{
							AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.GetAKillWithTheEngineAbility);
						}
					}
					flag = true;
				}
			}
		}
		bool flag2 = false;
		GameObject gameObject = collision.colliderPP.fixTrans.gameObject;
		if (gameObject.layer == LayerMask.NameToLayer("Projectile") || gameObject.layer == LayerMask.NameToLayer("Explosion") || gameObject.layer == LayerMask.NameToLayer("Player") || gameObject.layer == LayerMask.NameToLayer("LethalTerrain") || gameObject.layer == LayerMask.NameToLayer("orb") || flag)
		{
			if (gameObject.layer == LayerMask.NameToLayer("orb") && !gameObject.GetComponent<Orb>().killsOnContact())
			{
				return false;
			}
			bool flag3 = false;
			int num;
			if (gameObject.layer == LayerMask.NameToLayer("Explosion") || gameObject.layer == LayerMask.NameToLayer("LethalTerrain"))
			{
				Explosion component3 = gameObject.GetComponent<Explosion>();
				if (component3 == null)
				{
					num = gameObject.GetComponent<Hitbox>().GetPlayerId();
					flag3 = true;
				}
				else
				{
					flag2 = component3.CompareTag("beam");
					num = component3.PlayerOwnerId;
					flag3 = component3.canHurtOwner;
					if (this.ignoredBeamId >= 0 && flag2)
					{
						BeamObject component4 = component3.GetComponent<BeamObject>();
						if (component4 != null && Mathf.Abs(component4.beamId) == this.ignoredBeamId)
						{
							return false;
						}
					}
				}
				if (player != null && collision.colliderPP.fixTrans.CompareTag("ChainLightning") && ((num == playerId && flag3) || num != playerId))
				{
					AudioManager.Get().Play("lightning");
				}
			}
			else if (gameObject.layer == LayerMask.NameToLayer("Projectile") || gameObject.layer == LayerMask.NameToLayer("orb"))
			{
				Projectile component5 = gameObject.GetComponent<Projectile>();
				if (component5 != null)
				{
					num = component5.GetPlayerId();
					flag3 = component5.canHurtOwner;
					Fix y = (Fix)2.5;
					Player player2 = PlayerHandler.Get().GetPlayer(num);
					bool flag4 = player2 != null && player2.IsLocalPlayer;
					if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.LandALongRangeArrow) && num != playerId && component5.timePassed >= y && flag4)
					{
						Arrow component6 = component5.GetComponent<Arrow>();
						if (component6 != null && !component6.IsDestroyed)
						{
							AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.LandALongRangeArrow);
						}
					}
				}
				else
				{
					num = gameObject.GetComponent<IPlayerIdHolder>().GetPlayerId();
				}
			}
			else if (gameObject.layer == LayerMask.NameToLayer("Player"))
			{
				Ability ability = gameObject.GetComponent<Ability>();
				if (ability == null)
				{
					ability = gameObject.GetComponentInParent<Ability>();
					if (!(ability != null) || !ability.KillPlayersOnContact)
					{
						return false;
					}
					num = gameObject.GetComponentInParent<IPlayerIdHolder>().GetPlayerId();
					flag3 = true;
				}
				else
				{
					if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.Get2KillsWith1UseOfRock))
					{
						BounceBall component7 = gameObject.GetComponent<BounceBall>();
						if (component7 != null && ability.KillPlayersOnContact)
						{
							component7.playersKilledThisUse++;
							if (component7.playersKilledThisUse >= 2 && component7.getPlayer() != null && component7.getPlayer().IsLocalPlayer)
							{
								AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.Get2KillsWith1UseOfRock);
							}
						}
					}
					if (!(ability != null) || !ability.KillPlayersOnContact)
					{
						return false;
					}
					num = gameObject.GetComponent<IPlayerIdHolder>().GetPlayerId();
					flag3 = true;
				}
			}
			else
			{
				num = Constants.ENVIRONMENTAL_PLAYER_ID;
			}
			if ((num == playerId && flag3) || num != playerId)
			{
				this.wasKilledThisFrame = true;
				if (flag)
				{
					return this.killPlayer(num, true, false, CauseOfDeath.Squished);
				}
				if (num == playerId && flag3)
				{
					return this.killPlayer(num, true, false, CauseOfDeath.Accident);
				}
				if (flag2)
				{
					return this.killPlayer(num, true, false, CauseOfDeath.Beamed);
				}
				return this.killPlayer(num, true, false, CauseOfDeath.Other);
			}
		}
		return false;
	}

	// Token: 0x060007BD RID: 1981 RVA: 0x00050F5D File Offset: 0x0004F15D
	public void OnCollide(CollisionInformation collision)
	{
		if (!this.wasKilledThisFrame)
		{
			this.KillPlayerOnCollision(collision);
		}
	}

	// Token: 0x060007BE RID: 1982 RVA: 0x00050F6F File Offset: 0x0004F16F
	private void OnDrawGizmosSelected()
	{
		if (this.isSquishable)
		{
			Gizmos.DrawWireSphere(base.transform.position + base.transform.rotation * (Vector3)this.platformSquishPointOffset, 0.1f);
		}
	}

	// Token: 0x040009BE RID: 2494
	public GameObject deathEffect;

	// Token: 0x040009BF RID: 2495
	private uint isInvulnerableMask;

	// Token: 0x040009C0 RID: 2496
	public const uint Mask_InInvincibilityZone = 1U;

	// Token: 0x040009C1 RID: 2497
	public const uint Mask_IsBlocking = 2U;

	// Token: 0x040009C2 RID: 2498
	public const uint Mask_OnSpawnBuff = 4U;

	// Token: 0x040009C3 RID: 2499
	private bool wasKilledThisFrame;

	// Token: 0x040009C4 RID: 2500
	public float deathTrauma = 0.8f;

	// Token: 0x040009C5 RID: 2501
	public Vec2 platformSquishPointOffset;

	// Token: 0x040009C6 RID: 2502
	public bool isSquishable = true;

	// Token: 0x040009C7 RID: 2503
	private IPlayerIdHolder playerIdHolder;

	// Token: 0x040009C8 RID: 2504
	private PlayerBody body;

	// Token: 0x040009C9 RID: 2505
	private IAbilityComponent ability;

	// Token: 0x040009CA RID: 2506
	private PlayerPhysics physics;

	// Token: 0x040009CB RID: 2507
	private IPhysicsCollider hurtBox;

	// Token: 0x040009CC RID: 2508
	public ReviveEffect reviveEffectPrefab;

	// Token: 0x040009CD RID: 2509
	private int layerMask;

	// Token: 0x040009CE RID: 2510
	private RaycastHit2D[] temp = new RaycastHit2D[1];

	// Token: 0x040009CF RID: 2511
	private IPhysicsCollider[] ignoredCollider = new IPhysicsCollider[6];

	// Token: 0x040009D0 RID: 2512
	private int ignoredBeamId = -1;

	// Token: 0x02000199 RID: 409
	public enum IgnoreColliderInd
	{
		// Token: 0x04001024 RID: 4132
		meteor,
		// Token: 0x04001025 RID: 4133
		magnet,
		// Token: 0x04001026 RID: 4134
		roll,
		// Token: 0x04001027 RID: 4135
		combo0,
		// Token: 0x04001028 RID: 4136
		combo1,
		// Token: 0x04001029 RID: 4137
		combo2
	}
}
