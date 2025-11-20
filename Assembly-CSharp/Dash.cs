using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000064 RID: 100
[RequireComponent(typeof(Ability))]
public class Dash : MonoUpdatable, IAbilityComponent
{
	// Token: 0x060003E6 RID: 998 RVA: 0x0002B24E File Offset: 0x0002944E
	public override void Init()
	{
	}

	// Token: 0x060003E7 RID: 999 RVA: 0x0002B250 File Offset: 0x00029450
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x060003E8 RID: 1000 RVA: 0x0002B254 File Offset: 0x00029454
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.body = base.GetComponent<PlayerBody>();
		this.ability = base.GetComponent<Ability>();
		this.animator = base.GetComponent<Animator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.physics = base.GetComponent<PlayerPhysics>();
		this.playerCol = base.GetComponent<PlayerCollision>();
		this.hitbox = base.GetComponent<DPhysicsBox>();
	}

	// Token: 0x060003E9 RID: 1001 RVA: 0x0002B2BC File Offset: 0x000294BC
	public void OnEnterAbility()
	{
		this.collisions.Clear();
		this.spriteRen.enabled = true;
		this.SmearFrame.enabled = false;
		this.updatesPassedInDash = 0;
		this.playerInfo = this.ability.GetPlayerInfo();
		this.player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		this.physics.SyncPhysicsTo(this.playerInfo);
		this.hitbox.UpdatePhysicsPositions();
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.body.rotation = Fix.Zero;
		base.transform.rotation = Quaternion.identity;
		this.spriteRen.sprite = this.anticipationSprite;
		this.inDash = false;
		this.timePassed = Fix.Zero;
		this.body.ropeBody = this.playerInfo.ropeBody;
		this.body.topAttachment = this.playerInfo.topAttachment;
		this.readyDash();
	}

	// Token: 0x060003EA RID: 1002 RVA: 0x0002B3C8 File Offset: 0x000295C8
	private void readyDash()
	{
		this.physics.UnGround(true, false);
		this.inputVector = this.player.AimVector();
		this.body.selfImposedVelocity = Vec2.zero;
		this.body.externalVelocity = Vec2.zero;
		this.dashSound = AudioManager.Get().PlayInterruptable("dash");
	}

	// Token: 0x060003EB RID: 1003 RVA: 0x0002B428 File Offset: 0x00029628
	private void performDash()
	{
		if (Vec2.Magnitude(this.inputVector) < Constants.DEADZONE)
		{
			this.inputVector = Vec2.up;
		}
		this.inputVector = Vec2.Normalized(this.inputVector);
		Fix rotationFromDirection = Tools.GetRotationFromDirection(this.inputVector, Vec2.up);
		this.body.rotation = rotationFromDirection;
		base.transform.rotation = Quaternion.Euler(new Vector3(0f, 0f, (float)rotationFromDirection * 57.29578f));
		this.updatesPassedInDash = 0;
		this.body.selfImposedVelocity = Vec2.zero;
		this.body.externalVelocity = Vec2.zero;
		this.SmearFrame.enabled = true;
		this.spriteRen.enabled = false;
		this.SmearFrame.material.SetColor("_ShadowColor", this.spriteRen.material.GetColor("_ShadowColor"));
		this.SmearFrame.material.SetColor("_MainColor", this.spriteRen.material.GetColor("_MainColor"));
		this.SmearFrame.material.SetColor("_ReflectionColour", this.spriteRen.material.GetColor("_ReflectionColour"));
		DetPhysics.Get().RaycastAll(this.body.position, this.inputVector, this.dashLength, this.colliders, this.collisions, this.hitbox.GetPhysicsParent().instanceId);
		Debug.DrawLine((Vector3)this.body.position, (Vector3)(this.body.position + this.inputVector * this.dashLength), Color.blue, 10f);
		Fix fix = this.smearBaseLength * this.body.fixtrans.Scale;
		Vec2 position;
		Vec2 vec;
		for (int i = 0; i < this.collisions.Count; i++)
		{
			RaycastInformation raycastInformation = this.collisions[i];
			if (raycastInformation.layer == LayerMask.NameToLayer("wall"))
			{
				position = this.body.position;
				vec = raycastInformation.nearPos;
				vec - position;
				this.SmearFrame.transform.localScale = new Vector3(1f, (float)(raycastInformation.nearDist / fix), 1f);
				this.SmearFrame.material.SetVector("_Scale", new Vector4(1f, this.SmearFrame.transform.localScale.y * this.smearScaling, 1f));
				this.hitGround = raycastInformation.pp.fixTrans.GetComponent<StickyRoundedRectangle>();
				Vec2 closestPoint = this.hitGround.GetClosestPoint(vec);
				this.HitGroundLocalPosition = this.hitGround.LocalPlayerPosFromPos(closestPoint, this.physics.radius);
				return;
			}
			position = this.body.position;
			vec = raycastInformation.nearPos;
			Vec2 vec2 = vec - position;
			Vec2 normal = Vec2.NormalizedSafe(vec2);
			Debug.DrawLine((Vector3)this.body.position, (Vector3)vec, Color.yellow, 10f);
			CollisionInformation collision = new CollisionInformation
			{
				layer = base.gameObject.layer,
				collider = this.hitbox.physicsBox,
				colliderPP = this.hitbox.pp,
				contactPoint = raycastInformation.nearPos,
				normal = normal,
				pp = raycastInformation.pp,
				penetration = Fix.One,
				colliderImpactVelocity = vec2
			};
			raycastInformation.pp.collisionCallback.OnCollide(collision);
			CollisionInformation collision2 = new CollisionInformation
			{
				layer = raycastInformation.layer,
				contactPoint = raycastInformation.nearPos,
				normal = normal,
				colliderPP = raycastInformation.pp
			};
			Vec2 position2 = this.body.position;
			this.body.position = raycastInformation.nearPos;
			if (this.playerCol.KillPlayerOnCollision(collision2))
			{
				return;
			}
			this.SmearFrame.transform.localScale = new Vector3(1f, (float)(raycastInformation.nearDist / fix), 1f);
			this.SmearFrame.material.SetVector("_Scale", new Vector4(1f, this.SmearFrame.transform.localScale.y * this.smearScaling, 1f));
			this.body.position = position2;
		}
		this.hitGround = null;
		this.SmearFrame.GetComponent<DPhysicsBox>();
		position = this.body.position;
		vec = position + this.inputVector * this.dashLength;
		if (vec.y <= SceneBounds.WaterHeight)
		{
			vec.y = SceneBounds.WaterHeight;
		}
		float magnitude = ((Vector2)(vec - position)).magnitude;
		this.SmearFrame.transform.localScale = new Vector3(1f, magnitude / (float)fix, 1f);
		this.SmearFrame.material.SetVector("_Scale", new Vector4(1f, this.SmearFrame.transform.localScale.y * this.smearScaling, 1f));
	}

	// Token: 0x060003EC RID: 1004 RVA: 0x0002B9C8 File Offset: 0x00029BC8
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		if (this.body.ropeBody != null)
		{
			RopeBody ropeBody = this.body.ropeBody;
			ropeBody.SetForce(this.inputVector * this.leaveSpeed * (Fix)10L, this.body.topAttachment);
			if (this.body.topAttachment)
			{
				ropeBody.segment[0] = this.body.position;
			}
			else
			{
				Vec2 v = (this.body.position - ropeBody.segment[0]) / (Fix)((long)ropeBody.segmentCount);
				for (int i = 1; i < ropeBody.segmentCount; i++)
				{
					ropeBody.segment[i] = ropeBody.segment[0] + v * (Fix)((long)i);
				}
				for (int j = 0; j < ropeBody.segmentCount; j++)
				{
					ropeBody.segmentPrev[j] = ropeBody.segment[j];
				}
			}
		}
		this.SmearFrame.enabled = false;
		this.spriteRen.enabled = true;
		exitInfo.groundedSpeed = Fix.Zero;
		exitInfo.isFacingRight = (Vec2.Dot(this.inputVector, Vec2.right) <= 0L);
		exitInfo.selfImposedVelocity = this.inputVector * this.leaveSpeed;
		if (Constants.isSpaceLevel)
		{
			exitInfo.selfImposedVelocity *= (Fix)0.5f;
		}
		exitInfo.externalVelocity = Vec2.zero;
		exitInfo.isGrounded = false;
		exitInfo.currentlyAttachedGround = this.physics.getAttachedGround();
		exitInfo.position = this.body.position;
		exitInfo.radius = this.physics.radius;
		exitInfo.groundedLocalPosition = this.physics.LocalPlatformPos;
		exitInfo.topAttachment = this.body.topAttachment;
		exitInfo.ropeAttachment = this.body.ropeBody;
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x060003ED RID: 1005 RVA: 0x0002BBEC File Offset: 0x00029DEC
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.timePassed += GameTime.FixedDeltaTime(this.player.Id, simDeltaTime);
		if (this.timePassed < this.pauseLength)
		{
			Vec2 v = this.player.AimVector();
			if (Vec2.Magnitude(v) > Constants.DEADZONE)
			{
				this.inputVector = v;
				return;
			}
		}
		else
		{
			if (!this.inDash)
			{
				this.inDash = true;
				this.performDash();
				return;
			}
			if (this.inDash)
			{
				if (this.updatesPassedInDash > this.FixedUpdatesInDash)
				{
					this.SmearFrame.enabled = false;
					this.spriteRen.enabled = true;
					if (this.hitGround != null)
					{
						this.body.position = this.hitGround.PositionFromLocalPlayerPos(this.HitGroundLocalPosition, this.physics.radius);
						this.physics.AttachToGround(this.hitGround, this.body.position);
						this.ExitAbility(default(AbilityExitInfo));
					}
					else
					{
						Vec2 vec = this.body.position + this.inputVector * this.dashLength;
						Vec2 position = this.body.position;
						if (vec.y < SceneBounds.WaterHeight)
						{
							Fix y = (SceneBounds.WaterHeight - position.y) / this.inputVector.y;
							vec.y = SceneBounds.WaterHeight;
							vec.x = position.x + this.inputVector.x * y;
						}
						this.body.position = vec;
						this.ExitAbility(default(AbilityExitInfo));
					}
				}
				this.updatesPassedInDash++;
			}
		}
	}

	// Token: 0x0400042C RID: 1068
	public Fix pauseLength;

	// Token: 0x0400042D RID: 1069
	public Fix dashLength;

	// Token: 0x0400042E RID: 1070
	public Sprite dashSprite;

	// Token: 0x0400042F RID: 1071
	public Sprite anticipationSprite;

	// Token: 0x04000430 RID: 1072
	private Vec2 inputVector;

	// Token: 0x04000431 RID: 1073
	private PlayerInfo playerInfo;

	// Token: 0x04000432 RID: 1074
	private Player player;

	// Token: 0x04000433 RID: 1075
	private Ability ability;

	// Token: 0x04000434 RID: 1076
	private SpriteRenderer spriteRen;

	// Token: 0x04000435 RID: 1077
	private PlayerBody body;

	// Token: 0x04000436 RID: 1078
	private PlayerPhysics physics;

	// Token: 0x04000437 RID: 1079
	private Animator animator;

	// Token: 0x04000438 RID: 1080
	private PlayerCollision playerCol;

	// Token: 0x04000439 RID: 1081
	private DPhysicsBox hitbox;

	// Token: 0x0400043A RID: 1082
	[SerializeField]
	private SpriteRenderer SmearFrame;

	// Token: 0x0400043B RID: 1083
	[SerializeField]
	private SpriteRenderer SmearFrameEffectPrefab;

	// Token: 0x0400043C RID: 1084
	private InterruptableAudio dashSound;

	// Token: 0x0400043D RID: 1085
	private Fix timePassed = Fix.Zero;

	// Token: 0x0400043E RID: 1086
	private int updatesPassedInDash;

	// Token: 0x0400043F RID: 1087
	public LayerMask colliders;

	// Token: 0x04000440 RID: 1088
	public int FixedUpdatesInDash = 2;

	// Token: 0x04000441 RID: 1089
	public float smearScaling = 0.2f;

	// Token: 0x04000442 RID: 1090
	public Fix smearBaseLength = (Fix)4.1f;

	// Token: 0x04000443 RID: 1091
	private List<RaycastInformation> collisions = new List<RaycastInformation>();

	// Token: 0x04000444 RID: 1092
	private StickyRoundedRectangle hitGround;

	// Token: 0x04000445 RID: 1093
	private Fix HitGroundLocalPosition;

	// Token: 0x04000446 RID: 1094
	public Fix leaveSpeed = (Fix)100f;

	// Token: 0x04000447 RID: 1095
	private bool inDash;
}
