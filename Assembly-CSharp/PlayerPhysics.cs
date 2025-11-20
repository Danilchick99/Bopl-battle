using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000D8 RID: 216
[RequireComponent(typeof(IPlayerIdHolder))]
public class PlayerPhysics : MonoUpdatable
{
	// Token: 0x170000B6 RID: 182
	// (get) Token: 0x060007CE RID: 1998 RVA: 0x0005121A File Offset: 0x0004F41A
	// (set) Token: 0x060007CF RID: 1999 RVA: 0x00051222 File Offset: 0x0004F422
	public Fix Speed
	{
		get
		{
			return this.maxSpeed;
		}
		set
		{
			this.maxSpeed = value;
		}
	}

	// Token: 0x170000B7 RID: 183
	// (get) Token: 0x060007D0 RID: 2000 RVA: 0x0005122B File Offset: 0x0004F42B
	// (set) Token: 0x060007D1 RID: 2001 RVA: 0x00051233 File Offset: 0x0004F433
	public Fix groundedSpeed { get; set; }

	// Token: 0x060007D2 RID: 2002 RVA: 0x0005123C File Offset: 0x0004F43C
	public override void Init()
	{
	}

	// Token: 0x060007D3 RID: 2003 RVA: 0x0005123E File Offset: 0x0004F43E
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.groundedSpeed = Fix.Zero;
		this.body = base.GetComponent<PlayerBody>();
		this.playerIdHolder = base.GetComponent<IPlayerIdHolder>();
	}

	// Token: 0x060007D4 RID: 2004 RVA: 0x00051269 File Offset: 0x0004F469
	private void OnDrawGizmosSelected()
	{
		Gizmos.DrawWireSphere(base.transform.position, (float)this.radius);
	}

	// Token: 0x060007D5 RID: 2005 RVA: 0x00051288 File Offset: 0x0004F488
	public void UpdateScale()
	{
		if (this.prevScal != this.body.fixtrans.Scale)
		{
			Fix y = this.body.fixtrans.Scale / this.prevScal;
			this.radius *= y;
			this.prevScal = this.body.fixtrans.Scale;
		}
	}

	// Token: 0x060007D6 RID: 2006 RVA: 0x000512F6 File Offset: 0x0004F4F6
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (this.skipNextUpdate)
		{
			this.skipNextUpdate = false;
			return;
		}
		this.UpdateScale();
		if (!this.isGrounded && this.ApplyGravity)
		{
			this.AddGravityFactor();
			this.VelocityBasedRaycasts(true, simDeltaTime);
		}
	}

	// Token: 0x060007D7 RID: 2007 RVA: 0x0005132D File Offset: 0x0004F52D
	public PlayerBody GetPlayerBody()
	{
		return this.body;
	}

	// Token: 0x060007D8 RID: 2008 RVA: 0x00051338 File Offset: 0x0004F538
	public override void LateUpdateSim(Fix SimDeltaTime)
	{
		if (this.isGrounded && this.attachedGround != null && !this.attachedGround.IsDestroyed)
		{
			this.body.position = this.attachedGround.PositionFromLocalPlayerPos(this.LocalPlatformPos, this.radius);
			if (this.SyncRotationToPlatform)
			{
				this.attachedGround.alignRotation(this.body);
			}
			if (this.body.ropeBody != null && this.body.ropeBody.enabled && this.body.ropeBody.hookHasArrived)
			{
				RopeBody ropeBody = this.body.ropeBody;
				int num = this.body.topAttachment ? 0 : (ropeBody.segmentCount - 1);
				Vec2 v = ropeBody.segment[num] - this.body.position;
				if (!(Vec2.SqrMagnitude(v) < (Fix)0.07))
				{
					this.body.externalVelocity += v * DetPhysics.Get().groundedPlayerRopeStr;
				}
				if (Vec2.Dot(this.attachedGround.currentNormal(this.body), this.body.externalVelocity) > (Fix)30L && !this.cannotBeUngroundedByRopes)
				{
					this.UnGround(true, false);
				}
				ropeBody.segment[num] = this.body.position;
			}
		}
		this.jumpedThisFrame = false;
	}

	// Token: 0x060007D9 RID: 2009 RVA: 0x000514C8 File Offset: 0x0004F6C8
	public void AlignToGround()
	{
		if (this.attachedGround == null)
		{
			return;
		}
		Vec2 position = this.attachedGround.PositionFromLocalPlayerPos(this.LocalPlatformPos, this.radius);
		this.body.position = position;
		this.attachedGround.alignRotation(this.body);
	}

	// Token: 0x060007DA RID: 2010 RVA: 0x0005151C File Offset: 0x0004F71C
	public void AddGravityFactor()
	{
		Fix fix = Constants.isSpaceLevel ? (this.gravity_modifier * (Fix)0.5f) : this.gravity_modifier;
		this.body.selfImposedVelocity += Vec2.down * this.gravity_accel * fix;
		Fix s = this.gravity_accel * fix / this.gravity_maxFallSpeed;
		this.body.selfImposedVelocity += Vec2.down * s * this.body.selfImposedVelocity.y;
	}

	// Token: 0x060007DB RID: 2011 RVA: 0x000515C8 File Offset: 0x0004F7C8
	public bool IsGrounded()
	{
		return this.isGrounded;
	}

	// Token: 0x060007DC RID: 2012 RVA: 0x000515D0 File Offset: 0x0004F7D0
	public void MachoMove(Vec2 inputVector, Fix simDeltaTime, Fix roundedness)
	{
		if (!this.isGrounded)
		{
			this.AirealMovement(inputVector.x, GameTime.FixedDeltaTime(this.playerIdHolder, simDeltaTime));
			this.VelocityBasedRaycasts(true, GameTime.FixedDeltaTime(this.playerIdHolder, simDeltaTime));
			return;
		}
		Fix y = this.maxSpeed;
		Fix value = this.InputGroundAlignment(Vec2.NormalizedSafe(inputVector));
		Fix x = Vec2.Dot(this.getAttachedGround().currentNormal(this.body), inputVector);
		Fix x2 = (Fix.Abs(value) >= Constants.GROUNDALIGNMENTDEADZONE || (x <= 0L && Fix.Abs(value) >= (Fix)0.01f)) ? ((Fix)((long)Fix.Sign(value))) : Fix.Zero;
		if (this.attachedGround != null && x2 == Fix.Zero)
		{
			if (this.attachedGround.isIcePlatform)
			{
				this.groundedSpeed *= this.IcePlatformSlipperyness01;
			}
			else
			{
				this.groundedSpeed *= this.PlatformSlipperyness01;
			}
		}
		else
		{
			this.groundedSpeed = this.incrementTowards(this.groundedSpeed, x2 * y, this.accel, GameTime.FixedDeltaTime(this.playerIdHolder, simDeltaTime));
		}
		if (this.attachedGround == null || this.attachedGround.IsDestroyed || !this.attachedGround.ThisGameObject().activeSelf)
		{
			this.UnGround(true, true);
			return;
		}
		if (this.SyncRotationToPlatform)
		{
			this.attachedGround.alignRotation(this.body);
		}
		Fix y2 = this.attachedGround.externalForceAlongSurface(this.body);
		this.LocalPlatformPos = this.attachedGround.moveAlongSurface(this.body, this.radius, (this.groundedSpeed + y2) * roundedness, GameTime.FixedDeltaTime(this.playerIdHolder.GetPlayerId(), simDeltaTime), this.LocalPlatformPos, ref this.blockableTerrainHitBuffer);
		this.DropPlatformTest();
	}

	// Token: 0x060007DD RID: 2013 RVA: 0x000517C0 File Offset: 0x0004F9C0
	public void Move(Vec2 inputVector, Fix simDeltaTime, bool moveAlongSurface = true)
	{
		if (!this.isGrounded)
		{
			this.AirealMovement(inputVector.x, GameTime.FixedDeltaTime(this.playerIdHolder, simDeltaTime));
			this.VelocityBasedRaycasts(true, GameTime.FixedDeltaTime(this.playerIdHolder, simDeltaTime));
			return;
		}
		Fix y = this.maxSpeed;
		Fix value = this.InputGroundAlignment(Vec2.NormalizedSafe(inputVector));
		Fix x = Vec2.Dot(this.getAttachedGround().currentNormal(this.body), inputVector);
		Fix x2 = (Fix.Abs(value) >= Constants.GROUNDALIGNMENTDEADZONE || (x <= 0L && Fix.Abs(value) >= (Fix)0.01f)) ? ((Fix)((long)Fix.Sign(value))) : Fix.Zero;
		if (this.attachedGround != null && x2 == Fix.Zero)
		{
			if (this.attachedGround.isIcePlatform)
			{
				this.groundedSpeed *= this.IcePlatformSlipperyness01;
			}
			else
			{
				this.groundedSpeed *= this.PlatformSlipperyness01;
			}
		}
		else
		{
			this.groundedSpeed = this.incrementTowards(this.groundedSpeed, x2 * y, this.accel, GameTime.FixedDeltaTime(this.playerIdHolder, simDeltaTime));
		}
		if (this.attachedGround == null || this.attachedGround.IsDestroyed || !this.attachedGround.ThisGameObject().activeSelf)
		{
			this.UnGround(true, true);
			return;
		}
		if (this.SyncRotationToPlatform)
		{
			this.attachedGround.alignRotation(this.body);
		}
		Fix y2 = this.attachedGround.externalForceAlongSurface(this.body);
		if (moveAlongSurface)
		{
			this.LocalPlatformPos = this.attachedGround.moveAlongSurface(this.body, this.radius, this.groundedSpeed + y2, GameTime.FixedDeltaTime(this.playerIdHolder.GetPlayerId(), simDeltaTime), this.LocalPlatformPos, ref this.blockableTerrainHitBuffer);
		}
		this.DropPlatformTest();
	}

	// Token: 0x060007DE RID: 2014 RVA: 0x000519AC File Offset: 0x0004FBAC
	public void DropPlatformTest()
	{
		if (this.attachedGround == null || this.attachedGround.IsDestroyed || !this.attachedGround.ThisGameObject().activeSelf)
		{
			return;
		}
		Fix s;
		if (this.attachedGround.AmIdropped(this.playerIdHolder.GetPlayerId(), out s))
		{
			IAbilityComponent component = base.GetComponent<IAbilityComponent>();
			Vec2 v = this.attachedGround.currentNormal(this.body);
			this.UnGround(true, false);
			this.body.selfImposedVelocity += v * s;
			this.body.position = this.body.position + this.body.selfImposedVelocity / (Fix)100L;
			if (component != null)
			{
				component.ExitAbility(new AbilityExitInfo
				{
					groundedSpeed = Fix.Zero,
					isGrounded = false,
					selfImposedVelocity = this.body.selfImposedVelocity,
					position = this.body.position
				});
			}
		}
	}

	// Token: 0x170000B8 RID: 184
	// (get) Token: 0x060007DF RID: 2015 RVA: 0x00051ABF File Offset: 0x0004FCBF
	// (set) Token: 0x060007E0 RID: 2016 RVA: 0x00051AC7 File Offset: 0x0004FCC7
	public Fix LocalPlatformPos { get; private set; }

	// Token: 0x060007E1 RID: 2017 RVA: 0x00051AD0 File Offset: 0x0004FCD0
	public void MoveAlongCurrentPlatFormSwapIfBlocked(PlayerBody body, Fix radius, Fix groundedSpeed, Fix deltaTime, ref int[] platformHopBuffer)
	{
		Fix zero = Fix.Zero;
		for (int i = 0; i < platformHopBuffer.Length; i++)
		{
			if (platformHopBuffer[i] == -1)
			{
				platformHopBuffer[i] = this.attachedGround.gameObject.GetInstanceID();
				break;
			}
		}
		StickyRoundedRectangle stickyRoundedRectangle;
		this.LocalPlatformPos = this.attachedGround.PlatformHopMove(body, radius, groundedSpeed, deltaTime, this.LocalPlatformPos, ref this.blockableTerrainHitBuffer, ref platformHopBuffer, out stickyRoundedRectangle, out zero);
		if (stickyRoundedRectangle != null)
		{
			this.AttachToGround(stickyRoundedRectangle, this.attachedGround.PositionFromLocalPlayerPos(this.LocalPlatformPos, radius));
			this.MoveAlongCurrentPlatFormSwapIfBlocked(body, radius, zero, deltaTime, ref platformHopBuffer);
		}
	}

	// Token: 0x060007E2 RID: 2018 RVA: 0x00051B6C File Offset: 0x0004FD6C
	public void MoveAlongCurrentPlatForm(Fix simDeltaTime)
	{
		Fix y = this.attachedGround.externalForceAlongSurface(this.body);
		this.body.externalVelocity = Vec2.zero;
		this.LocalPlatformPos = this.attachedGround.moveAlongSurface(this.body, this.radius, Fix.Zero + y, GameTime.FixedDeltaTime(this.playerIdHolder.GetPlayerId(), simDeltaTime), this.LocalPlatformPos, ref this.blockableTerrainHitBuffer);
	}

	// Token: 0x060007E3 RID: 2019 RVA: 0x00051BE0 File Offset: 0x0004FDE0
	public void Jump()
	{
		this.jumpedThisFrame = true;
		Vec2 vec;
		if (this.isGrounded)
		{
			vec = this.attachedGround.currentNormal(this.body);
		}
		else
		{
			vec = Vec2.up;
		}
		Vec2 v = new Vec2(vec.x, Fix.Zero);
		Vec2 v2 = Vec2.up;
		Fix fix = (vec.y + Fix.One) / this.jumpNormalScaleFactor;
		fix = Fix.Min(Fix.One, fix);
		fix = Fix.Max(Fix.Zero, fix);
		v2 *= fix;
		v2 += v * this.jumpExtraXStrength;
		Vec2 v3 = new Vec2(vec.y, -vec.x) * this.groundedSpeed;
		this.body.selfImposedVelocity = v3 * this.jumpKeptMomentum + v2 * this.jumpStrength;
		this.body.position = this.body.position + this.body.selfImposedVelocity * this.extraJumpTeleportMultiplier;
		base.transform.position = (Vector3)this.body.position;
		this.UnGround(true, true);
	}

	// Token: 0x060007E4 RID: 2020 RVA: 0x00051D20 File Offset: 0x0004FF20
	public Fix incrementTowards(Fix currentSpeedx, Fix targetSpeed, Fix acc, Fix fixedDeltaTime)
	{
		if (currentSpeedx * targetSpeed < 0L)
		{
			currentSpeedx = Fix.Zero;
		}
		Fix fix = currentSpeedx + fixedDeltaTime * (Fix)((long)Fix.Sign(targetSpeed)) * acc;
		if (Fix.Abs(fix) > Fix.Abs(targetSpeed))
		{
			fix = targetSpeed;
		}
		return fix;
	}

	// Token: 0x14000003 RID: 3
	// (add) Token: 0x060007E5 RID: 2021 RVA: 0x00051D7C File Offset: 0x0004FF7C
	// (remove) Token: 0x060007E6 RID: 2022 RVA: 0x00051DB4 File Offset: 0x0004FFB4
	public event Action<Fix> OnNoLongerGrounded;

	// Token: 0x060007E7 RID: 2023 RVA: 0x00051DEC File Offset: 0x0004FFEC
	public void UnGround(bool nullRotation = true, bool playSoundEffect = true)
	{
		this.groundedSpeed = Fix.Zero;
		this.isGrounded = false;
		if (this.attachedGround != null)
		{
			Fix s = (Fix)0.05f;
			this.body.position += this.attachedGround.currentNormal(this.body) * s;
		}
		Fix rotation = this.body.rotation;
		if (nullRotation)
		{
			this.body.rotation = Fix.Zero;
			base.transform.rotation = Quaternion.identity;
		}
		if (this.OnNoLongerGrounded != null)
		{
			this.OnNoLongerGrounded(rotation);
		}
		if (playSoundEffect)
		{
			AudioManager.Get().Play("slimeJump" + this.playerIdHolder.GetPlayerId().ToString());
		}
	}

	// Token: 0x060007E8 RID: 2024 RVA: 0x00051EBE File Offset: 0x000500BE
	public StickyRoundedRectangle getAttachedGround()
	{
		return this.attachedGround;
	}

	// Token: 0x060007E9 RID: 2025 RVA: 0x00051EC8 File Offset: 0x000500C8
	public Fix InputGroundAlignment(Vec2 inputVector)
	{
		Vec2 u = (this.attachedGround != null) ? this.attachedGround.forwardsDirection(this.body) : Vec2.right;
		return Vec2.Dot(inputVector, u);
	}

	// Token: 0x060007EA RID: 2026 RVA: 0x00051F04 File Offset: 0x00050104
	public void AirealMovement(Fix inputHorz, Fix simDeltaTime)
	{
		this.body.selfImposedVelocity += new Vec2(inputHorz * this.airAccel, Fix.Zero);
		Fix s = this.airAccel / (this.maxSpeed + this.airAccel);
		this.body.selfImposedVelocity += Vec2.left * s * this.body.selfImposedVelocity.x;
	}

	// Token: 0x060007EB RID: 2027 RVA: 0x00051F90 File Offset: 0x00050190
	public void AddForce(Vec2 force)
	{
		this.body.externalVelocity += force * this.inverseMass01;
	}

	// Token: 0x060007EC RID: 2028 RVA: 0x00051FB4 File Offset: 0x000501B4
	public bool CollisionRaycasts(bool attachToGroundIfHit, Vec2 velocity, Fix simDeltaTime)
	{
		Fix fix = Vec2.Magnitude(velocity);
		Fix speed = fix * GameTime.FixedDeltaTime(this.playerIdHolder, simDeltaTime);
		Vec2 up = this.body.up;
		Vec2 position = this.body.position;
		Vec2 vec = (fix == 0L) ? Vec2.zero : (velocity / fix);
		Vec2 v = new Vec2(-vec.y, vec.x);
		Vec2 pos = position + vec * this.radius;
		Vec2 pos2 = position - v * this.radius;
		Vec2 pos3 = position + v * this.radius;
		RaycastInformation raycastInformation = this.checkForWall(pos, vec, speed);
		if (raycastInformation)
		{
			if (attachToGroundIfHit)
			{
				this.CollideWithGround(raycastInformation, raycastInformation.nearPos);
			}
			return true;
		}
		RaycastInformation raycastInformation2 = this.checkForWall(pos2, vec, speed);
		if (raycastInformation2)
		{
			if (attachToGroundIfHit)
			{
				this.CollideWithGround(raycastInformation2, raycastInformation2.nearPos + v * this.radius);
			}
			return true;
		}
		RaycastInformation raycastInformation3 = this.checkForWall(pos3, vec, speed);
		if (raycastInformation3)
		{
			if (attachToGroundIfHit)
			{
				this.CollideWithGround(raycastInformation3, raycastInformation3.nearPos - v * this.radius);
			}
			return true;
		}
		return false;
	}

	// Token: 0x060007ED RID: 2029 RVA: 0x000520FC File Offset: 0x000502FC
	public Fix accelerateTowards(Fix currentSpeedx, Fix targetSpeed, Fix acc, Fix simDeltaTime)
	{
		Fix y = GameTime.FixedDeltaTime(this.playerIdHolder, simDeltaTime);
		Fix x = (Fix)((long)Fix.Sign(targetSpeed - currentSpeedx));
		Fix fix = currentSpeedx + x * y * acc;
		if (targetSpeed == 0L && currentSpeedx * fix <= 0L)
		{
			return targetSpeed;
		}
		if (x >= 0L && currentSpeedx <= targetSpeed && fix > targetSpeed)
		{
			fix = targetSpeed;
		}
		else if (x < 0L && currentSpeedx >= targetSpeed && fix < targetSpeed)
		{
			fix = targetSpeed;
		}
		return fix;
	}

	// Token: 0x14000004 RID: 4
	// (add) Token: 0x060007EE RID: 2030 RVA: 0x0005219C File Offset: 0x0005039C
	// (remove) Token: 0x060007EF RID: 2031 RVA: 0x000521D4 File Offset: 0x000503D4
	public event Action<RaycastInformation> OnAttachedToGround;

	// Token: 0x060007F0 RID: 2032 RVA: 0x00052209 File Offset: 0x00050409
	private void CollideWithGround(RaycastInformation collision, Vec2 location)
	{
		this.AttachToGround(collision.pp.fixTrans.GetComponent<StickyRoundedRectangle>(), location);
		if (this.OnAttachedToGround != null)
		{
			this.OnAttachedToGround(collision);
		}
	}

	// Token: 0x060007F1 RID: 2033 RVA: 0x00052238 File Offset: 0x00050438
	public void ApplyOffset(Vec2 offset)
	{
		if (offset == Vec2.zero)
		{
			return;
		}
		if (this.attachedGround != null)
		{
			this.body.position = this.attachedGround.PositionFromLocalPlayerPos(this.LocalPlatformPos, this.radius);
			this.LocalPlatformPos = this.attachedGround.LocalPlayerPosFromPos(this.body.position + offset, this.radius);
			return;
		}
		this.body.position += offset;
	}

	// Token: 0x060007F2 RID: 2034 RVA: 0x000522C4 File Offset: 0x000504C4
	public void AttachToGround(StickyRoundedRectangle wall, Vec2 location)
	{
		this.attachedGround = wall;
		this.isGrounded = true;
		this.groundedSpeed = Vec2.Cross(this.body.selfImposedVelocity, this.attachedGround.currentNormal(this.body));
		this.LocalPlatformPos = this.attachedGround.LocalPlayerPosFromPos(location, this.radius);
		Vec2 vec = this.attachedGround.PositionFromLocalPlayerPos(this.LocalPlatformPos, this.radius);
		this.body.position = vec;
		this.body.selfImposedVelocity = Vec2.zero;
		this.body.externalVelocity = Vec2.zero;
		this.body.transform.position = (Vector3)vec;
		this.attachedGround.alignRotation(this.body);
	}

	// Token: 0x060007F3 RID: 2035 RVA: 0x0005238C File Offset: 0x0005058C
	private RaycastInformation checkForWall(Vec2 pos, Vec2 dir, Fix speed)
	{
		RaycastInformation raycastInformation = DetPhysics.Get().RaycastToClosestRoundedRect(pos, dir, speed);
		(Fix)10L;
		Debug.DrawLine((Vector3)pos, (Vector3)(pos + speed * dir), Color.cyan);
		Debug.DrawLine((Vector3)pos, (Vector3)raycastInformation.nearPos, Color.green);
		return raycastInformation;
	}

	// Token: 0x060007F4 RID: 2036 RVA: 0x000523EE File Offset: 0x000505EE
	public bool VelocityBasedRaycasts(bool attachToGroundIfHit, Fix simDeltaTime)
	{
		return this.CollisionRaycasts(attachToGroundIfHit, this.body.Velocity, simDeltaTime);
	}

	// Token: 0x060007F5 RID: 2037 RVA: 0x00052404 File Offset: 0x00050604
	public void SyncPhysicsTo(PlayerInfo playerInfo)
	{
		this.isGrounded = playerInfo.isGrounded;
		this.UpdateScale();
		if (this.isGrounded)
		{
			this.attachedGround = playerInfo.currentlyAttachedGround;
			this.isGrounded = true;
			this.LocalPlatformPos = playerInfo.groundedLocalPosition;
			this.body.position = this.attachedGround.PositionFromLocalPlayerPos(this.LocalPlatformPos, this.radius);
			base.transform.position = (Vector3)this.body.position;
			this.body.selfImposedVelocity = Vec2.zero;
			this.body.externalVelocity = playerInfo.externalVelocity;
			this.groundedSpeed = playerInfo.groundedSpeed;
			this.attachedGround.alignRotation(this.body);
			return;
		}
		this.body.externalVelocity = playerInfo.externalVelocity;
		this.body.selfImposedVelocity = playerInfo.selfImposedVelocity;
		this.body.position = playerInfo.position;
		base.transform.position = (Vector3)playerInfo.position;
		this.body.rotation = Fix.Zero;
		base.transform.rotation = Quaternion.identity;
		this.attachedGround = null;
		this.groundedSpeed = Fix.Zero;
	}

	// Token: 0x060007F6 RID: 2038 RVA: 0x00052544 File Offset: 0x00050744
	public void SyncPhysicsTo(AbilityExitInfo exitInfo)
	{
		this.isGrounded = exitInfo.isGrounded;
		this.UpdateScale();
		if (this.isGrounded && exitInfo.currentlyAttachedGround != null && exitInfo.currentlyAttachedGround.rr != null && !exitInfo.currentlyAttachedGround.IsDestroyed)
		{
			this.groundedSpeed = exitInfo.groundedSpeed;
			this.attachedGround = exitInfo.currentlyAttachedGround;
			this.isGrounded = true;
			Vec2 vec = this.attachedGround.PositionFromLocalPlayerPos(exitInfo.groundedLocalPosition, exitInfo.radius);
			this.LocalPlatformPos = this.attachedGround.LocalPlayerPosFromPos(vec, this.radius);
			this.body.position = vec;
			this.body.externalVelocity = exitInfo.externalVelocity;
			this.body.selfImposedVelocity = Vec2.zero;
			this.body.transform.position = (Vector3)exitInfo.position;
			this.attachedGround.alignRotation(this.body);
			return;
		}
		this.body.externalVelocity = exitInfo.externalVelocity;
		this.body.selfImposedVelocity = exitInfo.selfImposedVelocity;
		this.body.position = exitInfo.position;
		this.body.transform.position = (Vector3)exitInfo.position;
		this.attachedGround = null;
		this.groundedSpeed = Fix.Zero;
		this.body.rotation = Fix.Zero;
		base.transform.rotation = Quaternion.identity;
	}

	// Token: 0x040009FF RID: 2559
	private PlayerBody body;

	// Token: 0x04000A00 RID: 2560
	[SerializeField]
	private Fix maxSpeed = (Fix)19L;

	// Token: 0x04000A01 RID: 2561
	public Fix jumpStrength = (Fix)30L;

	// Token: 0x04000A02 RID: 2562
	public Fix accel = (Fix)180L;

	// Token: 0x04000A03 RID: 2563
	public Fix radius = (Fix)0.76f;

	// Token: 0x04000A04 RID: 2564
	private bool isGrounded;

	// Token: 0x04000A05 RID: 2565
	public LayerMask collisionMask = 2048;

	// Token: 0x04000A06 RID: 2566
	public Fix gravity_accel = (Fix)1.6f;

	// Token: 0x04000A07 RID: 2567
	public Fix gravity_maxFallSpeed = (Fix)27f;

	// Token: 0x04000A08 RID: 2568
	public Fix gravity_modifier = (Fix)1f;

	// Token: 0x04000A0A RID: 2570
	private StickyRoundedRectangle attachedGround;

	// Token: 0x04000A0B RID: 2571
	private IPlayerIdHolder playerIdHolder;

	// Token: 0x04000A0C RID: 2572
	[SerializeField]
	private bool ApplyGravity = true;

	// Token: 0x04000A0D RID: 2573
	[SerializeField]
	private bool SyncRotationToPlatform = true;

	// Token: 0x04000A0E RID: 2574
	private Fix prevScal = Fix.One;

	// Token: 0x04000A0F RID: 2575
	[NonSerialized]
	public bool skipNextUpdate;

	// Token: 0x04000A10 RID: 2576
	public bool cannotBeUngroundedByRopes;

	// Token: 0x04000A11 RID: 2577
	private Fix IcePlatformSlipperyness01 = (Fix)0.87f;

	// Token: 0x04000A12 RID: 2578
	private Fix PlatformSlipperyness01 = (Fix)0.5f;

	// Token: 0x04000A13 RID: 2579
	private int[] phb = new int[10];

	// Token: 0x04000A15 RID: 2581
	private RaycastHit2D[] blockableTerrainHitBuffer = new RaycastHit2D[20];

	// Token: 0x04000A16 RID: 2582
	public Fix jumpExtraXStrength = (Fix)0.6f;

	// Token: 0x04000A17 RID: 2583
	public Fix jumpKeptMomentum = (Fix)0.65f;

	// Token: 0x04000A18 RID: 2584
	public Fix jumpNormalScaleFactor = Fix.One;

	// Token: 0x04000A19 RID: 2585
	public Fix extraJumpTeleportMultiplier = (Fix)0.02f;

	// Token: 0x04000A1A RID: 2586
	[HideInInspector]
	public bool jumpedThisFrame;

	// Token: 0x04000A1C RID: 2588
	public Fix airAccel = (Fix)10L;

	// Token: 0x04000A1D RID: 2589
	public Fix inverseMass01 = (Fix)35L;
}
