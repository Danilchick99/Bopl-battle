using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000079 RID: 121
public class Roll : MonoUpdatable, IAbilityComponent
{
	// Token: 0x060004A1 RID: 1185 RVA: 0x00035828 File Offset: 0x00033A28
	public void OnScaleChanged(Fix scaleMultiplier)
	{
		if (this.particle != null)
		{
			this.particle.transform.localScale = new Vector3(base.transform.localScale.x, base.transform.localScale.y, 1f);
		}
	}

	// Token: 0x060004A2 RID: 1186 RVA: 0x0003587D File Offset: 0x00033A7D
	public override void Init()
	{
	}

	// Token: 0x060004A3 RID: 1187 RVA: 0x00035880 File Offset: 0x00033A80
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.hurtBox = base.GetComponent<DPhysicsCircle>();
		this.ability = base.GetComponent<Ability>();
		this.playerPhysics = base.GetComponent<PlayerPhysics>();
		this.rollAnimator = this.rollWave.GetComponent<SpriteAnimator>();
		this.destroyOutsideScene = base.GetComponent<DestroyIfOutsideSceneBounds>();
		this.playerCol = base.GetComponent<PlayerCollision>();
	}

	// Token: 0x060004A4 RID: 1188 RVA: 0x00035904 File Offset: 0x00033B04
	private void SpawnParticleTrails()
	{
		this.particle = UnityEngine.Object.Instantiate<ParticleSystem>(this.DashTrailPrefab);
		this.particle.transform.localScale = new Vector3(base.transform.localScale.x, base.transform.localScale.y, 1f);
		Color color = this.spriteRen.material.GetColor("_ShadowColor");
		Color b = (Color.white * 0.5f - color * 0.5f) * 2f;
		float num;
		float s;
		float v;
		Color.RGBToHSV(color, out num, out s, out v);
		b = Color.HSVToRGB((num + 0.5f) % 1f, s, v);
		ParticleSystem.ColorOverLifetimeModule colorOverLifetime = this.particle.colorOverLifetime;
		Gradient gradient = new Gradient();
		GradientColorKey gradientColorKey = new GradientColorKey(Color.Lerp(color, b, 0.65f), 0f);
		GradientColorKey gradientColorKey2 = new GradientColorKey(color, 0.167f);
		GradientColorKey gradientColorKey3 = new GradientColorKey(Color.black, 1f);
		gradient.SetKeys(new GradientColorKey[]
		{
			gradientColorKey,
			gradientColorKey2,
			gradientColorKey3
		}, new GradientAlphaKey[0]);
		colorOverLifetime.color = gradient;
		FollowTransform component = this.particle.gameObject.GetComponent<FollowTransform>();
		if (component)
		{
			component.Leader = base.transform;
		}
		component.Init();
	}

	// Token: 0x060004A5 RID: 1189 RVA: 0x00035A74 File Offset: 0x00033C74
	public void OnEnterAbility()
	{
		this.playerCol.isSquishable = true;
		this.spriteRen.enabled = true;
		this.secondsCharged = (Fix)0L;
		this.waitingToRelease = false;
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.slimeTrail.material = this.playerInfo.playerMaterial;
		this.movingRight = this.playerInfo.isFacingRight;
		this.body.rotation = this.playerInfo.rotation;
		this.isCharging = true;
		this.isShortJumping = false;
		this.hasCharged = false;
		this.jumpButtonHasBeenUp = false;
		this.topSpeed = (Fix)0L;
		this.groundedSpeed = (Fix)0L;
		this.timeSinceRelease = (Fix)0L;
		this.animator.beginAnimThenPlayAnim(this.animData.GetAnimation("startup"), this.animData.GetAnimation("loop"));
		this.rollAnimator.beginAnimation(this.animData.GetAnimation("wave"));
		AudioManager.Get().Play("rollCharge");
		this.player.Rumble(Rumble.BuildTension);
		this.playerPhysics.SyncPhysicsTo(this.playerInfo);
		this.hurtBox.UpdatePhysicsPositions();
		this.body.externalVelocity = this.playerInfo.externalVelocity * (Fix)0.2;
		if (this.playerInfo.isGrounded)
		{
			this.groundAV = this.playerPhysics.getAttachedGround().GetComponent<AnimateVelocity>();
			this.body.selfImposedVelocity = Vec2.zero;
		}
		else
		{
			this.body.selfImposedVelocity = new Vec2(Fix.Zero, this.body.selfImposedVelocity.y);
		}
		this.ability.KillPlayersOnContact = false;
		int num = this.movingRight ? -1 : 1;
		base.transform.localScale = new Vector3(base.transform.localScale.y * (float)num, base.transform.localScale.y, base.transform.localScale.z);
	}

	// Token: 0x060004A6 RID: 1190 RVA: 0x00035CCB File Offset: 0x00033ECB
	private void syncTrailMaterials(Material playerMat, Material trailMat)
	{
		trailMat.SetColor("_ShadowColor", playerMat.GetColor("_ShadowColor"));
	}

	// Token: 0x060004A7 RID: 1191 RVA: 0x00035CE4 File Offset: 0x00033EE4
	private void ExitAbility()
	{
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x060004A8 RID: 1192 RVA: 0x00035D00 File Offset: 0x00033F00
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		if (this.player.RumbleState == Rumble.BuildTension)
		{
			this.player.Rumble(Rumble.None);
		}
		this.groundAV = null;
		this.secondsCharged = (Fix)0L;
		this.waitingToRelease = true;
		this.body.rotation = (Fix)0L;
		exitInfo.groundedSpeed = Vec2.Magnitude(this.body.Velocity);
		exitInfo.isGrounded = this.playerPhysics.IsGrounded();
		exitInfo.isFacingRight = this.playerInfo.isFacingRight;
		exitInfo.radius = this.playerPhysics.radius;
		if (this.playerPhysics.IsGrounded())
		{
			Vec2 v = this.playerPhysics.getAttachedGround().currentNormal(this.body);
			exitInfo.position = this.body.position - v * this.PlayerAbilityRadiusDiff();
			exitInfo.currentlyAttachedGround = this.playerPhysics.getAttachedGround();
			exitInfo.groundedLocalPosition = this.playerPhysics.LocalPlatformPos;
		}
		else
		{
			exitInfo.position = this.body.position;
		}
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.externalVelocity = this.body.externalVelocity;
		exitInfo.lastSprite = this.spriteRen.sprite;
		if (this.particle != null)
		{
			this.particle.Play();
			this.particle.Stop();
		}
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x060004A9 RID: 1193 RVA: 0x00035E86 File Offset: 0x00034086
	private Fix PlayerAbilityRadiusDiff()
	{
		return this.playerPhysics.radius - this.playerInfo.radius;
	}

	// Token: 0x060004AA RID: 1194 RVA: 0x00035EA4 File Offset: 0x000340A4
	private void Move(Fix speed, Fix simDeltaTime)
	{
		for (int i = 0; i < this.extraHurtBoxesPos.Length; i++)
		{
			this.extraHurtBoxesEnabled[i] = false;
		}
		for (int j = 0; j < this.platformHopBuffer.Length; j++)
		{
			this.platformHopBuffer[j] = -1;
		}
		if (this.isCharging)
		{
			this.playerPhysics.Move(Vec2.zero, simDeltaTime, true);
			return;
		}
		int num = (int)((long)(Fix.Abs(speed) * GameTime.FixedDeltaTime(this.player.Id, GameTime.FixedTimeStep) * this.MoveCollisionDensity / this.hurtBox.radius)) + 1;
		Fix y = (Fix)((long)num) + (Fix)1L;
		Fix fix = (Fix)1L / y * speed;
		Vec2 position = this.body.position;
		float t = (float)GameTime.FixedDeltaTime(this.player.Id, GameTime.FixedTimeStep) / (float)num;
		if (this.playerPhysics.getAttachedGround() == null || this.playerPhysics.getAttachedGround().IsDestroyed)
		{
			this.playerPhysics.DropPlatformTest();
			return;
		}
		for (int k = 1; k < num; k++)
		{
			this.playerPhysics.MoveAlongCurrentPlatFormSwapIfBlocked(this.body, this.playerPhysics.radius, fix, GameTime.FixedDeltaTime(this.player.Id, GameTime.FixedTimeStep), ref this.platformHopBuffer);
			Vec2 vec = this.playerPhysics.getAttachedGround().PositionFromLocalPlayerPos(this.playerPhysics.LocalPlatformPos, this.playerPhysics.radius);
			if (k <= this.extraHurtBoxesPos.Length)
			{
				this.extraHurtBoxesPos[k - 1] = vec;
				this.extraHurtBoxesEnabled[k - 1] = true;
			}
			if (this.particle != null)
			{
				this.particle.transform.position = (Vector3)vec;
				this.particle.Simulate(t, false, false, false);
			}
		}
		this.playerPhysics.MoveAlongCurrentPlatFormSwapIfBlocked(this.body, this.playerPhysics.radius, fix, GameTime.FixedDeltaTime(this.player.Id, GameTime.FixedTimeStep), ref this.platformHopBuffer);
		if (this.particle != null)
		{
			this.particle.transform.position = (Vector3)this.playerPhysics.getAttachedGround().PositionFromLocalPlayerPos(this.playerPhysics.LocalPlatformPos, this.playerPhysics.radius);
			this.particle.Simulate(t, false, false, false);
		}
		this.playerPhysics.AlignToGround();
		for (int l = 0; l < this.extraHurtBoxesPos.Length; l++)
		{
			Vec2 v = this.extraHurtBoxesPos[l];
			Debug.DrawRay((Vector3)v, Vector2.up * (float)this.hurtBox.radius, Color.red);
			Debug.DrawRay((Vector3)v, Vector2.down * (float)this.hurtBox.radius, Color.red);
			Debug.DrawRay((Vector3)v, Vector2.right * (float)this.hurtBox.radius, Color.red);
			Debug.DrawRay((Vector3)v, Vector2.left * (float)this.hurtBox.radius, Color.red);
		}
		this.CollideExtraHurtBoxes();
		this.playerPhysics.DropPlatformTest();
	}

	// Token: 0x060004AB RID: 1195 RVA: 0x00036244 File Offset: 0x00034444
	private void CollideExtraHurtBoxes()
	{
		Fix radius = this.hurtBox.radius;
		Circle circle = new Circle
		{
			center = this.hurtBox.position,
			radius = radius,
			layer = base.gameObject.layer
		};
		for (int i = 0; i < this.extraHurtBoxesPos.Length; i++)
		{
			if (!this.extraHurtBoxesEnabled[i])
			{
				return;
			}
			Vec2 vec = this.extraHurtBoxesPos[i];
			int num = DetPhysics.Get().CircleCastAll(vec, radius, this.collidesWith, ref this.collidersBuffer);
			circle.center = this.extraHurtBoxesPos[i];
			Vec2 center = circle.center;
			Debug.DrawRay((Vector3)center, Vector2.up * (float)radius, Color.red);
			Debug.DrawRay((Vector3)center, Vector2.down * (float)radius, Color.red);
			Debug.DrawRay((Vector3)center, Vector2.right * (float)radius, Color.red);
			Debug.DrawRay((Vector3)center, Vector2.left * (float)radius, Color.red);
			for (int j = 0; j < num; j++)
			{
				CollisionInformation collision = new CollisionInformation
				{
					collider = circle,
					colliderImpactVelocity = this.body.Velocity,
					colliderPP = this.hurtBox.GetPhysicsParent(),
					contactPoint = center,
					layer = base.gameObject.layer,
					pp = this.collidersBuffer[j]
				};
				this.collidersBuffer[j].collisionCallback.OnCollide(collision);
			}
			if (this.hurtBox == null || this.hurtBox.IsDestroyed)
			{
				return;
			}
			Vec2 position = this.hurtBox.position;
			for (int k = 0; k < num; k++)
			{
				circle.center = this.collidersBuffer[k].fixTrans.position;
				circle.layer = this.collidersBuffer[k].fixTrans.gameObject.layer;
				CollisionInformation colInfo = new CollisionInformation
				{
					collider = circle,
					colliderImpactVelocity = -this.body.Velocity,
					colliderPP = this.collidersBuffer[k],
					contactPoint = center,
					layer = circle.layer,
					pp = this.hurtBox.GetPhysicsParent()
				};
				this.hurtBox.position = vec;
				this.hurtBox.OnCollide(colInfo);
			}
			this.hurtBox.position = position;
		}
	}

	// Token: 0x060004AC RID: 1196 RVA: 0x00036548 File Offset: 0x00034748
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (!this.player.JumpButton_isDown())
		{
			this.jumpButtonHasBeenUp = true;
		}
		this.OldUpdate(simDeltaTime);
		if (!this.IsEnabled())
		{
			return;
		}
		if (this.playerPhysics.IsGrounded())
		{
			Vec2 v = this.playerPhysics.getAttachedGround().forwardsDirection(this.body);
			v *= (Fix)(this.movingRight ? 1L : -1L);
			if (this.isCharging)
			{
				this.groundedSpeed = Fix.Zero;
				v *= (Fix)(-1L);
			}
			else
			{
				this.groundedSpeed = Fix.Clamp01(this.speedCurve.Evaluate(this.timeSinceRelease / this.dashTime)) * this.topSpeed;
			}
			this.groundedSpeed *= (Fix)(this.movingRight ? 1L : -1L);
			return;
		}
		if (!this.isCharging && !this.isShortJumping)
		{
			this.playerPhysics.AirealMovement((Fix)(this.movingRight ? 1L : -1L), simDeltaTime);
		}
		this.playerPhysics.AddGravityFactor();
		if (this.playerPhysics.VelocityBasedRaycasts(true, simDeltaTime) && this.isShortJumping)
		{
			this.ExitAbility(new AbilityExitInfo
			{
				justlanded = true
			});
			return;
		}
		if (this.isShortJumping && this.body.selfImposedVelocity.y < 0L)
		{
			this.ExitAbility();
			return;
		}
	}

	// Token: 0x060004AD RID: 1197 RVA: 0x000366C4 File Offset: 0x000348C4
	private void OldUpdate(Fix simDeltaTime)
	{
		if (this.playerPhysics.IsGrounded() && (this.playerPhysics.getAttachedGround() == null || !this.playerPhysics.getAttachedGround().ThisGameObject().activeInHierarchy))
		{
			this.playerPhysics.UnGround(true, true);
			this.ExitAbility();
			return;
		}
		if (this.isCharging)
		{
			this.secondsCharged += GameTime.FixedDeltaTime(this.playerInfo.playerId, simDeltaTime);
			if (this.jumpButtonHasBeenUp && this.player.JumpButton_isDown())
			{
				this.playerPhysics.Jump();
				AudioManager.Get().Play("slimeJump" + this.player.Id.ToString());
				this.ExitAbility();
				return;
			}
		}
		else
		{
			this.timeSinceRelease += GameTime.FixedDeltaTime(this.playerInfo.playerId, simDeltaTime);
			if (this.jumpButtonHasBeenUp && this.player.JumpButton_isDown())
			{
				Vec2 v = this.groundedSpeed * this.body.right;
				this.playerPhysics.UnGround(true, true);
				this.body.selfImposedVelocity = v * (Fix)0.75f;
				this.ExitAbility();
				return;
			}
		}
		if (this.isCharging && !this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012))
		{
			if (this.secondsCharged >= this.chargeTime)
			{
				this.waitingToRelease = true;
				this.body.AttachRope(null, this.body.topAttachment);
			}
			else
			{
				if (this.playerPhysics.IsGrounded())
				{
					this.ExitAbility(new AbilityExitInfo
					{
						justlanded = true
					});
					return;
				}
				this.ShortJump();
			}
		}
		if (this.timeSinceRelease > this.dashTime)
		{
			this.ExitAbility();
			return;
		}
		if (!this.hasCharged && this.secondsCharged >= this.chargeTime && !this.isShortJumping)
		{
			this.hasCharged = true;
			if (this.player.RumbleState == Rumble.BuildTension)
			{
				this.player.Rumble(Rumble.None);
			}
			this.rollAnimator.beginAnimation(this.animData.GetAnimation("bigWave"));
			this.animator.beginAnimation(this.animData.GetAnimation("rollFast"));
			AudioManager.Get().Play("rollReady");
		}
		if (this.waitingToRelease && this.playerPhysics.IsGrounded())
		{
			this.ReleaseDash();
		}
		if (this.playerPhysics.IsGrounded())
		{
			this.Move(this.groundedSpeed, simDeltaTime);
		}
		this.rollWave.SetActive(this.playerPhysics.IsGrounded() && !this.ability.KillPlayersOnContact);
	}

	// Token: 0x060004AE RID: 1198 RVA: 0x00036999 File Offset: 0x00034B99
	private void OnEnable()
	{
		if (!this.waitingToRelease && this.particle != null)
		{
			FollowTransform component = this.particle.GetComponent<FollowTransform>();
			if (component != null)
			{
				component.AlignPositionInstantly();
			}
			this.particle.gameObject.SetActive(true);
		}
	}

	// Token: 0x060004AF RID: 1199 RVA: 0x000369D8 File Offset: 0x00034BD8
	private void OnDestroy()
	{
		if (this.particle != null)
		{
			this.particle.Play();
			this.particle.Stop();
		}
	}

	// Token: 0x060004B0 RID: 1200 RVA: 0x000369FE File Offset: 0x00034BFE
	private void OnDisable()
	{
		if (this.particle != null)
		{
			this.particle.Play();
			this.particle.Stop();
		}
	}

	// Token: 0x060004B1 RID: 1201 RVA: 0x00036A24 File Offset: 0x00034C24
	private void ReleaseDash()
	{
		this.playerCol.IgnoreCollider(this.hurtBox, PlayerCollision.IgnoreColliderInd.roll);
		this.playerCol.isSquishable = false;
		if (this.player.RumbleState == Rumble.BuildTension)
		{
			this.player.Rumble(Rumble.None);
		}
		this.waitingToRelease = false;
		if (this.particle == null)
		{
			this.SpawnParticleTrails();
		}
		else
		{
			this.particle.GetComponent<FollowTransform>().AlignPositionInstantly();
			this.particle.gameObject.SetActive(true);
		}
		this.ability.KillPlayersOnContact = true;
		this.isCharging = false;
		this.topSpeed = this.MaxSpeed;
		this.animator.beginAnimation(this.animData.GetAnimation("ball"));
		AudioManager.Get().Play("rollRelease");
	}

	// Token: 0x060004B2 RID: 1202 RVA: 0x00036AF0 File Offset: 0x00034CF0
	private void ShortJump()
	{
		this.rollWave.SetActive(false);
		this.isCharging = false;
		this.isShortJumping = true;
		Fix jumpStrength = this.playerPhysics.jumpStrength;
		this.playerPhysics.jumpStrength = this.shortJumpStr;
		this.playerPhysics.Jump();
		this.playerPhysics.jumpStrength = jumpStrength;
	}

	// Token: 0x0400058F RID: 1423
	private PlayerInfo playerInfo;

	// Token: 0x04000590 RID: 1424
	private Player player;

	// Token: 0x04000591 RID: 1425
	private bool movingRight;

	// Token: 0x04000592 RID: 1426
	private bool isCharging;

	// Token: 0x04000593 RID: 1427
	private Fix secondsCharged = Fix.Zero;

	// Token: 0x04000594 RID: 1428
	private SpriteAnimator animator;

	// Token: 0x04000595 RID: 1429
	private SpriteRenderer spriteRen;

	// Token: 0x04000596 RID: 1430
	private PlayerBody body;

	// Token: 0x04000597 RID: 1431
	private Ability ability;

	// Token: 0x04000598 RID: 1432
	private DPhysicsCircle hurtBox;

	// Token: 0x04000599 RID: 1433
	private PlayerPhysics playerPhysics;

	// Token: 0x0400059A RID: 1434
	private DestroyIfOutsideSceneBounds destroyOutsideScene;

	// Token: 0x0400059B RID: 1435
	private PlayerCollision playerCol;

	// Token: 0x0400059C RID: 1436
	public Fix maxDuration = (Fix)10L;

	// Token: 0x0400059D RID: 1437
	public Fix MaxSpeed;

	// Token: 0x0400059E RID: 1438
	public Fix MinSpeed;

	// Token: 0x0400059F RID: 1439
	public AnimationCurveFixed speedCurve;

	// Token: 0x040005A0 RID: 1440
	public AnimationCurveFixed trailWidthCurve;

	// Token: 0x040005A1 RID: 1441
	public Fix trailWidthMultiplier = (Fix)0.005f;

	// Token: 0x040005A2 RID: 1442
	public GameObject rollWave;

	// Token: 0x040005A3 RID: 1443
	private SpriteAnimator rollAnimator;

	// Token: 0x040005A4 RID: 1444
	public AnimationData animData;

	// Token: 0x040005A5 RID: 1445
	public Fix chargeTime = (Fix)1L;

	// Token: 0x040005A6 RID: 1446
	public Fix dashTime = (Fix)2L;

	// Token: 0x040005A7 RID: 1447
	private ParticleSystem particle;

	// Token: 0x040005A8 RID: 1448
	public ParticleSystem DashTrailPrefab;

	// Token: 0x040005A9 RID: 1449
	public Fix ParticleLifeTimeAfterExit;

	// Token: 0x040005AA RID: 1450
	public SpriteRenderer slimeTrail;

	// Token: 0x040005AB RID: 1451
	private const string col = "_ShadowColor";

	// Token: 0x040005AC RID: 1452
	private AnimateVelocity groundAV;

	// Token: 0x040005AD RID: 1453
	public AnimationCurveFixed chargingMovement;

	// Token: 0x040005AE RID: 1454
	[SerializeField]
	private Fix MoveCollisionDensity = (Fix)1L;

	// Token: 0x040005AF RID: 1455
	private int[] platformHopBuffer = new int[5];

	// Token: 0x040005B0 RID: 1456
	public LayerMask collidesWith;

	// Token: 0x040005B1 RID: 1457
	private PhysicsParent[] collidersBuffer = new PhysicsParent[10];

	// Token: 0x040005B2 RID: 1458
	private Vec2[] extraHurtBoxesPos = new Vec2[30];

	// Token: 0x040005B3 RID: 1459
	private bool[] extraHurtBoxesEnabled = new bool[30];

	// Token: 0x040005B4 RID: 1460
	[SerializeField]
	private Fix platformTurnSpeed = (Fix)5L;

	// Token: 0x040005B5 RID: 1461
	private bool jumpButtonHasBeenUp;

	// Token: 0x040005B6 RID: 1462
	private bool waitingToRelease;

	// Token: 0x040005B7 RID: 1463
	private bool hasCharged;

	// Token: 0x040005B8 RID: 1464
	private Fix topSpeed = Fix.Zero;

	// Token: 0x040005B9 RID: 1465
	private Fix groundedSpeed = Fix.Zero;

	// Token: 0x040005BA RID: 1466
	private Fix timeSinceRelease = Fix.Zero;

	// Token: 0x040005BB RID: 1467
	private bool isShortJumping;

	// Token: 0x040005BC RID: 1468
	public Fix EarlyReleaseJumpStr;

	// Token: 0x040005BD RID: 1469
	[SerializeField]
	private Fix shortJumpStr = (Fix)10f;
}
