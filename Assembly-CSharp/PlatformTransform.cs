using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000073 RID: 115
[RequireComponent(typeof(Ability))]
public class PlatformTransform : MonoUpdatable, IAbilityComponent
{
	// Token: 0x0600045F RID: 1119 RVA: 0x000326C4 File Offset: 0x000308C4
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.spriteAnim = base.GetComponent<SpriteAnimator>();
		this.hurtBox = base.GetComponent<DPhysicsCircle>();
		this.playerCol = base.GetComponent<PlayerCollision>();
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x06000460 RID: 1120 RVA: 0x0003272B File Offset: 0x0003092B
	public override void Init()
	{
	}

	// Token: 0x06000461 RID: 1121 RVA: 0x0003272D File Offset: 0x0003092D
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x06000462 RID: 1122 RVA: 0x00032730 File Offset: 0x00030930
	public void OnEnterAbility()
	{
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.body.rotation = (Fix)0L;
		this.ButtonWasDown = true;
		this.fixTrans.position = this.playerInfo.position;
		this.hurtBox.UpdatePhysicsPositions();
		this.state = PlatformTransform.State.Anticipation;
		this.timePassed = (Fix)0L;
		this.hasReleased = false;
		this.expandingWidth = true;
		this.hurtBox.enabled = true;
		this.activeCorner01 = new Vec2((Fix)1L, (Fix)1L);
		this.spriteAnim.beginAnimThenDoAction(this.animData.GetAnimation("Anticipation"), new Action(this.CreatePlatform));
		AudioManager.Get().Play("transform1");
		this.player.InPlatformTransform = true;
		this.player.CustomAimAbilityPosition = this.fixTrans.position;
	}

	// Token: 0x06000463 RID: 1123 RVA: 0x00032858 File Offset: 0x00030A58
	private void CreatePlatform()
	{
		AudioManager.Get().Play("transform2");
		this.hurtBox.enabled = false;
		this.state = PlatformTransform.State.Rotation;
		this.playerCol.isSquishable = false;
		if (this.cursorRenderer == null)
		{
			this.cursorTransform = FixTransform.InstantiateFixed<FixTransform>(this.CursorPrefab, this.fixTrans.position);
			this.cursorRenderer = this.cursorTransform.GetComponent<SpriteRenderer>();
		}
		else
		{
			this.cursorRenderer.enabled = true;
		}
		this.cursorRenderer.enabled = false;
		this.cursorRenderer.material = this.playerInfo.playerMaterial;
		this.StickyRect = FixTransform.InstantiateFixed<StickyRoundedRectangle>(this.platformPrefab, this.fixTrans.position);
		this.StickyRect.rr.Scale = this.fixTrans.Scale;
		this.platform = this.StickyRect.GetComponent<ResizablePlatform>();
		this.AddPlatformToBuffer(this.platform);
		this.platform.GetComponent<DPhysicsRoundedRect>().ManualInit();
		this.StickyRect.GetComponent<SpriteRenderer>().color = this.playerInfo.playerMaterial.GetColor("_ShadowColor");
		this.animVel = this.StickyRect.GetComponent<AnimateVelocity>();
		this.spriteAnim.beginAnimThenDoAction(this.animData.GetAnimation("Enter"), new Action(this.EnterSize));
		this.fixTrans.position = this.StickyRect.GetGroundBody().position;
		Vec2 vec = this.StickyRect.rr.CalcExtents();
		this.ResizePlatform(vec.x, vec.y, this.StickyRect.rr.radius);
		if (GameSessionHandler.SuddenDeathInProgress)
		{
			this.animVel.ActivateSuddenDeath(true, GameSessionHandler.SuddenDeathTimeStamp);
		}
		this.cursorTransform.position = this.fixTrans.position + Vec2.up * this.StickyRect.rr.radius;
		if (this.body.ropeBody != null && this.body.ropeBody.enabled)
		{
			Vec2 closestPoint = this.StickyRect.GetClosestPoint(this.StickyRect.GetGroundBody().position - this.StickyRect.GetGroundBody().up * (Fix)10L);
			RopeAttachment ropeAttachment = FixTransform.InstantiateFixed<RopeAttachment>(this.ropeAttachmentPrefab, closestPoint);
			if (Constants.leveltype == LevelType.grass)
			{
				ropeAttachment.GetComponent<SpriteRenderer>().color = Color.black;
			}
			else
			{
				ropeAttachment.GetComponent<SpriteRenderer>().color = Color.white;
			}
			ropeAttachment.AttachToPlatform(closestPoint, this.StickyRect, this.body.ropeBody, this.body.topAttachment);
			this.body.EnterAbilityClearRope();
		}
	}

