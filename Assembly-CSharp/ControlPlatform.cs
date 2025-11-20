using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000062 RID: 98
public class ControlPlatform : MonoUpdatable, IAbilityComponent
{
	// Token: 0x060003D1 RID: 977 RVA: 0x0002A682 File Offset: 0x00028882
	public override void Init()
	{
	}

	// Token: 0x060003D2 RID: 978 RVA: 0x0002A684 File Offset: 0x00028884
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x060003D3 RID: 979 RVA: 0x0002A688 File Offset: 0x00028888
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.shakeCam = UnityEngine.Object.FindObjectOfType<ShakableCamera>();
		this.hurtbox = base.GetComponent<DPhysicsBox>();
	}

	// Token: 0x060003D4 RID: 980 RVA: 0x0002A6F0 File Offset: 0x000288F0
	public void OnEnterAbility()
	{
		this.sweatParticle.Stop();
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.isChanneling = false;
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hurtbox.UpdatePhysicsPositions();
		this.animator.enabled = true;
		this.body.externalVelocity = Vec2.zero;
		this.body.selfImposedVelocity = Vec2.zero;
		this.timeSinceActivation = (Fix)0L;
		if (this.playerInfo.isGrounded)
		{
			Updater.DestroyFix(this.physics.getAttachedGround().GetComponent<AnimateGround>());
			this.animator.beginAnimThenDoAction(this.animData.GetAnimation("grabGround"), new Action(this.BeginChanneling));
		}
	}

	// Token: 0x060003D5 RID: 981 RVA: 0x0002A7F0 File Offset: 0x000289F0
	private void BeginChanneling()
	{
		this.sweatParticle.Play();
		this.isChanneling = true;
		this.animator.enabled = false;
		Vec2 inputVector = this.player.InputVector();
		this.UpdateAnimation(this.DetermineDirection(inputVector));
	}

	// Token: 0x060003D6 RID: 982 RVA: 0x0002A834 File Offset: 0x00028A34
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		this.body.rotation = Fix.Zero;
		exitInfo.groundedSpeed = this.physics.groundedSpeed;
		exitInfo.isGrounded = this.physics.IsGrounded();
		exitInfo.position = this.body.position;
		exitInfo.selfImposedVelocity = this.body.selfImposedVelocity;
		exitInfo.externalVelocity = this.body.externalVelocity;
		exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
		exitInfo.lastSprite = null;
		exitInfo.groundedLocalPosition = this.physics.LocalPlatformPos;
		exitInfo.radius = this.physics.radius;
		exitInfo.isFacingRight = this.playerInfo.isFacingRight;
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x060003D7 RID: 983 RVA: 0x0002A908 File Offset: 0x00028B08
	private void ExitAbility()
	{
		StickyRoundedRectangle attachedGround = this.physics.getAttachedGround();
		if (attachedGround != null)
		{
			AnimateVelocity component = attachedGround.GetComponent<AnimateVelocity>();
			if (component != null)
			{
				component.isBeingControlled = false;
			}
		}
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x060003D8 RID: 984 RVA: 0x0002A950 File Offset: 0x00028B50
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.body.externalVelocity *= (Fix)0.8;
		this.physics.Move(Vec2.zero, simDeltaTime, true);
		if (GameTime.IsTimeStopped() && !this.player.isProtectedFromTimeStop)
		{
			return;
		}
		if (!this.physics.IsGrounded())
		{
			this.ExitAbility();
			return;
		}
		Vec2 v = this.player.InputVector();
		Vec2 vec = v * this.platformForce;
		if (Vec2.Magnitude(v) < Constants.DEADZONE)
		{
			if (this.sweatParticle.isPlaying)
			{
				this.sweatParticle.Stop();
			}
			vec = Vec2.zero;
		}
		else if (!this.sweatParticle.isPlaying)
		{
			this.sweatParticle.Play();
		}
		BoplBody groundBody = this.physics.getAttachedGround().GetGroundBody();
		AnimateVelocity component = groundBody.GetComponent<AnimateVelocity>();
		AnimateGround component2 = groundBody.GetComponent<AnimateGround>();
		if (component != null)
		{
			component.isBeingControlled = true;
		}
		if (component != null && !GameSessionHandler.SuddenDeathInProgress)
		{
			Vec2 vec2 = Vec2.Lerp(groundBody.position, component.HomePosition, GameTime.FixedDeltaTime(this.playerInfo.playerId, simDeltaTime) * this.homePositionLerpSpeed);
			vec2 = new Vec2(Fix.Clamp(vec2.x, SceneBounds.Camera_XMin + this.SceneBoundLimitOffset, SceneBounds.Camera_XMax - this.SceneBoundLimitOffset), Fix.Clamp(vec2.y, (Fix)(-10000L), SceneBounds.Camera_YMax - this.SceneBoundLimitOffset));
			component.HomePosition = vec2;
			groundBody.AddForceAtPosition(vec, this.body.position, ForceMode2D.Force);
		}
		else
		{
			groundBody.AddForceAtPosition(vec * this.boulderForceMul01, this.body.position, ForceMode2D.Force);
		}
		if (component2 != null)
		{
			component2.enabled = false;
		}
		this.OldUpdate(simDeltaTime);
	}

	// Token: 0x060003D9 RID: 985 RVA: 0x0002AB40 File Offset: 0x00028D40
	private void OldUpdate(Fix SimdeltaTime)
	{
		this.timeSinceActivation += GameTime.FixedDeltaTime(this.playerInfo.playerId, SimdeltaTime);
		if (this.isChanneling && this.physics.getAttachedGround() != null)
		{
			this.updateCount++;
			Vec2 inputVector = this.player.InputVector();
			int direction = this.DetermineDirection(inputVector);
			if (this.updateCount > this.updatesBeforeAnimationUpdate)
			{
				this.updateCount = 0;
				this.UpdateAnimation(direction);
				this.UpdateParticlePosition(direction);
			}
		}
		if (!this.player.AbilityButtonIsDown(this.playerInfo.AbilityButtonUsedIndex012))
		{
			this.ExitAbility();
		}
	}

	// Token: 0x060003DA RID: 986 RVA: 0x0002ABF0 File Offset: 0x00028DF0
	private void UpdateAnimation(int direction)
	{
		int num = direction - 1;
		SpriteFrame[] animation = this.animData.GetAnimation("groundPositions");
		this.spriteRen.sprite = animation[num].sprite;
		this.spriteRen.flipX = (animation[num].frameDuration < 0);
	}

	// Token: 0x060003DB RID: 987 RVA: 0x0002AC44 File Offset: 0x00028E44
	private void UpdateParticlePosition(int direction)
	{
		if (direction == 7 || direction == 5 || direction == 2)
		{
			this.sweatParticle.gameObject.transform.localPosition = Vector2.up * this.particlePositionRadius;
			this.sweatParticle.gameObject.transform.localRotation = Quaternion.identity;
			return;
		}
		if (direction == 1 || direction == 4 || direction == 7)
		{
			this.sweatParticle.gameObject.transform.localPosition = new Vector2(0.8660254f, 0.5f) * this.particlePositionRadius;
			this.sweatParticle.gameObject.transform.localRotation = Quaternion.FromToRotation(Vector2.up, new Vector2(0.5f, 0.8660254f));
			return;
		}
		if (direction == 9 || direction == 5 || direction == 3)
		{
			this.sweatParticle.gameObject.transform.localPosition = new Vector2(-0.8660254f, 0.5f) * this.particlePositionRadius;
			this.sweatParticle.gameObject.transform.localRotation = Quaternion.FromToRotation(Vector2.up, new Vector2(-0.5f, 0.8660254f));
		}
	}

	// Token: 0x060003DC RID: 988 RVA: 0x0002AD98 File Offset: 0x00028F98
	private int DetermineDirection(Vec2 inputVector)
	{
		Vec2 vec = this.physics.getAttachedGround().currentNormal(this.body);
		Vec2 u = new Vec2(vec.y, -vec.x);
		Vec2 v = Vec2.NormalizedSafe(inputVector);
		Fix x = Vec2.Dot(v, u);
		Fix x2 = Vec2.Dot(v, vec);
		int result = -1;
		if (Vec2.Magnitude(inputVector) < Constants.DEADZONE)
		{
			result = 7;
		}
		else if (x2 >= (Fix)1L - this.upSensitivity)
		{
			result = 5;
		}
		else if (x2 <= this.downSensitivity - (Fix)1L)
		{
			result = 2;
		}
		else if (x >= 0L && x2 >= 0L)
		{
			result = 6;
		}
		else if (x >= 0L && x2 <= 0L)
		{
			result = 3;
		}
		else if (x <= 0L && x2 >= 0L)
		{
			result = 4;
		}
		else if (x <= 0L && x2 <= 0L)
		{
			result = 1;
		}
		return result;
	}

	// Token: 0x04000400 RID: 1024
	[SerializeField]
	private AnimationData animData;

	// Token: 0x04000401 RID: 1025
	[SerializeField]
	private Fix upSensitivity = (Fix)0.5f;

	// Token: 0x04000402 RID: 1026
	[SerializeField]
	private Fix downSensitivity = (Fix)0.5f;

	// Token: 0x04000403 RID: 1027
	private PlayerInfo playerInfo;

	// Token: 0x04000404 RID: 1028
	private Player player;

	// Token: 0x04000405 RID: 1029
	private Fix timeSinceActivation = (Fix)0L;

	// Token: 0x04000406 RID: 1030
	private SpriteAnimator animator;

	// Token: 0x04000407 RID: 1031
	private SpriteRenderer spriteRen;

	// Token: 0x04000408 RID: 1032
	private PlayerBody body;

	// Token: 0x04000409 RID: 1033
	private Ability ability;

	// Token: 0x0400040A RID: 1034
	private PlayerPhysics physics;

	// Token: 0x0400040B RID: 1035
	private ShakableCamera shakeCam;

	// Token: 0x0400040C RID: 1036
	private DPhysicsBox hurtbox;

	// Token: 0x0400040D RID: 1037
	[SerializeField]
	private ParticleSystem sweatParticle;

	// Token: 0x0400040E RID: 1038
	[SerializeField]
	private float particlePositionRadius = 4f;

	// Token: 0x0400040F RID: 1039
	private bool isChanneling;

	// Token: 0x04000410 RID: 1040
	public Fix platformForce = (Fix)10L;

	// Token: 0x04000411 RID: 1041
	public Fix SceneBoundLimitOffset = (Fix)5f;

	// Token: 0x04000412 RID: 1042
	public Fix boulderForceMul01 = (Fix)0.5f;

	// Token: 0x04000413 RID: 1043
	public Fix homePositionLerpSpeed = (Fix)1L;

	// Token: 0x04000414 RID: 1044
	public int updatesBeforeAnimationUpdate = 2;

	// Token: 0x04000415 RID: 1045
	private int updateCount;
}
