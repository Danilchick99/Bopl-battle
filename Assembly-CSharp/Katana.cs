using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200001B RID: 27
public class Katana : MonoUpdatable, IAbilityComponent
{
	// Token: 0x060000C0 RID: 192 RVA: 0x0000913C File Offset: 0x0000733C
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.body = base.GetComponent<PlayerBody>();
		this.animator = base.GetComponent<SpriteAnimator>();
		this.hurtbox = base.GetComponent<DPhysicsBox>();
		this.ability = base.GetComponent<Ability>();
	}

	// Token: 0x060000C1 RID: 193 RVA: 0x00009198 File Offset: 0x00007398
	public void ExitAbility(AbilityExitInfo info)
	{
		info.selfImposedVelocity = this.body.selfImposedVelocity;
		info.externalVelocity = this.body.externalVelocity;
		info.isFacingRight = (base.transform.localScale.x >= 0f);
		info.position = this.body.position;
		info.groundedSpeed = this.physics.groundedSpeed;
		info.isGrounded = this.physics.IsGrounded();
		info.currentlyAttachedGround = this.physics.getAttachedGround();
		info.lastSprite = this.spriteRen.sprite;
		info.groundedLocalPosition = this.physics.LocalPlatformPos;
		info.radius = this.physics.radius;
		this.ability.ExitAbility(info);
	}

	// Token: 0x060000C2 RID: 194 RVA: 0x00009274 File Offset: 0x00007474
	public void OnEnterAbility()
	{
		this.hasAttacked = false;
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hurtbox.UpdatePhysicsPositions();
		this.body.rotation = this.playerInfo.rotation;
		float num = (float)(this.playerInfo.isFacingRight ? 1 : -1);
		base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * num, base.transform.localScale.y, base.transform.localScale.z);
		if (!this.playerInfo.isGrounded)
		{
			this.body.selfImposedVelocity = this.body.selfImposedVelocity * (Fix)0.05f;
			this.body.externalVelocity = this.body.externalVelocity * (Fix)0.05f;
		}
		this.animator.beginAnimation(this.animData.GetAnimation("charge"));
	}

	// Token: 0x060000C3 RID: 195 RVA: 0x000093C8 File Offset: 0x000075C8
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x060000C4 RID: 196 RVA: 0x000093CA File Offset: 0x000075CA
	public override void Init()
	{
	}

	// Token: 0x060000C5 RID: 197 RVA: 0x000093CC File Offset: 0x000075CC
	private void attack()
	{
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("attack"), new Action(this.ExitAbility));
		Vec2 vec = this.getAttackOffset();
		Vec2 vec2;
		if (this.player.AimVector() != Vec2.zero)
		{
			vec2 = this.player.AimVector();
			vec = this.body.position + vec2 * Vec2.Magnitude(vec - this.body.position);
		}
		else
		{
			vec2 = Vec2.NormalizedSafe(vec - this.body.position);
		}
		DPhysicsBox dphysicsBox = FixTransform.InstantiateFixed<DPhysicsBox>(this.swordSwipePrefab, vec);
		dphysicsBox.Initialize();
		dphysicsBox.Scale = this.hurtbox.Scale;
		dphysicsBox.up = vec2;
	}

	// Token: 0x060000C6 RID: 198 RVA: 0x0000949C File Offset: 0x0000769C
	private Vec2 getAttackOffset()
	{
		Vec2 vec = this.localAttackOffset;
		vec.x *= ((base.transform.localScale.x < 0f) ? (-Fix.One) : Fix.One);
		vec = Vec2.ComplexMul(this.body.right, vec);
		Fix s = Fix.Clamp(this.body.fixtrans.Scale / (Fix)3L, Fix.One, (Fix)2L);
		return this.body.position + s * vec;
	}

	// Token: 0x060000C7 RID: 199 RVA: 0x00009548 File Offset: 0x00007748
	private void OnDrawGizmos()
	{
		Vec2 v = this.localAttackOffset;
		Gizmos.DrawWireSphere(base.transform.position + (Vector3)v, 0.5f);
	}

	// Token: 0x060000C8 RID: 200 RVA: 0x0000957C File Offset: 0x0000777C
	private void ExitAbility()
	{
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x060000C9 RID: 201 RVA: 0x00009598 File Offset: 0x00007798
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (!this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012) && !this.hasAttacked)
		{
			this.attack();
			this.hasAttacked = true;
		}
		this.physics.AddGravityFactor();
		this.physics.Move(Vec2.zero, SimDeltaTime, false);
	}

	// Token: 0x04000125 RID: 293
	private PlayerInfo playerInfo;

	// Token: 0x04000126 RID: 294
	private Player player;

	// Token: 0x04000127 RID: 295
	private SpriteRenderer spriteRen;

	// Token: 0x04000128 RID: 296
	private PlayerPhysics physics;

	// Token: 0x04000129 RID: 297
	private PlayerBody body;

	// Token: 0x0400012A RID: 298
	private Ability ability;

	// Token: 0x0400012B RID: 299
	private SpriteAnimator animator;

	// Token: 0x0400012C RID: 300
	private DPhysicsBox hurtbox;

	// Token: 0x0400012D RID: 301
	public AnimationData animData;

	// Token: 0x0400012E RID: 302
	private bool hasAttacked;

	// Token: 0x0400012F RID: 303
	public Vec2 localAttackOffset;

	// Token: 0x04000130 RID: 304
	[SerializeField]
	private DPhysicsBox swordSwipePrefab;
}