	// Token: 0x06000464 RID: 1124 RVA: 0x00032B21 File Offset: 0x00030D21
	private void ResizePlatform(Fix newWidth, Fix newHeight, Fix newRadius)
	{
		this.platform.ResizePlatform(newHeight, newWidth, newRadius, true);
	}

	// Token: 0x06000465 RID: 1125 RVA: 0x00032B34 File Offset: 0x00030D34
	private void AddPlatformToBuffer(ResizablePlatform platform)
	{
		for (int i = 0; i < this.srrBuffer.Length; i++)
		{
			if (this.srrBuffer[i] == null)
			{
				this.srrBuffer[i] = platform;
				return;
			}
		}
		ResizablePlatform resizablePlatform = this.srrBuffer[0];
		this.srrBuffer[0].RemovePlatform();
		for (int j = 0; j < this.srrBuffer.Length - 1; j++)
		{
			this.srrBuffer[j] = this.srrBuffer[j + 1];
		}
		this.srrBuffer[this.srrBuffer.Length - 1] = platform;
	}

	// Token: 0x06000466 RID: 1126 RVA: 0x00032BBD File Offset: 0x00030DBD
	private void EnterSize()
	{
		this.cursorRenderer.enabled = true;
		this.state = PlatformTransform.State.Size;
		this.spriteAnim.beginAnimation(this.animData.GetAnimation("WidthLoop"));
	}

	// Token: 0x06000467 RID: 1127 RVA: 0x00032BED File Offset: 0x00030DED
	public static Vec2 EstimateCursorPosition(Vec2 currentPos, Vec2 aimVector)
	{
		return currentPos + aimVector * PlatformTransform.cursorSensitivity * GameTime.FixedTimeStep;
	}

