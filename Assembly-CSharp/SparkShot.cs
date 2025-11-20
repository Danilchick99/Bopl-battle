using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000080 RID: 128
public class SparkShot : MonoUpdatable, IAbilityComponent
{
	// Token: 0x060004EC RID: 1260 RVA: 0x0003AA20 File Offset: 0x00038C20
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.chargeTime = Fix.Zero;
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.hurtbox = base.GetComponent<DPhysicsBox>();
	}

	// Token: 0x060004ED RID: 1261 RVA: 0x0003AA86 File Offset: 0x00038C86
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x060004EE RID: 1262 RVA: 0x0003AA88 File Offset: 0x00038C88
	public void OnEnterAbility()
	{
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hurtbox.UpdatePhysicsPositions();
		this.body.rotation = this.playerInfo.rotation;
		Fix value = (Fix)(this.playerInfo.isFacingRight ? 1L : -1L);
		base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * (float)value, base.transform.localScale.y, base.transform.localScale.z);
		this.player.InSparkShot = true;
		this.player.CustomAimAbilityPosition = this.body.position;
		if (!this.playerInfo.isGrounded)
		{
			this.body.externalVelocity = this.playerInfo.externalVelocity;
			this.body.selfImposedVelocity = this.playerInfo.selfImposedVelocity;
		}
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("enter"), new Action(this.Fire));
		this.state = SparkShot.State.Enter;
		this.sparkBody = null;
		this.chargeTime = Fix.Zero;
		this.enterGrounded = this.playerInfo.isGrounded;
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x0003AC1C File Offset: 0x00038E1C
	private void Fire()
	{
		Vec2 vec = this.body.position;
		vec += Vec2.ComplexMul(new Vec2(this.body.rotation), this.body.fixtrans.Scale * this.projectileOffset);
		this.sparkBody = FixTransform.InstantiateFixed<BoplBody>(this.SparkPrefab, vec, this.body.rotation);
		this.sparkBody.Scale = this.body.fixtrans.Scale;
		this.player.CustomAimAbilityPosition = vec;
		this.sparkBody.StartVelocity = this.projectileStartSpeed * this.body.up;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("enterToIdle"), new Action(this.Idle));
		this.sparkBody.GetComponent<SpriteRenderer>().material = this.playerInfo.playerMaterial;
		this.sparkBody.GetComponent<Item>().OwnerId = this.playerInfo.playerId;
		this.missile = this.sparkBody.GetComponent<Missile>();
		AudioManager.Get().Play("transform1");
	}

	// Token: 0x060004F0 RID: 1264 RVA: 0x0003AD4E File Offset: 0x00038F4E
	private void Idle()
	{
		this.animator.beginAnimation(this.animData.GetAnimation("idle"));
		this.state = SparkShot.State.Idle;
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x0003AD74 File Offset: 0x00038F74
	private void OldUpdate()
	{
		if (GameTime.IsTimeStopped() && !this.player.isProtectedFromTimeStop)
		{
			return;
		}
		if (!this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012) && this.state != SparkShot.State.Enter && this.state != SparkShot.State.Exit)
		{
			this.state = SparkShot.State.Exit;
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("idle"), new Action(this.Finish));
			return;
		}
	}

	// Token: 0x060004F2 RID: 1266 RVA: 0x0003ADF0 File Offset: 0x00038FF0
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.chargeTime += GameTime.FixedDeltaTime(this.playerInfo.playerId, simDeltaTime);
		this.OldUpdate();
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
				this.player.InSparkShot = false;
				this.ability.ExitAbility(info);
				return;
			}
		}
		else if (this.physics.getAttachedGround() == null || !this.physics.getAttachedGround().gameObject.activeSelf)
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
			this.player.InSparkShot = false;
			this.ability.ExitAbility(info2);
			return;
		}
		this.physics.Move(Vec2.zero, simDeltaTime, true);
		if (this.sparkBody != null && !this.sparkBody.IsDestroyed && this.sparkBody.HasBeenInitialized && this.state != SparkShot.State.Exit)
		{
			this.player.CustomAimAbilityPosition = this.sparkBody.position;
			Vec2 vec = this.player.AimVector();
			Vec2 vec2 = Vec2.NormalizedSafe(this.sparkBody.velocity);
			Tools.Angle2(vec2, vec);
			this.missile.Stabilize();
			Fix angleRadians;
			if (Vec2.Cross(vec2, vec) > 0L)
			{
				angleRadians = GameTime.FixedDeltaTime(this.player.Id, simDeltaTime) * this.SparkRotationSpeed;
			}
			else
			{
				angleRadians = -GameTime.FixedDeltaTime(this.player.Id, simDeltaTime) * this.SparkRotationSpeed;
			}
			Vec2 vec3 = Vec2.ComplexMul(this.sparkBody.up, new Vec2(angleRadians));
			if (Vec2.SqrMagnitude(vec) < Constants.DEADZONE * Constants.DEADZONE)
			{
				vec = this.sparkBody.up;
				vec3 = this.sparkBody.up;
			}
			if (Fix.Abs(Vec2.Dot(vec, this.sparkBody.up)) < (Fix)0.8f)
			{
				bool right = Vec2.Cross(vec, this.sparkBody.up) < 0L;
				this.missile.SteerAnimation(right);
			}
			if (Fix.Abs(Vec2.Dot(vec, this.body.up)) > (Fix)0.8f)
			{
				Debug.DrawRay((Vector3)this.body.position, (Vector3)this.body.up, Color.red);
				if (this.state == SparkShot.State.Left)
				{
					this.animator.beginAnimThenDoAction(this.animData.GetAnimation("leftToIdle"), delegate
					{
						this.animator.beginAnimation(this.animData.GetAnimation("idle"));
						this.state = SparkShot.State.Idle;
					});
					this.state = SparkShot.State.InTransition;
				}
				else if (this.state == SparkShot.State.Right)
				{
					this.animator.beginAnimThenDoAction(this.animData.GetAnimation("rightToIdle"), delegate
					{
						this.animator.beginAnimation(this.animData.GetAnimation("idle"));
						this.state = SparkShot.State.Idle;
					});
					this.state = SparkShot.State.InTransition;
				}
			}
			else if (Vec2.Dot(vec, this.body.right) * (Fix)Mathf.Sign(base.transform.localScale.x) > 0L)
			{
				Debug.DrawRay((Vector3)this.body.position, (Vector3)this.body.right, Color.red);
				if (this.state == SparkShot.State.Idle)
				{
					this.animator.beginAnimThenDoAction(this.animData.GetAnimation("idleToRight"), delegate
					{
						this.animator.beginAnimation(this.animData.GetAnimation("right"));
						this.state = SparkShot.State.Right;
					});
					this.state = SparkShot.State.InTransition;
				}
				else if (this.state == SparkShot.State.Left)
				{
					this.animator.beginAnimThenDoAction(this.animData.GetAnimation("leftToIdle"), delegate
					{
						this.animator.beginAnimation(this.animData.GetAnimation("idle"));
						this.state = SparkShot.State.Idle;
					});
					this.state = SparkShot.State.InTransition;
				}
			}
			else
			{
				Debug.DrawRay((Vector3)this.body.position, -this.sparkBody.transform.right, Color.red);
				if (this.state == SparkShot.State.Idle)
				{
					this.animator.beginAnimThenDoAction(this.animData.GetAnimation("idleToLeft"), delegate
					{
						this.animator.beginAnimation(this.animData.GetAnimation("left"));
						this.state = SparkShot.State.Left;
					});
					this.state = SparkShot.State.InTransition;
				}
				else if (this.state == SparkShot.State.Right)
				{
					this.animator.beginAnimThenDoAction(this.animData.GetAnimation("rightToIdle"), delegate
					{
						this.animator.beginAnimation(this.animData.GetAnimation("idle"));
						this.state = SparkShot.State.Idle;
					});
					this.state = SparkShot.State.InTransition;
				}
			}
			this.sparkBody.velocity = vec3 * Vec2.Magnitude(this.sparkBody.velocity);
			this.sparkBody.up = vec3;
		}
	}

	// Token: 0x060004F3 RID: 1267 RVA: 0x0003B3F8 File Offset: 0x000395F8
	private void Finish()
	{
		AbilityExitInfo info = default(AbilityExitInfo);
		this.player.InSparkShot = false;
		this.ExitAbility(info);
	}

	// Token: 0x060004F4 RID: 1268 RVA: 0x0003B424 File Offset: 0x00039624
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
		this.player.InSparkShot = false;
		this.ability.ExitAbility(info);
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x0003B50C File Offset: 0x0003970C
	public override void Init()
	{
	}

	// Token: 0x04000631 RID: 1585
	[SerializeField]
	private AnimationData animData;

	// Token: 0x04000632 RID: 1586
	[SerializeField]
	private BoplBody SparkPrefab;

	// Token: 0x04000633 RID: 1587
	[SerializeField]
	private Explosion ExplosionPrefab;

	// Token: 0x04000634 RID: 1588
	[SerializeField]
	private Vec2 projectileOffset;

	// Token: 0x04000635 RID: 1589
	private BoplBody sparkBody;

	// Token: 0x04000636 RID: 1590
	private Missile missile;

	// Token: 0x04000637 RID: 1591
	private PlayerInfo playerInfo;

	// Token: 0x04000638 RID: 1592
	private Player player;

	// Token: 0x04000639 RID: 1593
	private SpriteAnimator animator;

	// Token: 0x0400063A RID: 1594
	private SpriteRenderer spriteRen;

	// Token: 0x0400063B RID: 1595
	private PlayerBody body;

	// Token: 0x0400063C RID: 1596
	private Ability ability;

	// Token: 0x0400063D RID: 1597
	private PlayerPhysics physics;

	// Token: 0x0400063E RID: 1598
	private DPhysicsBox hurtbox;

	// Token: 0x0400063F RID: 1599
	private SpriteRenderer prefabSpriteRen;

	// Token: 0x04000640 RID: 1600
	private SparkShot.State state;

	// Token: 0x04000641 RID: 1601
	private Fix chargeTime;

	// Token: 0x04000642 RID: 1602
	private bool enterGrounded;

	// Token: 0x04000643 RID: 1603
	public Fix ProjectileScaling = Fix.One;

	// Token: 0x04000644 RID: 1604
	public Fix ChannelCamShake;

	// Token: 0x04000645 RID: 1605
	public Fix AuraMinAlpha = (Fix)0.1f;

	// Token: 0x04000646 RID: 1606
	public Fix AuraMaxAlpha = (Fix)0.8f;

	// Token: 0x04000647 RID: 1607
	public Fix SparkRotationSpeed = (Fix)100L;

	// Token: 0x04000648 RID: 1608
	public Fix projectileStartSpeed = (Fix)15L;

	// Token: 0x02000190 RID: 400
	public enum State
	{
		// Token: 0x04000FF4 RID: 4084
		Enter,
		// Token: 0x04000FF5 RID: 4085
		Idle,
		// Token: 0x04000FF6 RID: 4086
		Right,
		// Token: 0x04000FF7 RID: 4087
		Left,
		// Token: 0x04000FF8 RID: 4088
		InTransition,
		// Token: 0x04000FF9 RID: 4089
		Exit
	}
}
