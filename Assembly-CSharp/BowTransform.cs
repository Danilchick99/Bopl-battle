using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000060 RID: 96
[RequireComponent(typeof(Ability))]
public class BowTransform : MonoUpdatable, IAbilityComponent
{
	// Token: 0x060003B7 RID: 951 RVA: 0x0002923F File Offset: 0x0002743F
	public override void Init()
	{
	}

	// Token: 0x060003B8 RID: 952 RVA: 0x00029241 File Offset: 0x00027441
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x060003B9 RID: 953 RVA: 0x00029244 File Offset: 0x00027444
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.hurtbox = base.GetComponent<DPhysicsBox>();
		this.Arrows = new RingBuffer<BoplBody>(this.maxNumberOfArrows, true);
	}

	// Token: 0x060003BA RID: 954 RVA: 0x000292B4 File Offset: 0x000274B4
	public void OnEnterAbility()
	{
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hurtbox.UpdatePhysicsPositions();
		this.isLoading = false;
		this.loadingFrame = 0;
		this.body.rotation = (Fix)0L;
		this.body.externalVelocity = Vec2.zero;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("transform"), new Action(this.Loading));
		if (!this.playerInfo.isGrounded)
		{
			this.physics.gravity_modifier = (Fix)0.03f;
			this.body.selfImposedVelocity = this.playerInfo.selfImposedVelocity * (Fix)0.1f;
			this.body.externalVelocity = this.playerInfo.externalVelocity * (Fix)0.1f;
		}
		this.inputVector = this.playerInfo.upVector;
		this.releasedButton = false;
		this.hasFired = false;
		this.body.rotation = Fix.Zero;
	}

	// Token: 0x060003BB RID: 955 RVA: 0x00029414 File Offset: 0x00027614
	private void Loading()
	{
		this.isLoading = true;
		this.loadingSound = AudioManager.Get().PlayInterruptable("arrowLoad");
		this.animator.beginAnimThenPlayAnim(this.animData.GetAnimation("load"), this.animData.GetAnimation("loop"), new Action(this.FinishedLoading));
	}

	// Token: 0x060003BC RID: 956 RVA: 0x00029474 File Offset: 0x00027674
	private void FinishedLoading()
	{
		this.loadingFrame = 4;
	}

	// Token: 0x060003BD RID: 957 RVA: 0x00029480 File Offset: 0x00027680
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		this.body.rotation = Fix.Zero;
		this.physics.UnGround(true, false);
		exitInfo.groundedSpeed = this.physics.groundedSpeed;
		exitInfo.isGrounded = this.physics.IsGrounded();
		exitInfo.isFacingRight = (this.inputVector.x >= 0L);
		exitInfo.position = this.body.position;
		exitInfo.externalVelocity = this.body.externalVelocity;
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
		exitInfo.lastSprite = this.spriteRen.sprite;
		exitInfo.radius = this.physics.radius;
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x060003BE RID: 958 RVA: 0x00029560 File Offset: 0x00027760
	private void ExitAbility()
	{
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x060003BF RID: 959 RVA: 0x0002957C File Offset: 0x0002777C
	private void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere((Vector2)this.CurrentFirePoint(), 0.3f);
	}

	// Token: 0x060003C0 RID: 960 RVA: 0x00029598 File Offset: 0x00027798
	private Vec2 CurrentFirePoint()
	{
		return this.body.position + this.FirepointOffset.y * this.body.up * this.body.fixtrans.Scale + this.FirepointOffset.x * this.body.right * this.body.fixtrans.Scale;
	}

	// Token: 0x060003C1 RID: 961 RVA: 0x0002961C File Offset: 0x0002781C
	private void Fire(Vec2 inputVector)
	{
		if (this.isLoading && this.loadingSound.timesPlayed == AudioManager.Get().TimesSoundsPlayed(this.loadingSound))
		{
			this.loadingSound.source.Stop();
		}
		this.isLoading = false;
		this.hasFired = true;
		inputVector = Vec2.Normalized(inputVector);
		this.Shoot(inputVector);
		AudioManager.Get().Play("arrowShoot");
		this.physics.gravity_modifier = Fix.One;
		if (this.physics.IsGrounded())
		{
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("fireGround"), new Action(this.ExitAbility));
			this.body.selfImposedVelocity = -this.physics.getAttachedGround().currentNormal(this.body) * (Fix)((long)this.KnockBack);
			this.physics.UnGround(false, true);
			return;
		}
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("fireAir"), new Action(this.ExitAbility));
		this.body.selfImposedVelocity = -inputVector * (Fix)((long)this.KnockBack);
	}

	// Token: 0x060003C2 RID: 962 RVA: 0x0002975C File Offset: 0x0002795C
	private void Shoot(Vec2 dir)
	{
		Vec2 pos = this.body.position + this.FirepointOffset.x * this.body.right + this.FirepointOffset.y * this.body.up;
		BoplBody boplBody = FixTransform.InstantiateFixed<BoplBody>(this.Arrow, pos, this.body.rotation);
		boplBody.Scale = this.body.fixtrans.Scale;
		Fix fix = Fix.One + (this.body.fixtrans.Scale - Fix.One) / (Fix)2L;
		this.Arrows.Add(boplBody);
		boplBody.GetComponent<IPlayerIdHolder>().SetPlayerId(this.playerInfo.playerId);
		boplBody.GetComponent<SpriteRenderer>().material = this.playerInfo.playerMaterial;
		boplBody.StartVelocity = dir * ((Fix)((long)this.loadingFrame) + Fix.One) * this.ArrowSpeed * fix + this.body.selfImposedVelocity;
		boplBody.GetComponent<Projectile>().DelayedEnableHurtOwner(this.TimeBeforeArrowsHurtOwner * fix / Vec2.Magnitude(boplBody.StartVelocity));
		boplBody.rotation = this.body.rotation;
		this.hasFired = true;
	}

	// Token: 0x060003C3 RID: 963 RVA: 0x000298D0 File Offset: 0x00027AD0
	private void OldUpdate()
	{
		Vec2 v = this.player.AimVector();
		if (Vec2.Magnitude(v) > Constants.DEADZONE && !this.releasedButton)
		{
			this.inputVector = Vec2.Normalized(v);
		}
		if (!this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012) && !this.hasFired)
		{
			this.releasedButton = true;
		}
		if (this.releasedButton && !this.hasFired && (this.loadingFrame > 0 || this.animator.getNumberOfPassedSprites() > 2))
		{
			this.Fire(this.inputVector);
		}
		Debug.DrawRay((Vector2)this.CurrentFirePoint(), (Vector2)Vec2.Normalized(this.inputVector) * 20f);
	}

	// Token: 0x060003C4 RID: 964 RVA: 0x000299A0 File Offset: 0x00027BA0
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.OldUpdate();
		if (this.isLoading && this.loadingFrame < 4)
		{
			this.loadingFrame = this.animator.getNumberOfPassedSprites();
		}
		if (this.physics.IsGrounded() && (Vec2.SqrMagnitude(this.body.selfImposedVelocity) > (Fix)1E-06f || this.physics.getAttachedGround() == null || !this.physics.getAttachedGround().isActiveAndEnabled))
		{
			this.physics.gravity_modifier = (Fix)0.03f;
			this.physics.UnGround(false, true);
		}
		if (!this.physics.IsGrounded())
		{
			this.physics.AddGravityFactor();
			if (this.physics.VelocityBasedRaycasts(true, simDeltaTime) && this.hasFired)
			{
				AbilityExitInfo info = default(AbilityExitInfo);
				this.body.rotation = Fix.Zero;
				info.justlanded = true;
				info.groundedSpeed = this.physics.groundedSpeed;
				info.isGrounded = this.physics.IsGrounded();
				info.isFacingRight = (this.inputVector.x >= 0L);
				info.position = this.body.position;
				info.selfImposedVelocity = this.body.selfImposedVelocity;
				info.externalVelocity = this.body.externalVelocity;
				info.currentlyAttachedGround = this.physics.getAttachedGround();
				info.lastSprite = this.spriteRen.sprite;
				info.groundedLocalPosition = this.physics.LocalPlatformPos;
				info.radius = this.physics.radius;
				this.ability.ExitAbility(info);
			}
		}
		if (this.physics.IsGrounded())
		{
			this.physics.Move(Vec2.zero, simDeltaTime, true);
		}
		if (!this.hasFired)
		{
			this.body.up = this.inputVector;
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

	// Token: 0x040003BF RID: 959
	public Fix RotationSpeed;

	// Token: 0x040003C0 RID: 960
	public Vec2 FirepointOffset;

	// Token: 0x040003C1 RID: 961
	public int KnockBack;

	// Token: 0x040003C2 RID: 962
	public Fix airealControlBlend = (Fix)0.5f;

	// Token: 0x040003C3 RID: 963
	public AnimationData animData;

	// Token: 0x040003C4 RID: 964
	private Vec2 inputVector = new Vec2(Fix.Zero, Fix.One);

	// Token: 0x040003C5 RID: 965
	private PlayerInfo playerInfo;

	// Token: 0x040003C6 RID: 966
	private Player player;

	// Token: 0x040003C7 RID: 967
	private bool hasFired;

	// Token: 0x040003C8 RID: 968
	private SpriteAnimator animator;

	// Token: 0x040003C9 RID: 969
	private SpriteRenderer spriteRen;

	// Token: 0x040003CA RID: 970
	private PlayerBody body;

	// Token: 0x040003CB RID: 971
	private Ability ability;

	// Token: 0x040003CC RID: 972
	private PlayerPhysics physics;

	// Token: 0x040003CD RID: 973
	private DPhysicsBox hurtbox;

	// Token: 0x040003CE RID: 974
	private bool isLoading;

	// Token: 0x040003CF RID: 975
	private int loadingFrame;

	// Token: 0x040003D0 RID: 976
	private InterruptableAudio loadingSound;

	// Token: 0x040003D1 RID: 977
	[SerializeField]
	private BoplBody Arrow;

	// Token: 0x040003D2 RID: 978
	[SerializeField]
	private Fix ArrowSpeed = Fix.One;

	// Token: 0x040003D3 RID: 979
	[SerializeField]
	private int maxNumberOfArrows = 20;

	// Token: 0x040003D4 RID: 980
	private RingBuffer<BoplBody> Arrows;

	// Token: 0x040003D5 RID: 981
	[SerializeField]
	private Fix TimeBeforeArrowsHurtOwner = (Fix)0.3f;

	// Token: 0x040003D6 RID: 982
	private bool releasedButton;

	// Token: 0x040003D7 RID: 983
	public Fix maxSlowMoSpeed = (Fix)9f;
}
