using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200006C RID: 108
public class Machoman : MonoUpdatable, IAbilityComponent
{
	// Token: 0x060003FF RID: 1023 RVA: 0x0002CBA8 File Offset: 0x0002ADA8
	private void Awake()
	{
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.exitInfo = default(AbilityExitInfo);
		this.physics.OnAttachedToGround += this.AirToGround;
		this.animationSpeedContainer = new SpeedContainer();
		this.timeSinceAbilityActivated = new Fix[]
		{
			(Fix)10000L,
			(Fix)10000L,
			(Fix)10000L
		};
		this.hurtbox = base.GetComponent<DPhysicsBox>();
		this.shakeyCam = Camera.main.transform.parent.gameObject.GetComponent<ShakableCamera>();
		this.playerCol = base.GetComponent<PlayerCollision>();
		Updater.RegisterUpdatable(this);
	}

	// Token: 0x06000400 RID: 1024 RVA: 0x0002CCA0 File Offset: 0x0002AEA0
	public void OnEnterAbility()
	{
		this.state = MachoState.transforming;
		this.punchState = PunchState.nothing;
		this.inPunchRecover = false;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("transform"), delegate
		{
			this.physics.enabled = true;
			this.OnNoLongerGrounded(this.spriteRen.sprite);
			this.animationSpeedContainer.UpdateWithBody(this.body);
		});
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hurtbox.UpdatePhysicsPositions();
		this.physics.enabled = false;
		this.physics.UnGround(true, true);
		this.body.selfImposedVelocity = Vec2.zero;
		this.facingRight = this.playerInfo.isFacingRight;
		float num = (float)(this.facingRight ? 1 : -1);
		base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * num, base.transform.localScale.y, base.transform.localScale.z);
		this.body.rotation = Fix.Zero;
		this.animationSpeedContainer.UpdateWithBody(this.body);
		for (int i = 0; i < this.timeSinceAbilityActivated.Length; i++)
		{
			this.timeSinceAbilityActivated[i] = (Fix)1000L;
		}
	}

	// Token: 0x06000401 RID: 1025 RVA: 0x0002CE24 File Offset: 0x0002B024
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		this.body.rotation = Fix.Zero;
		this.physics.UnGround(true, false);
		exitInfo.groundedSpeed = this.physics.groundedSpeed;
		exitInfo.isGrounded = this.physics.IsGrounded();
		exitInfo.position = this.body.position;
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
		exitInfo.lastSprite = this.spriteRen.sprite;
		exitInfo.groundedLocalPosition = this.physics.LocalPlatformPos;
		exitInfo.radius = this.physics.radius;
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x06000402 RID: 1026 RVA: 0x0002CEEC File Offset: 0x0002B0EC
	public override void UpdateSim(Fix SimDeltaTime)
	{
		this.OldUpdate(SimDeltaTime);
		this.playerCol.SetInvulnerable(this.state == MachoState.blocking, 2U);
		if (this.state == MachoState.transforming)
		{
			return;
		}
		if (this.state == MachoState.landIdle)
		{
			Fix speed = this.physics.Speed;
			this.physics.Speed = speed * (Fix)0.5f;
			this.physics.Move(this.player.InputVector(), SimDeltaTime, true);
			this.physics.Speed = speed;
			return;
		}
		if (this.state == MachoState.runLand && this.animator.getNumberOfPassedSprites() <= 3)
		{
			Fix speed2 = this.physics.Speed;
			this.physics.Speed = speed2 * this.LandrunSpeedModifier;
			this.physics.Move(this.player.InputVector(), SimDeltaTime, true);
			this.physics.Speed = speed2;
			return;
		}
		if (this.state == MachoState.blocking)
		{
			this.physics.Move(Vec2.zero, SimDeltaTime, true);
			this.animationSpeedContainer.UpdateWithBody(this.body);
			if (this.physics.IsGrounded())
			{
				this.physics.getAttachedGround().GetGroundBody().AddForceAtPosition(this.ConstantDownForce * Vec2.down, this.body.position, ForceMode2D.Force);
			}
			return;
		}
		if (this.state == MachoState.punch)
		{
			if (!this.inPunchRecover)
			{
				List<RectangleF> list;
				switch (this.punchState)
				{
				case PunchState.punch1:
					list = this.hitboxesPunch1;
					break;
				case PunchState.punch2:
					list = this.hitboxesPunch2;
					break;
				case PunchState.punch3:
					list = this.hitboxesPunch3;
					break;
				default:
					list = null;
					break;
				}
				if (list != null)
				{
					this.BoxCastPunchHitboxes(list);
				}
			}
			if ((this.punchState == PunchState.punch2 || this.punchState == PunchState.punch3) && this.animator.getNumberOfPassedSprites() < 3 && !this.inPunchRecover)
			{
				Fix speed3 = this.physics.Speed;
				this.physics.Speed = speed3 * this.punch2SpeedModifier;
				this.physics.Move(Vec2.right * ((base.transform.localScale.x < 0f) ? (-Fix.One) : Fix.One), SimDeltaTime, true);
				this.physics.Speed = speed3;
			}
			else if (this.punchState == PunchState.punch1 && this.animator.getNumberOfPassedSprites() < 2 && !this.inPunchRecover)
			{
				Fix speed4 = this.physics.Speed;
				this.physics.Speed = speed4 * this.punch1_3speedModifier;
				this.physics.Move(Vec2.right * ((base.transform.localScale.x < 0f) ? (-Fix.One) : Fix.One), SimDeltaTime, true);
				this.physics.Speed = speed4;
			}
			else if (this.inPunchRecover)
			{
				Fix speed5 = this.physics.Speed;
				this.physics.Move(this.player.InputVector(), SimDeltaTime, true);
				this.physics.Speed = speed5;
			}
			else
			{
				Fix speed6 = this.physics.Speed;
				this.physics.Speed = speed6 * this.punch1_3speedModifier;
				this.physics.Move(this.player.InputVector(), SimDeltaTime, true);
				this.physics.Speed = speed6;
			}
			this.animationSpeedContainer.UpdateWithBody(this.body);
			if (this.physics.IsGrounded())
			{
				this.physics.getAttachedGround().GetGroundBody().AddForceAtPosition(this.ConstantDownForce * Vec2.down, this.body.position, ForceMode2D.Force);
			}
			return;
		}
		if (this.physics.IsGrounded())
		{
			this.physics.getAttachedGround().GetGroundBody().AddForceAtPosition(this.ConstantDownForce * Vec2.down, this.body.position, ForceMode2D.Force);
		}
		this.physics.Move(this.player.InputVector(), SimDeltaTime, true);
		this.animationSpeedContainer.UpdateWithBody(this.body);
	}

	// Token: 0x06000403 RID: 1027 RVA: 0x0002D30C File Offset: 0x0002B50C
	private void shakeCamera(float trauma)
	{
		ShakableCamera shakableCamera = this.shakeyCam;
		if (shakableCamera == null)
		{
			return;
		}
		shakableCamera.AddTrauma(trauma);
	}

	// Token: 0x06000404 RID: 1028 RVA: 0x0002D320 File Offset: 0x0002B520
	private void BoxCastPunchHitboxes(List<RectangleF> hitboxes)
	{
		Vec2 v;
		int num;
		switch (this.punchState)
		{
		case PunchState.punch1:
			v = this.body.rotation * Vec2.up;
			num = 2;
			break;
		case PunchState.punch2:
			v = this.body.rotation * Vec2.right * ((base.transform.localScale.x < 0f) ? Fix.One : (-Fix.One));
			num = 1;
			break;
		case PunchState.punch3:
			v = this.body.rotation * Vec2.down;
			num = 3;
			break;
		default:
			v = Vec2.zero;
			num = -1;
			break;
		}
		if (this.animator.getNumberOfPassedSprites() - 1 != num)
		{
			return;
		}
		if (this.punchState == PunchState.punch3 && this.physics.IsGrounded())
		{
			this.physics.getAttachedGround().GetGroundBody().AddForceAtPosition(v * this.downPunchStr, this.body.position - this.body.up * this.physics.radius, ForceMode2D.Force);
			this.shakeCamera(this.downPunchCameraTrauma);
		}
		for (int i = 0; i < hitboxes.Count; i++)
		{
			Vec2 pos = hitboxes[i].pos;
			pos.x *= ((base.transform.localScale.x < 0f) ? (-Fix.One) : Fix.One);
			int num2 = 0;
			for (int j = 0; j < num2; j++)
			{
				if (this.punchedTargets[j].GetInstanceID() != this.hurtbox.GetInstanceID())
				{
					PlayerCollision component = this.punchedTargets[j].GetComponent<PlayerCollision>();
					if (component != null)
					{
						component.killPlayer(this.playerInfo.playerId, true, false, CauseOfDeath.Other);
					}
					else
					{
						BoplBody component2 = this.punchedTargets[j].GetComponent<BoplBody>();
						if (component2 != null && component2.isActiveAndEnabled && (!this.physics.IsGrounded() || component2.gameObject.GetInstanceID() != this.physics.getAttachedGround().ThisGameObject().GetInstanceID()))
						{
							v = Vec2.NormalizedSafe(component2.position - (this.body.position + pos));
							component2.AddForceAtPosition(v * this.punchStr, this.body.position + pos, ForceMode2D.Force);
						}
					}
				}
			}
		}
	}

	// Token: 0x06000405 RID: 1029 RVA: 0x0002D5C0 File Offset: 0x0002B7C0
	private void DebugDrawBox(Rect rect)
	{
		Vector2 v = base.transform.position + base.transform.rotation * new Vector2(rect.xMax * base.transform.localScale.x, rect.yMax);
		Vector2 v2 = base.transform.position + base.transform.rotation * new Vector2(rect.xMin * base.transform.localScale.x, rect.yMax);
		Vector2 v3 = base.transform.position + base.transform.rotation * new Vector2(rect.xMin * base.transform.localScale.x, rect.yMin);
		Vector2 v4 = base.transform.position + base.transform.rotation * new Vector2(rect.xMax * base.transform.localScale.x, rect.yMin);
		Debug.DrawLine(v, v2, Color.green);
		Debug.DrawLine(v2, v3, Color.green);
		Debug.DrawLine(v3, v4, Color.green);
		Debug.DrawLine(v4, v, Color.green);
	}

	// Token: 0x06000406 RID: 1030 RVA: 0x0002D764 File Offset: 0x0002B964
	private Fix RelativeInput()
	{
		Fix result = Fix.Zero;
		if (this.physics.IsGrounded())
		{
			result = Vec2.Dot(this.physics.getAttachedGround().forwardsDirection(this.body), this.player.InputVector());
		}
		else
		{
			result = this.player.HorizontalAxis();
		}
		return result;
	}

	// Token: 0x06000407 RID: 1031 RVA: 0x0002D7BA File Offset: 0x0002B9BA
	private bool CanUseAbility(int i)
	{
		return this.timeSinceAbilityActivated[i] > this.AbilityCooldowns[i] && this.player.CanUseAbilities;
	}

	// Token: 0x06000408 RID: 1032 RVA: 0x0002D7E8 File Offset: 0x0002B9E8
	private void OldUpdate(Fix dTime)
	{
		for (int i = 0; i < this.timeSinceAbilityActivated.Length; i++)
		{
			this.timeSinceAbilityActivated[i] += dTime;
		}
		bool flag = this.player.jumpButton_PressedThisFrame();
		bool flag2 = this.player.AbilityButtonIsDown(0);
		bool flag3 = false;
		this.player.AbilityButtonIsDown(2);
		Fix fix = this.RelativeInput();
		bool flag4 = this.player.InputVector().x != 0L || this.player.InputVector().y != 0L;
		switch (this.state)
		{
		case MachoState.idle:
			if (flag)
			{
				this.Jump();
			}
			else
			{
				if (flag3 && this.CanUseAbility(1))
				{
					this.EnterBlock();
				}
				else if (flag2 && this.CanUseAbility(0))
				{
					this.EnterPunch();
				}
				if (flag4)
				{
					this.state = MachoState.run;
					this.animator.beginAnimation(this.animData.GetAnimation("run"));
				}
			}
			break;
		case MachoState.run:
		{
			Fix x = this.facingRight ? Fix.One : (-Fix.One);
			if (flag)
			{
				this.Jump();
			}
			else if (flag3 && this.CanUseAbility(1))
			{
				this.EnterBlock();
			}
			else if (flag2 && this.CanUseAbility(0))
			{
				this.EnterPunch();
			}
			else if (!flag4)
			{
				this.state = MachoState.idle;
				this.animator.beginAnimation(this.animData.GetAnimation("idle"));
			}
			else if (x * fix < 0L && flag4)
			{
				this.state = MachoState.turn;
				this.animator.beginAnimThenDoAction(this.animData.GetAnimation("turn"), delegate
				{
					this.facingRight = !this.facingRight;
					this.animator.beginAnimation(this.animData.GetAnimation("run"));
					this.state = MachoState.run;
					base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * (float)(this.facingRight ? 1 : -1), base.transform.localScale.y, base.transform.localScale.z);
				});
			}
			break;
		}
		case MachoState.landIdle:
			if (flag)
			{
				this.Jump();
			}
			else if (flag3 && this.CanUseAbility(1))
			{
				this.EnterBlock();
			}
			else if (flag2 && this.CanUseAbility(0))
			{
				this.EnterPunch();
			}
			break;
		case MachoState.air:
			if (flag3 && this.CanUseAbility(1))
			{
				this.EnterBlock();
			}
			break;
		case MachoState.turn:
			if (flag)
			{
				this.Jump();
			}
			else if (flag3 && this.CanUseAbility(1))
			{
				this.EnterBlock();
				this.facingRight = !this.facingRight;
				base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * (float)(this.facingRight ? 1 : -1), base.transform.localScale.y, base.transform.localScale.z);
			}
			else if (flag2 && this.CanUseAbility(0))
			{
				this.facingRight = !this.facingRight;
				base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * (float)(this.facingRight ? 1 : -1), base.transform.localScale.y, base.transform.localScale.z);
				this.EnterPunch();
			}
			else if (!flag4)
			{
				this.state = MachoState.idle;
				this.facingRight = !this.facingRight;
				this.animator.beginAnimation(this.animData.GetAnimation("idle"));
			}
			else if ((this.facingRight ? Fix.One : (-Fix.One)) * fix > 0L && flag4)
			{
				this.state = MachoState.turn;
				this.facingRight = !this.facingRight;
				base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * (float)(this.facingRight ? 1 : -1), base.transform.localScale.y, base.transform.localScale.z);
				this.animator.beginAnimThenDoAction(this.animData.GetAnimation("turn"), delegate
				{
					this.facingRight = !this.facingRight;
					this.animator.beginAnimation(this.animData.GetAnimation("run"));
					this.state = MachoState.run;
					base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * (float)(this.facingRight ? 1 : -1), base.transform.localScale.y, base.transform.localScale.z);
				});
			}
			break;
		case MachoState.runLand:
			if (flag)
			{
				this.Jump();
			}
			else if (flag3 && this.CanUseAbility(1))
			{
				this.EnterBlock();
			}
			else if (flag2 && this.CanUseAbility(0))
			{
				this.EnterPunch();
			}
			else if (!flag4)
			{
				this.state = MachoState.idle;
				this.animator.beginAnimation(this.animData.GetAnimation("idle"));
			}
			else if ((this.facingRight ? Fix.One : (-Fix.One)) * fix < 0L && flag4)
			{
				this.facingRight = !this.facingRight;
			}
			break;
		case MachoState.blocking:
			if (!flag3)
			{
				if (this.physics.IsGrounded())
				{
					this.state = MachoState.idle;
					this.animator.beginAnimation(this.animData.GetAnimation("idle"));
				}
				else
				{
					this.OnNoLongerGrounded(this.spriteRen.sprite);
				}
			}
			break;
		case MachoState.punch:
			if (this.InputBuffer == PunchInputBuffer.nothing && flag2)
			{
				this.InputBuffer = PunchInputBuffer.down;
			}
			else if (this.InputBuffer == PunchInputBuffer.down && !flag2)
			{
				this.InputBuffer = PunchInputBuffer.up;
			}
			else if (this.InputBuffer == PunchInputBuffer.up && flag2)
			{
				this.InputBuffer = PunchInputBuffer.down2;
			}
			if (flag && this.inPunchRecover)
			{
				this.Jump();
				this.InputBuffer = PunchInputBuffer.nothing;
			}
			else if (flag3 && this.CanUseAbility(1) && this.inPunchRecover)
			{
				this.EnterBlock();
			}
			else if (this.inPunchRecover && this.punchState == PunchState.punch1 && (flag2 || this.InputBuffer == PunchInputBuffer.down2))
			{
				this.punchState = PunchState.punch2;
				this.InputBuffer = PunchInputBuffer.nothing;
				this.inPunchRecover = false;
				this.animator.beginAnimThenDoAction(this.animData.GetAnimation("punch2"), delegate
				{
					this.inPunchRecover = true;
					this.animator.beginAnimThenDoAction(this.animData.GetAnimation("recovery2"), delegate
					{
						this.InputBuffer = PunchInputBuffer.nothing;
						this.state = MachoState.idle;
						this.inPunchRecover = false;
						this.animator.beginAnimation(this.animData.GetAnimation("idle"));
					});
				});
			}
			else if (this.inPunchRecover && this.punchState == PunchState.punch2 && (flag2 || this.InputBuffer == PunchInputBuffer.down2))
			{
				this.punchState = PunchState.punch3;
				this.InputBuffer = PunchInputBuffer.nothing;
				this.inPunchRecover = false;
				this.animator.beginAnimThenDoAction(this.animData.GetAnimation("punch3"), delegate
				{
					this.inPunchRecover = true;
					this.animator.beginAnimThenDoAction(this.animData.GetAnimation("recovery3"), delegate
					{
						this.InputBuffer = PunchInputBuffer.nothing;
						this.state = MachoState.idle;
						this.inPunchRecover = false;
						this.animator.beginAnimation(this.animData.GetAnimation("idle"));
					});
				});
			}
			break;
		}
		if (!this.physics.IsGrounded() && flag4)
		{
			this.facingRight = (fix >= 0L);
		}
		base.transform.localScale = new Vector3(Mathf.Abs(base.transform.localScale.x) * (float)(this.facingRight ? 1 : -1), base.transform.localScale.y, base.transform.localScale.z);
	}

	// Token: 0x06000409 RID: 1033 RVA: 0x0002DEEC File Offset: 0x0002C0EC
	private void EnterPunch()
	{
		this.timeSinceAbilityActivated[0] = Fix.Zero;
		this.state = MachoState.punch;
		this.punchState = PunchState.punch1;
		this.InputBuffer = PunchInputBuffer.nothing;
		this.inPunchRecover = false;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("punch1"), delegate
		{
			this.inPunchRecover = true;
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("recovery1"), delegate
			{
				this.state = MachoState.idle;
				this.inPunchRecover = false;
				this.animator.beginAnimation(this.animData.GetAnimation("idle"));
			});
		});
	}

	// Token: 0x0600040A RID: 1034 RVA: 0x0002DF4D File Offset: 0x0002C14D
	private void EnterBlock()
	{
		this.state = MachoState.blocking;
		this.InputBuffer = PunchInputBuffer.nothing;
		this.animator.beginAnimation(this.animData.GetAnimation("block"));
	}

	// Token: 0x0600040B RID: 1035 RVA: 0x0002DF78 File Offset: 0x0002C178
	private void Jump()
	{
		this.body.selfImposedVelocity = Vec2.zero;
		this.physics.Jump();
		AudioManager.Get().Play("slimeJump" + this.player.Id.ToString());
		this.OnNoLongerGrounded(this.animData.GetVelocityMap("air")[0].sprite);
	}

	// Token: 0x0600040C RID: 1036 RVA: 0x0002DFE8 File Offset: 0x0002C1E8
	private void AirToGround(RaycastInformation collision)
	{
		StickyRoundedRectangle component = collision.pp.fixTrans.GetComponent<StickyRoundedRectangle>();
		if (!this.physics.enabled)
		{
			this.physics.enabled = true;
		}
		if (Fix.Abs(this.RelativeInput()) > Constants.DEADZONE)
		{
			this.state = MachoState.runLand;
			this.animator.beginAnimThenPlayAnim(this.animData.GetAnimation("runLand"), this.animData.GetAnimation("run"), delegate()
			{
				this.state = MachoState.run;
			});
		}
		else
		{
			this.state = MachoState.landIdle;
			this.animator.beginAnimThenPlayAnim(this.animData.GetAnimation("land"), this.animData.GetAnimation("idle"), delegate()
			{
				this.state = MachoState.idle;
			});
		}
		component.GetGroundBody().AddForceAtPosition(Vec2.NormalizedSafe(collision.nearPos - this.body.position) * this.forceOnLanding, this.body.position, ForceMode2D.Impulse);
		AudioManager.Get().Play("slimeLand" + this.player.Id.ToString());
		component.currentNormal(this.body).y < 0L;
	}

	// Token: 0x0600040D RID: 1037 RVA: 0x0002E130 File Offset: 0x0002C330
	private void OnNoLongerGrounded(Sprite anticipationFrame)
	{
		this.state = MachoState.air;
		this.animationSpeedContainer.UpdateWithBody(this.body);
		this.animator.beginYSpeedBasedAnimation(this.animData.GetVelocityMap("air"), this.animData.GetAnimation("airLoop"), anticipationFrame, this.animationSpeedContainer);
	}

	// Token: 0x0600040E RID: 1038 RVA: 0x0002E187 File Offset: 0x0002C387
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x0600040F RID: 1039 RVA: 0x0002E189 File Offset: 0x0002C389
	public override void Init()
	{
	}

	// Token: 0x04000476 RID: 1142
	public AnimationData animData;

	// Token: 0x04000477 RID: 1143
	private PlayerInfo playerInfo;

	// Token: 0x04000478 RID: 1144
	private Player player;

	// Token: 0x04000479 RID: 1145
	private AbilityExitInfo exitInfo;

	// Token: 0x0400047A RID: 1146
	private DPhysicsBox hurtbox;

	// Token: 0x0400047B RID: 1147
	private PlayerCollision playerCol;

	// Token: 0x0400047C RID: 1148
	private SpriteAnimator animator;

	// Token: 0x0400047D RID: 1149
	private SpriteRenderer spriteRen;

	// Token: 0x0400047E RID: 1150
	private PlayerBody body;

	// Token: 0x0400047F RID: 1151
	private Ability ability;

	// Token: 0x04000480 RID: 1152
	private PlayerPhysics physics;

	// Token: 0x04000481 RID: 1153
	private MachoState state;

	// Token: 0x04000482 RID: 1154
	private PunchState punchState;

	// Token: 0x04000483 RID: 1155
	private bool inPunchRecover;

	// Token: 0x04000484 RID: 1156
	private Fix[] timeSinceAbilityActivated;

	// Token: 0x04000485 RID: 1157
	[SerializeField]
	private List<RectangleF> hitboxesPunch1;

	// Token: 0x04000486 RID: 1158
	[SerializeField]
	private List<RectangleF> hitboxesPunch2;

	// Token: 0x04000487 RID: 1159
	[SerializeField]
	private List<RectangleF> hitboxesPunch3;

	// Token: 0x04000488 RID: 1160
	[SerializeField]
	private Fix[] AbilityCooldowns = new Fix[3];

	// Token: 0x04000489 RID: 1161
	[SerializeField]
	private Fix spawnBounce = (Fix)10f;

	// Token: 0x0400048A RID: 1162
	public Fix LandrunSpeedModifier = (Fix)0.8f;

	// Token: 0x0400048B RID: 1163
	public Fix punch1_3speedModifier = (Fix)0.4f;

	// Token: 0x0400048C RID: 1164
	public Fix punch2SpeedModifier = (Fix)2f;

	// Token: 0x0400048D RID: 1165
	[SerializeField]
	private LayerMask punchableThings;

	// Token: 0x0400048E RID: 1166
	[SerializeField]
	private Fix punchStr = (Fix)100L;

	// Token: 0x0400048F RID: 1167
	[SerializeField]
	private Fix downPunchStr = (Fix)100L;

	// Token: 0x04000490 RID: 1168
	private Collider2D[] punchedTargets = new Collider2D[10];

	// Token: 0x04000491 RID: 1169
	[SerializeField]
	private float downPunchCameraTrauma = 0.3f;

	// Token: 0x04000492 RID: 1170
	private ShakableCamera shakeyCam;

	// Token: 0x04000493 RID: 1171
	[SerializeField]
	private Fix ConstantDownForce = (Fix)10f;

	// Token: 0x04000494 RID: 1172
	private bool facingRight = true;

	// Token: 0x04000495 RID: 1173
	private PunchInputBuffer InputBuffer;

	// Token: 0x04000496 RID: 1174
	[SerializeField]
	private Fix instantJumpTeleportDistance = Fix.One;

	// Token: 0x04000497 RID: 1175
	[SerializeField]
	private Fix forceOnLanding = (Fix)30f;

	// Token: 0x04000498 RID: 1176
	private SpeedContainer animationSpeedContainer;
}
