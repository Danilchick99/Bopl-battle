using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200005E RID: 94
public class BlackHoleClap : MonoUpdatable, IAbilityComponent
{
	// Token: 0x0600039E RID: 926 RVA: 0x00027F6D File Offset: 0x0002616D
	public override void Init()
	{
	}

	// Token: 0x0600039F RID: 927 RVA: 0x00027F6F File Offset: 0x0002616F
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x060003A0 RID: 928 RVA: 0x00027F74 File Offset: 0x00026174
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

	// Token: 0x060003A1 RID: 929 RVA: 0x00027FD0 File Offset: 0x000261D0
	public void OnEnterAbility()
	{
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
		if (this.physics.IsGrounded())
		{
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("enter"), new Action(this.Fire));
		}
		else
		{
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("enterAir"), new Action(this.FireAir));
		}
		this.enteredGrounded = this.playerInfo.isGrounded;
	}

	// Token: 0x060003A2 RID: 930 RVA: 0x00028170 File Offset: 0x00026370
	private void Fire()
	{
		this.FireCommon();
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("exit"), new Action(this.Finish));
	}

	// Token: 0x060003A3 RID: 931 RVA: 0x000281A0 File Offset: 0x000263A0
	private void FireCommon()
	{
		Vec2 vec = this.blackholeOffset;
		vec.x *= ((base.transform.localScale.x < 0f) ? (-Fix.One) : Fix.One);
		vec = Vec2.ComplexMul(this.body.right, vec);
		Fix s = Fix.Clamp(this.body.fixtrans.Scale / (Fix)3L, Fix.One, (Fix)2L);
		Vec2 pos = this.body.position + s * vec;
		FixTransform.InstantiateFixed<BlackHole>(this.blackHolePrefab, pos).OwnerId = this.playerInfo.playerId;
		AudioManager.Get().Play("spawnBlackHole");
		this.ability.isCastable = false;
	}

	// Token: 0x060003A4 RID: 932 RVA: 0x00028282 File Offset: 0x00026482
	private void FireAir()
	{
		this.FireCommon();
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("exitAir"), new Action(this.Finish));
	}

	// Token: 0x060003A5 RID: 933 RVA: 0x000282B4 File Offset: 0x000264B4
	private void Finish()
	{
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x060003A6 RID: 934 RVA: 0x000282D0 File Offset: 0x000264D0
	private void Idle()
	{
		this.animator.beginAnimation(this.animData.GetAnimation("idle"));
	}

	// Token: 0x060003A7 RID: 935 RVA: 0x000282F0 File Offset: 0x000264F0
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (!this.physics.IsGrounded())
		{
			if (this.physics.VelocityBasedRaycasts(true, simDeltaTime))
			{
				AbilityExitInfo info = default(AbilityExitInfo);
				this.body.rotation = Fix.Zero;
				info.justlanded = true;
				info.groundedSpeed = this.physics.groundedSpeed;
				info.isGrounded = this.physics.IsGrounded();
				info.isFacingRight = true;
				info.position = this.body.position;
				info.selfImposedVelocity = this.body.selfImposedVelocity;
				info.externalVelocity = this.body.externalVelocity;
				info.currentlyAttachedGround = this.physics.getAttachedGround();
				info.lastSprite = this.spriteRen.sprite;
				info.groundedLocalPosition = this.physics.LocalPlatformPos;
				info.radius = this.physics.radius;
				this.ability.ExitAbility(info);
				return;
			}
		}
		else if (this.physics.getAttachedGround() == null || this.physics.getAttachedGround().IsDestroyed || !this.physics.getAttachedGround().gameObject.activeSelf)
		{
			AbilityExitInfo info2 = default(AbilityExitInfo);
			this.body.rotation = Fix.Zero;
			info2.isGrounded = false;
			info2.isFacingRight = true;
			info2.position = this.body.position;
			info2.selfImposedVelocity = this.body.selfImposedVelocity;
			info2.externalVelocity = this.body.externalVelocity;
			info2.currentlyAttachedGround = null;
			info2.lastSprite = this.spriteRen.sprite;
			info2.radius = this.physics.radius;
			this.ability.ExitAbility(info2);
			return;
		}
		this.physics.Move(Vec2.zero, simDeltaTime, true);
	}

	// Token: 0x060003A8 RID: 936 RVA: 0x000284E0 File Offset: 0x000266E0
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

	// Token: 0x04000394 RID: 916
	[SerializeField]
	private AnimationData animData;

	// Token: 0x04000395 RID: 917
	[SerializeField]
	private Vec2 blackholeOffset;

	// Token: 0x04000396 RID: 918
	[SerializeField]
	private BlackHole blackHolePrefab;

	// Token: 0x04000397 RID: 919
	private PlayerInfo playerInfo;

	// Token: 0x04000398 RID: 920
	private Player player;

	// Token: 0x04000399 RID: 921
	private SpriteAnimator animator;

	// Token: 0x0400039A RID: 922
	private SpriteRenderer spriteRen;

	// Token: 0x0400039B RID: 923
	private PlayerBody body;

	// Token: 0x0400039C RID: 924
	private Ability ability;

	// Token: 0x0400039D RID: 925
	private PlayerPhysics physics;

	// Token: 0x0400039E RID: 926
	private DPhysicsBox hurtbox;

	// Token: 0x0400039F RID: 927
	private bool enteredGrounded;
}
