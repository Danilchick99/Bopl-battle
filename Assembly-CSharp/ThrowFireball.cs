using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200016F RID: 367
public class ThrowFireball : MonoUpdatable, IAbilityComponent
{
	// Token: 0x06000C7B RID: 3195 RVA: 0x000753F4 File Offset: 0x000735F4
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.hurtbox = base.GetComponent<DPhysicsBox>();
	}

	// Token: 0x06000C7C RID: 3196 RVA: 0x00075450 File Offset: 0x00073650
	public void OnEnterAbility()
	{
		this.exitVelocity = Vec2.zero;
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hurtbox.UpdatePhysicsPositions();
		bool flag = Vec2.Dot(this.player.AimVector(), this.body.right) <= 0L;
		int num = flag ? -1 : 1;
		base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * (float)num, base.transform.localScale.y, base.transform.localScale.z);
		if (flag)
		{
			this.body.right = -this.player.AimVector();
		}
		else
		{
			this.body.right = this.player.AimVector();
		}
		base.transform.right = (Vector3)this.body.right;
		if (this.physics.IsGrounded())
		{
			this.body.selfImposedVelocity = Vec2.zero;
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("enterAir"), new Action(this.castFireball_air));
			this.isGroundedThrow = true;
			return;
		}
		this.body.selfImposedVelocity = this.playerInfo.selfImposedVelocity * (Fix)0.1f;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("enterAir"), new Action(this.castFireball_air));
		this.isGroundedThrow = false;
	}

	// Token: 0x06000C7D RID: 3197 RVA: 0x00075627 File Offset: 0x00073827
	private void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(base.transform.position + (Vector3)this.localFirePos, 0.5f);
	}

	// Token: 0x06000C7E RID: 3198 RVA: 0x00075650 File Offset: 0x00073850
	private Vec2 firePos()
	{
		int num = (base.transform.localScale.x < 0f) ? -1 : 1;
		return this.body.position + Vec2.ComplexMul(this.body.right, this.localFirePos) * this.player.Scale * (Fix)((long)num);
	}

	// Token: 0x06000C7F RID: 3199 RVA: 0x000756BC File Offset: 0x000738BC
	private void castFireball_air()
	{
		int num = (base.transform.localScale.x < 0f) ? -1 : 1;
		Vec2 pos = this.firePos();
		Projectile projectile = FixTransform.InstantiateFixed<Projectile>(this.fireballPrefab, pos, Fix.Zero);
		projectile.GetComponent<DPhysicsCircle>();
		projectile.PlayerOwnerId = this.player.Id;
		projectile.GetComponent<Fireball>().Initialize(this.body.right * (Fix)((long)num));
		projectile.DelayedEnableHurtOwner(this.timeBeforeEnableHurtOwner);
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("exitAir"), new Action(this.ExitAbility));
	}

	// Token: 0x06000C80 RID: 3200 RVA: 0x0007576C File Offset: 0x0007396C
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.externalVelocity = this.body.externalVelocity;
		exitInfo.isFacingRight = (base.transform.localScale.x >= 0f);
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

	// Token: 0x06000C81 RID: 3201 RVA: 0x00075858 File Offset: 0x00073A58
	private void ExitAbility()
	{
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x06000C82 RID: 3202 RVA: 0x00075874 File Offset: 0x00073A74
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x06000C83 RID: 3203 RVA: 0x00075876 File Offset: 0x00073A76
	public override void Init()
	{
	}

	// Token: 0x06000C84 RID: 3204 RVA: 0x00075878 File Offset: 0x00073A78
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x04000F02 RID: 3842
	public AnimationData animData;

	// Token: 0x04000F03 RID: 3843
	private SpriteAnimator animator;

	// Token: 0x04000F04 RID: 3844
	private SpriteRenderer spriteRen;

	// Token: 0x04000F05 RID: 3845
	private PlayerBody body;

	// Token: 0x04000F06 RID: 3846
	private Ability ability;

	// Token: 0x04000F07 RID: 3847
	private PlayerPhysics physics;

	// Token: 0x04000F08 RID: 3848
	private PlayerInfo playerInfo;

	// Token: 0x04000F09 RID: 3849
	private Player player;

	// Token: 0x04000F0A RID: 3850
	private DPhysicsBox hurtbox;

	// Token: 0x04000F0B RID: 3851
	public Projectile fireballPrefab;

	// Token: 0x04000F0C RID: 3852
	private bool isGroundedThrow;

	// Token: 0x04000F0D RID: 3853
	public Vec2 localFirePos;

	// Token: 0x04000F0E RID: 3854
	public Fix timeBeforeEnableHurtOwner;

	// Token: 0x04000F0F RID: 3855
	private Vec2 exitVelocity;

	// Token: 0x04000F10 RID: 3856
	public Fix DisableGrenadeHitBoxTime = (Fix)0.1f;
}
