using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000066 RID: 102
[RequireComponent(typeof(Ability))]
public class GunTransform : MonoUpdatable, IAbilityComponent
{
	// Token: 0x060003F3 RID: 1011 RVA: 0x0002C2F2 File Offset: 0x0002A4F2
	public override void Init()
	{
	}

	// Token: 0x060003F4 RID: 1012 RVA: 0x0002C2F4 File Offset: 0x0002A4F4
	public void OnScaleChanged(Fix scaleMultiplier)
	{
		this.FirepointOffset *= scaleMultiplier;
	}

	// Token: 0x060003F5 RID: 1013 RVA: 0x0002C308 File Offset: 0x0002A508
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.gun = base.GetComponent<IGun>();
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.hurtbox = base.GetComponent<DPhysicsBox>();
	}

	// Token: 0x060003F6 RID: 1014 RVA: 0x0002C370 File Offset: 0x0002A570
	public void OnEnterAbility()
	{
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hurtbox.UpdatePhysicsPositions();
		this.body.rotation = Fix.Zero;
		this.body.externalVelocity = Vec2.zero;
		this.animator.beginAnimThenPlayAnim(this.animData.GetAnimation("gunTransform"), this.animData.GetAnimation("gunTransformLoop"));
		if (!this.playerInfo.isGrounded)
		{
			this.physics.gravity_modifier = (Fix)0.03f;
			this.body.selfImposedVelocity = this.playerInfo.selfImposedVelocity * (Fix)0.1f;
			this.body.externalVelocity = this.playerInfo.externalVelocity * (Fix)0.1f;
		}
		this.inputVector = this.playerInfo.forwardsVector;
		this.hasFired = false;
		this.body.rotation = Fix.Zero;
		AudioManager.Get().Play(this.prepareToShootSoundName);
	}

	// Token: 0x060003F7 RID: 1015 RVA: 0x0002C4CC File Offset: 0x0002A6CC
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		this.body.rotation = Fix.Zero;
		this.physics.UnGround(true, false);
		exitInfo.groundedSpeed = this.physics.groundedSpeed;
		exitInfo.isGrounded = this.physics.IsGrounded();
		exitInfo.isFacingRight = (this.inputVector.x >= 0L);
		exitInfo.position = this.body.position;
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.externalVelocity = this.body.externalVelocity;
		exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
		exitInfo.lastSprite = this.spriteRen.sprite;
		exitInfo.groundedLocalPosition = this.physics.LocalPlatformPos;
		exitInfo.radius = this.physics.radius;
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x060003F8 RID: 1016 RVA: 0x0002C5C0 File Offset: 0x0002A7C0
	private void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(base.transform.position + (float)this.FirepointOffset.y * base.transform.up + (float)this.FirepointOffset.x * base.transform.right, 0.3f);
	}

	// Token: 0x060003F9 RID: 1017 RVA: 0x0002C638 File Offset: 0x0002A838
	private Vec2 CurrentFirePoint()
	{
		return this.body.position + this.FirepointOffset.y * this.body.up + this.FirepointOffset.x * this.body.right;
	}

	// Token: 0x060003FA RID: 1018 RVA: 0x0002C690 File Offset: 0x0002A890
	private void EmptyExitAbility()
	{
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x060003FB RID: 1019 RVA: 0x0002C6AC File Offset: 0x0002A8AC
	private void Fire(Vec2 inputVector)
	{
		this.hasFired = true;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("gunTransformFire"), new Action(this.EmptyExitAbility));
		Vec2 up = new Vec2(-inputVector.y, inputVector.x);
		this.body.up = up;
		Vec2 firepoint = this.CurrentFirePoint();
		inputVector = Vec2.NormalizedSafe(inputVector);
		this.gun.Shoot(firepoint, inputVector, ref this.hasFired, this.playerInfo.playerId, false);
		this.physics.gravity_modifier = Fix.One;
		if (this.physics.IsGrounded())
		{
			this.body.selfImposedVelocity = -this.physics.getAttachedGround().currentNormal(this.body) * this.KnockBack;
			this.physics.UnGround(true, false);
			return;
		}
		this.body.selfImposedVelocity = -inputVector * this.KnockBack;
	}

	// Token: 0x060003FC RID: 1020 RVA: 0x0002C7B4 File Offset: 0x0002A9B4
	public override void UpdateSim(Fix simDeltaTime)
	{
		Vec2 v = this.player.AimVector();
		Fix fix = Vec2.Magnitude(v);
		if (fix > Constants.DEADZONE)
		{
			this.inputVector = v / fix;
		}
		if (this.physics.IsGrounded())
		{
			this.physics.Move(Vec2.zero, simDeltaTime, true);
		}
		if (!this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012) && !this.hasFired)
		{
			this.Fire(this.inputVector);
		}
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		Debug.DrawRay((Vector3)this.CurrentFirePoint(), ((Vector3)this.inputVector).normalized * 20f);
		if (this.physics.IsGrounded() && (Vec2.SqrMagnitude(this.body.selfImposedVelocity) > (Fix)1E-06f || this.physics.getAttachedGround() == null || !this.physics.getAttachedGround().isActiveAndEnabled))
		{
			this.physics.gravity_modifier = (Fix)0.03f;
			this.physics.UnGround(true, false);
		}
		if (!this.physics.IsGrounded())
		{
			this.physics.AddGravityFactor();
			if (this.physics.VelocityBasedRaycasts(true, simDeltaTime) && this.hasFired)
			{
				AbilityExitInfo info = default(AbilityExitInfo);
				this.body.rotation = (Fix)0L;
				info.justlanded = true;
				info.groundedSpeed = this.physics.groundedSpeed;
				info.isGrounded = this.physics.IsGrounded();
				info.isFacingRight = (this.inputVector.x >= 0L);
				info.position = this.body.position;
				info.externalVelocity = this.body.externalVelocity;
				info.selfImposedVelocity = this.body.selfImposedVelocity;
				info.currentlyAttachedGround = this.physics.getAttachedGround();
				info.lastSprite = this.spriteRen.sprite;
				info.groundedLocalPosition = this.physics.LocalPlatformPos;
				info.radius = this.physics.radius;
				this.ability.ExitAbility(info);
			}
		}
		if (!this.hasFired)
		{
			Vec2 up = new Vec2(-this.inputVector.y, this.inputVector.x);
			this.body.up = up;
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
			this.body.selfImposedVelocity = Vec2.Lerp(selfImposedVelocity, selfImposedVelocity2, this.airealControlBlend);
		}
		if (Vec2.Magnitude(this.body.selfImposedVelocity) > this.physics.Speed)
		{
			this.body.selfImposedVelocity = Vec2.Normalized(this.body.selfImposedVelocity) * this.physics.Speed;
		}
		if (this.physics.IsGrounded())
		{
			this.physics.DropPlatformTest();
		}
	}

	// Token: 0x0400044F RID: 1103
	public Fix airealControlBlend = (Fix)0.5f;

	// Token: 0x04000450 RID: 1104
	public AnimationData animData;

	// Token: 0x04000451 RID: 1105
	public Vec2 FirepointOffset;

	// Token: 0x04000452 RID: 1106
	public Fix KnockBack = (Fix)0.2;

	// Token: 0x04000453 RID: 1107
	private Vec2 inputVector = new Vec2((Fix)0L, (Fix)1L);

	// Token: 0x04000454 RID: 1108
	private PlayerInfo playerInfo;

	// Token: 0x04000455 RID: 1109
	private Player player;

	// Token: 0x04000456 RID: 1110
	private bool hasFired;

	// Token: 0x04000457 RID: 1111
	private IGun gun;

	// Token: 0x04000458 RID: 1112
	private SpriteAnimator animator;

	// Token: 0x04000459 RID: 1113
	private SpriteRenderer spriteRen;

	// Token: 0x0400045A RID: 1114
	private PlayerBody body;

	// Token: 0x0400045B RID: 1115
	private Ability ability;

	// Token: 0x0400045C RID: 1116
	private PlayerPhysics physics;

	// Token: 0x0400045D RID: 1117
	private DPhysicsBox hurtbox;

	// Token: 0x0400045E RID: 1118
	public string prepareToShootSoundName = "prepareToShoot";

	// Token: 0x0400045F RID: 1119
	public Fix maxSlowMoSpeed = (Fix)9f;
}
