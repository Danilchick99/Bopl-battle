using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000085 RID: 133
[RequireComponent(typeof(Ability))]
public class ThrowItem2 : MonoUpdatable, IAbilityComponent
{
	// Token: 0x06000532 RID: 1330 RVA: 0x0003D103 File Offset: 0x0003B303
	public void OnScaleChanged(Fix scaleMultiplier)
	{
		if (this.grenadeBody != null)
		{
			this.grenadeBody.Scale *= scaleMultiplier;
		}
	}

	// Token: 0x06000533 RID: 1331 RVA: 0x0003D12A File Offset: 0x0003B32A
	public override void Init()
	{
	}

	// Token: 0x06000534 RID: 1332 RVA: 0x0003D12C File Offset: 0x0003B32C
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.hurtbox = base.GetComponent<DPhysicsBox>();
		this.aimIndicator = base.transform.GetChild(0).gameObject;
		this.dummy = base.transform.GetChild(1).gameObject;
		this.effectBuffer = new RingBuffer<MonoUpdatable>(this.maxEffectsSpawnedFromGrenades, true);
	}

	// Token: 0x06000535 RID: 1333 RVA: 0x0003D1C8 File Offset: 0x0003B3C8
	public void OnEnterAbility()
	{
		this.dir = Vec2.up;
		this.exitVelocity = Vec2.zero;
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hurtbox.UpdatePhysicsPositions();
		this.isInLoop = false;
		this.hasInputtedFire = false;
		int num = this.playerInfo.isFacingRight ? -1 : 1;
		base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * (float)num, base.transform.localScale.y, base.transform.localScale.z);
		this.timePassed = (Fix)0L;
		this.timeSinceFired = (Fix)0L;
		this.dummy.SetActive(true);
		this.aimIndicator.SetActive(true);
		base.transform.rotation = Quaternion.identity;
		if (this.physics.IsGrounded())
		{
			this.body.selfImposedVelocity = Vec2.zero;
			this.dummy.transform.localPosition = (Vector3)this.groundedDummyPositions[0];
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("gEnter"), new Action(this.OnGroundedEnter));
			this.isGroundedThrow = true;
		}
		else
		{
			this.physics.gravity_modifier = (Fix)0.03f;
			this.body.selfImposedVelocity = this.playerInfo.selfImposedVelocity * (Fix)0.1f;
			this.dummy.transform.localPosition = (Vector3)this.airealDummyPositions[0];
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("aEnter"), new Action(this.OnAirealEnter));
			this.isGroundedThrow = false;
		}
		this.hasFired = false;
	}

	// Token: 0x06000536 RID: 1334 RVA: 0x0003D3F4 File Offset: 0x0003B5F4
	private void OnAirealEnter()
	{
		this.animator.beginAnimation(this.animData.GetAnimation("aLoop"));
		this.SpawnGrenade(this.dummyPos());
		this.isInLoop = true;
	}

	// Token: 0x06000537 RID: 1335 RVA: 0x0003D424 File Offset: 0x0003B624
	private void OnGroundedEnter()
	{
		this.animator.beginAnimation(this.animData.GetAnimation("gLoop"));
		this.SpawnGrenade(this.dummyPos());
		this.isInLoop = true;
	}

	// Token: 0x06000538 RID: 1336 RVA: 0x0003D454 File Offset: 0x0003B654
	private void SpawnGrenade(Vec2 pos)
	{
		this.grenadeBody = FixTransform.InstantiateFixed<BoplBody>(this.ItemPrefab, pos, this.body.rotation);
		this.grenadeBody.Scale = this.player.Scale;
		Item component = this.grenadeBody.GetComponent<Item>();
		component.OwnerId = this.playerInfo.playerId;
		this.grenade = component.GetComponent<Grenade>();
		this.grenade.Initialize(this);
		this.grenade.DetonatesOnOwner = false;
		this.dummy.SetActive(false);
	}

	// Token: 0x06000539 RID: 1337 RVA: 0x0003D4E4 File Offset: 0x0003B6E4
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		if (this.grenade != null && !this.hasFired)
		{
			this.grenade.DelayedEnableHurtOwner(this.DisableGrenadeHitBoxTime * this.body.fixtrans.Scale);
			this.grenade.hasBeenThrown = true;
			Fix y = this.minThrowForce;
			BoplBody boplBody = this.grenadeBody;
			DPhysicsCircle dphysicsCircle = (boplBody != null) ? boplBody.GetComponent<DPhysicsCircle>() : null;
			if (dphysicsCircle != null && !dphysicsCircle.IsDestroyed)
			{
				if (!dphysicsCircle.initHasBeenCalled)
				{
					dphysicsCircle.ManualInit();
				}
				BoplBody boplBody2 = this.grenadeBody;
				if (boplBody2 != null)
				{
					boplBody2.AddForce(this.body.fixtrans.Scale * y * Vec2.up, ForceMode2D.Impulse);
				}
			}
		}
		this.grenade = null;
		this.grenadeBody = null;
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.externalVelocity = this.body.externalVelocity;
		exitInfo.isFacingRight = (base.transform.localScale.x < 0f);
		exitInfo.position = this.body.position;
		exitInfo.groundedSpeed = this.physics.groundedSpeed;
		exitInfo.isGrounded = this.physics.IsGrounded();
		exitInfo.justlanded = exitInfo.isGrounded;
		exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
		exitInfo.lastSprite = this.spriteRen.sprite;
		exitInfo.groundedLocalPosition = this.physics.LocalPlatformPos;
		exitInfo.radius = this.physics.radius;
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x0600053A RID: 1338 RVA: 0x0003D694 File Offset: 0x0003B894
	private void ExitAbility()
	{
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x0600053B RID: 1339 RVA: 0x0003D6B0 File Offset: 0x0003B8B0
	private void Fire()
	{
		this.dummy.SetActive(false);
		this.aimIndicator.SetActive(false);
		Vec2 v = this.dir;
		Vec2 position = this.body.position + Vec2.ComplexMul(new Vec2(this.body.rotation), this.player.Scale * (this.isGroundedThrow ? this.gThrowPosition : this.aThrowPosition) * (Fix)((base.transform.localScale.x < 0f) ? -1L : 1L));
		if (this.grenade != null && !this.grenade.hasBeenThrown)
		{
			this.grenade.DelayedEnableHurtOwner(this.DisableGrenadeHitBoxTime * Fix.Max(this.body.fixtrans.Scale, Fix.One));
			this.grenadeBody.GetComponent<DPhysicsCircle>().ManualInit();
			this.grenadeBody.position = position;
			this.grenade.hasBeenThrown = true;
			this.grenadeBody.UpdateSim(Fix.Zero);
			Fix y = Fix.Lerp(this.minThrowForce, this.maxThrowForce, Fix.Clamp01(this.FireInputTimeStamp * this.ThrowForceGainSpeed));
			this.grenadeBody.AddForce(this.body.fixtrans.Scale * y * v, ForceMode2D.Impulse);
			this.timeSinceFired = (Fix)0L;
			this.body.selfImposedVelocity -= this.knockback * v;
			this.physics.gravity_modifier = (Fix)1L;
			this.hasFired = true;
			AudioManager.Get().Play("throwSmallItem");
			return;
		}
		this.physics.gravity_modifier = (Fix)1L;
		this.hasFired = true;
		this.timeSinceFired = (Fix)0L;
		this.body.selfImposedVelocity -= this.knockback * v;
	}

	// Token: 0x0600053C RID: 1340 RVA: 0x0003D8C4 File Offset: 0x0003BAC4
	private void OldUpdate(Fix simDeltaTime)
	{
		if (!this.hasInputtedFire)
		{
			Vec2 vec = this.player.AimVector();
			if (Vec2.Magnitude(vec) > Constants.DEADZONE)
			{
				if (this.physics.IsGrounded())
				{
					Fix value = Vec2.Cross(this.physics.getAttachedGround().currentNormal(this.body), Vec2.NormalizedSafe(vec));
					base.transform.localScale = new Vector3((float)Fix.Sign2(value) * Mathf.Abs(base.transform.localScale.x), base.transform.localScale.y, base.transform.localScale.z);
				}
				else
				{
					base.transform.localScale = new Vector3((float)Fix.Sign2(-vec.x) * Mathf.Abs(base.transform.localScale.x), base.transform.localScale.y, base.transform.localScale.z);
				}
			}
			if (Vec2.Magnitude(vec) > Constants.DEADZONE)
			{
				this.dir = vec;
				this.aimIndicator.transform.rotation = Quaternion.FromToRotation((Vector2)Vec2.up, (Vector2)vec);
			}
		}
		if (this.grenade == null)
		{
			Vec2[] array = this.physics.IsGrounded() ? this.groundedDummyPositions : this.airealDummyPositions;
			int num = this.animator.getNumberOfPassedSprites() - 1;
			if (this.isInLoop)
			{
				num = array.Length - 1;
			}
			if (num < array.Length)
			{
				this.dummy.transform.localPosition = (Vector3)array[num];
			}
			this.dummy.transform.localScale = new Vector3(Mathf.Sign(base.transform.localScale.x), 1f, 1f);
			return;
		}
		if (!this.hasFired && !this.grenade.hasBeenThrown)
		{
			this.grenadeBody.position = this.dummyPos();
		}
	}

	// Token: 0x0600053D RID: 1341 RVA: 0x0003DAE0 File Offset: 0x0003BCE0
	private Vec2 dummyPos()
	{
		Vec2 u = this.physics.IsGrounded() ? (this.player.Scale * this.groundedDummyPositions[this.groundedDummyPositions.Length - 1]) : (this.player.Scale * this.airealDummyPositions[this.airealDummyPositions.Length - 1]);
		u.x *= ((base.transform.localScale.x < 0f) ? (-Fix.One) : Fix.One);
		return Vec2.ComplexMul(new Vec2(this.body.rotation), u) + this.body.position;
	}

	// Token: 0x0600053E RID: 1342 RVA: 0x0003DBAC File Offset: 0x0003BDAC
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.OldUpdate(simDeltaTime);
		if (this.isGroundedThrow && !this.physics.IsGrounded())
		{
			this.ExitAbility();
			return;
		}
		if (!this.hasInputtedFire && !this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012))
		{
			this.hasInputtedFire = true;
			this.FireInputTimeStamp = this.timePassed;
		}
		if (this.isInLoop && this.hasInputtedFire)
		{
			this.isInLoop = false;
			this.Fire();
			if (this.isGroundedThrow)
			{
				this.animator.beginAnimThenDoAction(this.animData.GetAnimation("gExit"), new Action(this.ExitAbility));
			}
			else
			{
				this.animator.beginAnimThenDoAction(this.animData.GetAnimation("aExit"), new Action(this.ExitAbility));
			}
		}
		if (this.hasFired)
		{
			this.timeSinceFired += GameTime.FixedDeltaTime(this.player.Id, simDeltaTime);
		}
		if (!this.hasFired && this.grenade != null && !this.grenade.IsDestroyed && this.grenade.selfDestructDelay <= (Fix)0.02 && this.grenade.selfDestructDelay >= 0L && this.player.IsLocalPlayer && this.isExplosiveGrenade)
		{
			AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.HoldAGrenadeUntilItExplodes);
		}
		this.timePassed += GameTime.FixedDeltaTime(this.player.Id, simDeltaTime);
		Fix t = Fix.Clamp01((this.hasInputtedFire ? this.FireInputTimeStamp : this.timePassed) * this.ThrowForceGainSpeed);
		Fix value = Fix.Lerp(this.minIndicatorSize, this.maxIndicatorSize, t);
		this.aimIndicator.transform.localScale = new Vector3((float)value, (float)value, 1f);
		if (!this.physics.IsGrounded())
		{
			this.physics.AddGravityFactor();
			if (!this.hasFired)
			{
				if (Vec2.Magnitude(this.body.selfImposedVelocity) > this.maxSlowMoSpeed)
				{
					this.body.selfImposedVelocity = Vec2.Normalized(this.body.selfImposedVelocity) * this.maxSlowMoSpeed;
				}
			}
			else
			{
				Vec2 selfImposedVelocity = this.body.selfImposedVelocity;
				Fix inputHorz = this.player.HorizontalAxis();
				this.physics.AirealMovement(inputHorz, simDeltaTime);
				Vec2 selfImposedVelocity2 = this.body.selfImposedVelocity;
				this.body.selfImposedVelocity = Vec2.Lerp(selfImposedVelocity, selfImposedVelocity2, (Fix)0.6f);
			}
			if (this.physics.VelocityBasedRaycasts(true, simDeltaTime))
			{
				this.ExitAbility();
				return;
			}
		}
		else
		{
			this.physics.Move(Vec2.zero, simDeltaTime, true);
		}
	}

	// Token: 0x0600053F RID: 1343 RVA: 0x0003DE84 File Offset: 0x0003C084
	private void OnDrawGizmosSelected()
	{
		if (this.showAirealGizmoPositions)
		{
			Gizmos.DrawWireSphere(base.transform.position + base.transform.rotation * (Vector3)this.aThrowPosition, 0.2f);
			for (int i = 0; i < this.airealDummyPositions.Length; i++)
			{
				Gizmos.DrawWireSphere(base.transform.position + base.transform.rotation * (Vector3)this.airealDummyPositions[i], 0.5f);
			}
			return;
		}
		Gizmos.DrawWireSphere(base.transform.position + base.transform.rotation * (Vector3)this.gThrowPosition, 0.2f);
		for (int j = 0; j < this.groundedDummyPositions.Length; j++)
		{
			Gizmos.DrawWireSphere(base.transform.position + base.transform.rotation * (Vector3)this.groundedDummyPositions[j], 0.5f);
		}
	}

	// Token: 0x0400069A RID: 1690
	public AnimationData animData;

	// Token: 0x0400069B RID: 1691
	public BoplBody ItemPrefab;

	// Token: 0x0400069C RID: 1692
	public Vec2 aThrowPosition;

	// Token: 0x0400069D RID: 1693
	public Vec2 gThrowPosition;

	// Token: 0x0400069E RID: 1694
	private PlayerInfo playerInfo;

	// Token: 0x0400069F RID: 1695
	private Player player;

	// Token: 0x040006A0 RID: 1696
	private GameObject dummy;

	// Token: 0x040006A1 RID: 1697
	private GameObject aimIndicator;

	// Token: 0x040006A2 RID: 1698
	private bool hasFired;

	// Token: 0x040006A3 RID: 1699
	private SpriteAnimator animator;

	// Token: 0x040006A4 RID: 1700
	private SpriteRenderer spriteRen;

	// Token: 0x040006A5 RID: 1701
	private PlayerBody body;

	// Token: 0x040006A6 RID: 1702
	private Ability ability;

	// Token: 0x040006A7 RID: 1703
	private PlayerPhysics physics;

	// Token: 0x040006A8 RID: 1704
	private DPhysicsBox hurtbox;

	// Token: 0x040006A9 RID: 1705
	public Vec2[] groundedDummyPositions;

	// Token: 0x040006AA RID: 1706
	public Vec2[] airealDummyPositions;

	// Token: 0x040006AB RID: 1707
	public int maxEffectsSpawnedFromGrenades;

	// Token: 0x040006AC RID: 1708
	public RingBuffer<MonoUpdatable> effectBuffer;

	// Token: 0x040006AD RID: 1709
	private bool isGroundedThrow;

	// Token: 0x040006AE RID: 1710
	private bool isInLoop;

	// Token: 0x040006AF RID: 1711
	private Grenade grenade;

	// Token: 0x040006B0 RID: 1712
	private BoplBody grenadeBody;

	// Token: 0x040006B1 RID: 1713
	private RingBuffer<Grenade> grenadeBuffer;

	// Token: 0x040006B2 RID: 1714
	private Vec2 exitVelocity;

	// Token: 0x040006B3 RID: 1715
	public Fix DisableGrenadeHitBoxTime = (Fix)0.1f;

	// Token: 0x040006B4 RID: 1716
	public Fix maxThrowForce = (Fix)30L;

	// Token: 0x040006B5 RID: 1717
	public Fix minThrowForce = (Fix)5L;

	// Token: 0x040006B6 RID: 1718
	public Fix ThrowForceGainSpeed = (Fix)1L;

	// Token: 0x040006B7 RID: 1719
	public Fix minIndicatorSize = (Fix)0.3f;

	// Token: 0x040006B8 RID: 1720
	public Fix maxIndicatorSize = (Fix)0.9f;

	// Token: 0x040006B9 RID: 1721
	private Fix timePassed;

	// Token: 0x040006BA RID: 1722
	private Vec2 dir;

	// Token: 0x040006BB RID: 1723
	public Fix maxSlowMoSpeed = (Fix)9L;

	// Token: 0x040006BC RID: 1724
	public Fix knockback = (Fix)10L;

	// Token: 0x040006BD RID: 1725
	public Fix adjustRotationTime = (Fix)1L;

	// Token: 0x040006BE RID: 1726
	private Fix timeSinceFired;

	// Token: 0x040006BF RID: 1727
	private Fix FireInputTimeStamp;

	// Token: 0x040006C0 RID: 1728
	private bool hasInputtedFire;

	// Token: 0x040006C1 RID: 1729
	public bool isExplosiveGrenade;

	// Token: 0x040006C2 RID: 1730
	public bool showAirealGizmoPositions = true;
}