	// Token: 0x06000468 RID: 1128 RVA: 0x00032C0C File Offset: 0x00030E0C
	public override void UpdateSim(Fix simDeltaTime)
	{
		Fix fix = GameTime.FixedDeltaTime(this.player.Id, simDeltaTime);
		this.inputVector = this.player.AimVector();
		if (this.cursorTransform != null)
		{
			this.player.CustomAimAbilityPosition = this.cursorTransform.position;
		}
		else
		{
			this.player.CustomAimAbilityPosition = this.fixTrans.position;
		}
		if (this.state == PlatformTransform.State.Anticipation)
		{
			this.inputVector = this.player.AimVector();
			bool flag = this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012);
			this.ButtonWasDown = flag;
			if (!flag && !this.hasReleased)
			{
				this.hasReleased = true;
			}
			return;
		}
		if (this.StickyRect == null)
		{
			this.playerCol.killPlayer(Constants.ENVIRONMENTAL_PLAYER_ID, true, true, CauseOfDeath.Accident);
			return;
		}
		if (!this.StickyRect.isActiveAndEnabled)
		{
			this.spriteRen.enabled = false;
			return;
		}
		if (!this.spriteRen.enabled)
		{
			this.spriteRen.enabled = true;
		}
		this.timePassed += GameTime.FixedDeltaTime(this.player.Id, simDeltaTime);
		bool flag2 = this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012);
		if (!flag2 && !this.hasReleased)
		{
			this.hasReleased = true;
		}
		bool buttonWasDown = this.ButtonWasDown;
		Vec2 vec = this.StickyRect.rr.CalcExtents();
		Fix x = vec.x;
		Fix y = vec.y;
		Fix radius = this.StickyRect.rr.radius;
		Fix y2 = this.maxArea * this.StickyRect.rr.Scale;
		switch (this.state)
		{
		case PlatformTransform.State.Rotation:
		{
			Vec2 vec2 = this.player.AimVector();
			Fix y3 = this.EnterScaleAnimation.Evaluate(this.timePassed);
			this.ResizePlatform(vec.x, vec.y, this.StickyRect.rr.Scale * y3);
			if (Vec2.Magnitude(vec2) >= Constants.DEADZONE)
			{
				Vec2 up = Vec2.Slerp(this.StickyRect.rr.up, vec2, simDeltaTime * this.rotationSpeed);
				this.body.up = up;
				this.animVel.homeRotation = this.body.rotation;
				if (this.StickyRect != null)
				{
					this.StickyRect.GetGroundBody().up = up;
				}
			}
			this.body.position = this.StickyRect.rr.position;
			break;
		}
		case PlatformTransform.State.Size:
		{
			this.cursorTransform.position += this.inputVector * PlatformTransform.cursorSensitivity * simDeltaTime;
			Vec2 vec3 = Vec2.ComplexMul(new Vec2(-this.body.rotation), this.cursorTransform.position - this.fixTrans.position);
			Fix fix2 = vec3.x;
			Fix fix3 = vec3.y;
			fix2 = Fix.Min(Fix.Max(fix2, -x - radius), x + radius);
			fix3 = Fix.Min(Fix.Max(fix3, -y - radius), y + radius);
			vec3 = new Vec2(fix2, fix3);
			this.cursorTransform.position = this.fixTrans.position + Vec2.ComplexMul(this.body.right, vec3);
			Fix b = this.MinSize + radius * (Fix)2L;
			Vec2 vec4 = new Vec2(x, y);
			if (vec3.x >= x && x <= this.MinSize)
			{
				this.activeCorner01.x = Fix.One;
			}
			else if (vec3.x < -x && x <= this.MinSize)
			{
				this.activeCorner01.x = -Fix.One;
			}
			if (vec3.y >= y && y <= this.MinSize)
			{
				this.activeCorner01.y = Fix.One;
			}
			else if (vec3.y < -y && y <= this.MinSize)
			{
				this.activeCorner01.y = -Fix.One;
			}
			vec4 = new Vec2(this.activeCorner01.x * vec4.x, this.activeCorner01.y * vec4.y);
			Vec2 vec5 = vec3 - vec4;
			Vec2 vec6 = new Vec2(Fix.Min(vec5.x, b), Fix.Min(vec5.y, b));
			Fix x2 = Vec2.Magnitude(vec6);
			Vec2 vec7 = (x2 == 0L) ? Vec2.zero : vec6;
			if (x2 < 1L)
			{
				vec7 = vec6;
			}
			vec7 = new Vec2(vec7.x * (Fix)((long)Fix.Sign(vec4.x)), vec7.y * (Fix)((long)Fix.Sign(vec4.y)));
			Fix fix4 = x + vec7.x * fix * this.SizeChangeSpeed;
			Fix fix5 = y + vec7.y * fix * this.SizeChangeSpeed;
			fix4 = Fix.Max(fix4, this.MinSize);
			fix5 = Fix.Max(fix5, this.MinSize);
			if (vec7.x >= 0L && vec7.y >= 0L)
			{
				Vec2 vec8 = vec7;
				vec8.x *= fix * this.SizeChangeSpeed;
				vec8.y *= fix * this.SizeChangeSpeed;
				Fix y4 = Fix.Min(vec8.x, vec8.y);
				Fix fix6 = vec8.x - vec8.y;
				if (fix6 > 0L)
				{
					Vec2 newSize = this.GetNewSize(x + fix6, y);
					fix4 = newSize.x;
					fix5 = newSize.y;
				}
				else if (fix6 < 0L)
				{
					fix6 *= -Fix.One;
					Vec2 newSize2 = this.GetNewSize(y + fix6, x);
					fix5 = newSize2.x;
					fix4 = newSize2.y;
				}
				else
				{
					fix5 = y;
					fix4 = x;
				}
				if (this.StickyRect.rr.PlatformArea(fix4 + y4, fix5 + y4, radius) > y2)
				{
					Fix fix7 = (Fix)4L * fix5 * radius + (Fix)4L * fix4 * radius + (Fix)4L * fix5 * fix4 + Fix.Pi * radius * radius - y2;
					Fix x3 = (Fix)8L * radius + (Fix)4L * fix5 + (Fix)4L * fix4;
					fix7 *= (Fix)0.25f;
					Fix fix8 = x3 * (Fix)0.25f;
					Fix y5 = Fix.Sqrt(fix8 * fix8 * (Fix)0.25f - fix7);
					Fix y6 = -fix8 * (Fix)0.5f + y5;
					fix5 += y6;
					fix4 += y6;
				}
				else
				{
					fix5 += y4;
					fix4 += y4;
				}
			}
			else if (vec7.x > 0L)
			{
				Vec2 newSize3 = this.GetNewSize(fix4, fix5);
				fix4 = newSize3.x;
				fix5 = newSize3.y;
			}
			else if (vec7.y > 0L)
			{
				Vec2 newSize4 = this.GetNewSize(fix5, fix4);
				fix5 = newSize4.x;
				fix4 = newSize4.y;
			}
			radius * (Fix)2L;
			Vec2 vec9 = new Vec2(fix4 - x, fix5 - y);
			vec9 = new Vec2(vec9.x * this.activeCorner01.x, vec9.y * this.activeCorner01.y);
			vec9 = Vec2.ComplexMul(this.body.right, vec9);
			this.StickyRect.GetGroundBody().position += vec9;
			this.animVel.HomePosition += vec9;
			this.fixTrans.position += vec9;
			this.ResizePlatform(fix4, fix5, radius);
			if (!(Vec2.Magnitude(vec7) <= Constants.DEADZONE))
			{
				if (!this.expandingWidth && Fix.Abs(vec7.x) > Fix.Abs(vec7.y))
				{
					this.spriteAnim.beginAnimation(this.animData.GetAnimation("WidthLoop"));
					this.expandingWidth = true;
				}
				else if (this.expandingWidth && Fix.Abs(vec7.x) <= Fix.Abs(vec7.y))
				{
					this.spriteAnim.beginAnimation(this.animData.GetAnimation("HeightLoop"));
					this.expandingWidth = false;
				}
			}
			if (this.hasReleased || this.timePassed > this.maxSizeTime)
			{
				this.cursorRenderer.enabled = false;
				this.state = PlatformTransform.State.Exit;
				AudioManager.Get().Play("transform3");
				this.spriteAnim.beginAnimThenDoAction(this.animData.GetAnimation("ToExit"), new Action(this.beginEjection));
				this.exitTime = this.timePassed;
			}
			this.body.position = this.StickyRect.GetGroundBody().position;
			break;
		}
		case PlatformTransform.State.Exit:
		{
			Fix y7 = radius + y;
			Fix fix9 = this.EjectionCurve01.Evaluate((this.timePassed - this.exitTime) / this.TimeInExit) * y7;
			this.body.position = this.StickyRect.GetGroundBody().position + this.StickyRect.GetGroundBody().up * fix9;
			if (fix9 + this.faceHeight >= radius + y)
			{
				this.body.position += this.StickyRect.GetGroundBody().up * this.EjectionOffset;
				this.ExitAbility();
			}
			break;
		}
		}
		this.ButtonWasDown = flag2;
	}

	// Token: 0x06000469 RID: 1129 RVA: 0x0003376A File Offset: 0x0003196A
	private void beginEjection()
	{
		this.spriteAnim.beginAnimation(this.animData.GetAnimation("Exit"));
	}

	// Token: 0x0600046A RID: 1130 RVA: 0x00033788 File Offset: 0x00031988
	private Vec2 GetNewSize(Fix newWidth, Fix newHeight)
	{
		Fix radius = this.StickyRect.rr.radius;
		Fix x = this.StickyRect.rr.PlatformArea(newWidth, newHeight, radius);
		Fix fix = this.maxArea * this.StickyRect.rr.Scale;
		if (x > fix)
		{
			newHeight = (fix - (Fix)4L * radius * newWidth - Fix.Pi * radius * radius) / ((Fix)4L * radius + (Fix)4L * newWidth);
			if (newHeight < this.MinSize)
			{
				newHeight = this.MinSize;
				newWidth = (fix - (Fix)4L * newHeight * radius - Fix.Pi * radius * radius) / ((Fix)4L * newHeight + (Fix)4L * radius);
			}
		}
		return new Vec2(newWidth, newHeight);
	}

	// Token: 0x0600046B RID: 1131 RVA: 0x000338A8 File Offset: 0x00031AA8
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		if (this.cursorRenderer != null)
		{
			this.cursorRenderer.enabled = false;
		}
		this.body.rotation = Fix.Zero;
		exitInfo.groundedSpeed = Fix.Zero;
		exitInfo.isGrounded = false;
		exitInfo.isFacingRight = (this.inputVector.x >= 0L);
		exitInfo.position = this.body.position;
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.externalVelocity = this.body.externalVelocity;
		exitInfo.currentlyAttachedGround = null;
		exitInfo.lastSprite = this.spriteRen.sprite;
		this.player.InPlatformTransform = false;
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x0600046C RID: 1132 RVA: 0x00033974 File Offset: 0x00031B74
	private void ExitAbility()
	{
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x04000520 RID: 1312
	private StickyRoundedRectangle StickyRect;

	// Token: 0x04000521 RID: 1313
	private ResizablePlatform platform;

	// Token: 0x04000522 RID: 1314
	private AnimateVelocity animVel;

	// Token: 0x04000523 RID: 1315
	private SpriteRenderer spriteRen;

	// Token: 0x04000524 RID: 1316
	private PlayerBody body;

	// Token: 0x04000525 RID: 1317
	private Ability ability;

	// Token: 0x04000526 RID: 1318
	private SpriteAnimator spriteAnim;

	// Token: 0x04000527 RID: 1319
	private PlatformTransform.State state;

	// Token: 0x04000528 RID: 1320
	private Vec2 inputVector = Vec2.up;

	// Token: 0x04000529 RID: 1321
	private PlayerInfo playerInfo;

	// Token: 0x0400052A RID: 1322
	private Player player;

	// Token: 0x0400052B RID: 1323
	public StickyRoundedRectangle platformPrefab;

	// Token: 0x0400052C RID: 1324
	public AnimationCurveFixed EjectionCurve01;

	// Token: 0x0400052D RID: 1325
	public AnimationCurveFixed EnterScaleAnimation;

	// Token: 0x0400052E RID: 1326
	public FixTransform CursorPrefab;

	// Token: 0x0400052F RID: 1327
	private SpriteRenderer cursorRenderer;

	// Token: 0x04000530 RID: 1328
	private FixTransform cursorTransform;

	// Token: 0x04000531 RID: 1329
	private FixTransform fixTrans;

	// Token: 0x04000532 RID: 1330
	private DPhysicsCircle hurtBox;

	// Token: 0x04000533 RID: 1331
	private PlayerCollision playerCol;

	// Token: 0x04000534 RID: 1332
	public RopeAttachment ropeAttachmentPrefab;

	// Token: 0x04000535 RID: 1333
	private ResizablePlatform[] srrBuffer = new ResizablePlatform[1];

	// Token: 0x04000536 RID: 1334
	private bool ButtonWasDown;

	// Token: 0x04000537 RID: 1335
	private Fix timePassed;

	// Token: 0x04000538 RID: 1336
	private Fix exitTime;

	// Token: 0x04000539 RID: 1337
	public Fix TimeInExit = (Fix)0.3f;

	// Token: 0x0400053A RID: 1338
	public Fix SizeChangeSpeed = Fix.One;

	// Token: 0x0400053B RID: 1339
	public Fix MaxSize = (Fix)10L;

	// Token: 0x0400053C RID: 1340
	public Fix MinSize = Fix.One;

	// Token: 0x0400053D RID: 1341
	public Fix rotationSpeed = (Fix)10f;

	// Token: 0x0400053E RID: 1342
	public Fix maxArea = (Fix)20L;

	// Token: 0x0400053F RID: 1343
	public AnimationData animData;

	// Token: 0x04000540 RID: 1344
	public Fix maxSizeTime;

	// Token: 0x04000541 RID: 1345
	public static Fix cursorSensitivity = (Fix)25L;

	// Token: 0x04000542 RID: 1346
	private bool hasReleased;

	// Token: 0x04000543 RID: 1347
	private bool expandingWidth;

	// Token: 0x04000544 RID: 1348
	private Vec2 activeCorner01;

	// Token: 0x04000545 RID: 1349
	private Vec2[] aimVectorBuffer = new Vec2[256];

	// Token: 0x04000546 RID: 1350
	public int bufferSize = 8;

	// Token: 0x04000547 RID: 1351
	public Fix faceHeight = (Fix)0.3f;

	// Token: 0x04000548 RID: 1352
	public Fix EjectionOffset = (Fix)2f;

	// Token: 0x0200018F RID: 399
	public enum State
	{
		// Token: 0x04000FEF RID: 4079
		Rotation,
		// Token: 0x04000FF0 RID: 4080
		Size,
		// Token: 0x04000FF1 RID: 4081
		Exit,
		// Token: 0x04000FF2 RID: 4082
		Anticipation
	}
}
