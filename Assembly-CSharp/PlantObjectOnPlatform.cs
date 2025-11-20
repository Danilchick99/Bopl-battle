using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000072 RID: 114
public class PlantObjectOnPlatform : MonoUpdatable, IAbilityComponent
{
	// Token: 0x06000453 RID: 1107 RVA: 0x0003203F File Offset: 0x0003023F
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x06000454 RID: 1108 RVA: 0x00032044 File Offset: 0x00030244
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.hitBox = base.GetComponent<DPhysicsBox>();
		this.ability = base.GetComponent<Ability>();
		this.playerPhysics = base.GetComponent<PlayerPhysics>();
		this.placeObject = base.GetComponent<IPlaceObject>();
		this.OnPlaceParticleObject = UnityEngine.Object.Instantiate<GameObject>(this.ParticlePrefab, base.transform.position, Quaternion.identity);
		this.OnPlaceParticle = this.OnPlaceParticleObject.GetComponentInChildren<ParticleSystem>();
	}

	// Token: 0x06000455 RID: 1109 RVA: 0x000320DD File Offset: 0x000302DD
	public override void Init()
	{
	}

	// Token: 0x06000456 RID: 1110 RVA: 0x000320E0 File Offset: 0x000302E0
	public void OnEnterAbility()
	{
		this.spriteRen.enabled = true;
		this.playerInfo = this.ability.GetPlayerInfo();
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.body.rotation = this.playerInfo.rotation;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("cast"), new Action(this.PlantObject));
		this.playDummyAnimation = true;
		this.playerPhysics.SyncPhysicsTo(this.playerInfo);
		this.hitBox.UpdatePhysicsPositions();
		this.body.position = this.playerInfo.position;
		this.dummyTeslaCoil.gameObject.SetActive(false);
		int num = this.playerInfo.isFacingRight ? -1 : 1;
		base.transform.localScale = new Vector3((float)num, base.transform.localScale.y, base.transform.localScale.z);
	}

	// Token: 0x06000457 RID: 1111 RVA: 0x000321EC File Offset: 0x000303EC
	private void PlantObject()
	{
		StickyRoundedRectangle attachedGround = this.playerPhysics.getAttachedGround();
		if (attachedGround == null || attachedGround.IsDestroyed || !attachedGround.ThisGameObject().activeInHierarchy)
		{
			this.ExitAbility();
			return;
		}
		GameObject gameObject = this.placeObject.Place(this.playerInfo.playerId, attachedGround);
		this.OnPlaceParticleObject.transform.position = gameObject.transform.position + gameObject.transform.rotation * new Vector3(0f, (float)this.ParticlePlantOffset.y, 0f);
		this.OnPlaceParticleObject.transform.rotation = gameObject.transform.rotation;
		ParticleSystem onPlaceParticle = this.OnPlaceParticle;
		if (onPlaceParticle != null)
		{
			onPlaceParticle.Play();
		}
		this.playDummyAnimation = false;
		this.dummyTeslaCoil.gameObject.SetActive(false);
		AudioManager.Get().Play("plantObjectOnPlatform");
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("recover"), delegate
		{
			this.ExitAbility();
		});
	}

	// Token: 0x06000458 RID: 1112 RVA: 0x0003230C File Offset: 0x0003050C
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		this.body.rotation = Fix.Zero;
		Vec2 inputVector = Vec2.NormalizedSafe(PlayerHandler.Get().GetPlayer(this.playerInfo.playerId).InputVector());
		Fix value = this.playerPhysics.InputGroundAlignment(inputVector);
		if (Fix.Abs(value) >= Constants.GROUNDALIGNMENTDEADZONE && (float)Fix.Sign2(value) * base.transform.localScale.x >= 0f)
		{
			exitInfo.enterTurn = true;
		}
		exitInfo.groundedSpeed = Fix.Zero;
		exitInfo.isGrounded = this.playerPhysics.IsGrounded();
		exitInfo.isFacingRight = this.playerInfo.isFacingRight;
		exitInfo.radius = this.playerPhysics.radius;
		if (this.playerPhysics.IsGrounded())
		{
			this.playerPhysics.getAttachedGround().currentNormal(this.body);
			exitInfo.position = this.body.position;
			exitInfo.currentlyAttachedGround = this.playerPhysics.getAttachedGround();
			exitInfo.groundedLocalPosition = this.playerPhysics.LocalPlatformPos;
		}
		else
		{
			exitInfo.position = this.body.position;
		}
		exitInfo.selfImposedVelocity = Vec2.zero;
		exitInfo.externalVelocity = Vec2.zero;
		exitInfo.lastSprite = this.spriteRen.sprite;
		exitInfo = this.placeObject.ModifyExitInfo(exitInfo);
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x06000459 RID: 1113 RVA: 0x00032484 File Offset: 0x00030684
	private void ExitAbility()
	{
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x0600045A RID: 1114 RVA: 0x000324A0 File Offset: 0x000306A0
	private void OnDrawGizmosSelected()
	{
		for (int i = 0; i < this.DummyPositions.Length; i++)
		{
			if (this.DummyRotations.Length <= i)
			{
				Gizmos.DrawRay((Vector2)this.body.position + this.DummyPositions[i], Vector2.up);
			}
			else
			{
				Gizmos.DrawRay(base.transform.position + this.DummyPositions[i], new Vector2(Mathf.Cos(1.5707964f + 0.017453292f * this.DummyRotations[i]), Mathf.Sin(1.5707964f + 0.017453292f * this.DummyRotations[i])));
			}
		}
	}

	// Token: 0x0600045B RID: 1115 RVA: 0x00032570 File Offset: 0x00030770
	private void LateUpdate()
	{
		if (!this.playDummyAnimation)
		{
			return;
		}
		int num = this.animator.getNumberOfPassedSprites() - 1;
		if (num - this.ShowDummyAtFrame >= this.DummyPositions.Length)
		{
			this.dummyTeslaCoil.gameObject.SetActive(false);
			this.playDummyAnimation = false;
			return;
		}
		if (num >= this.ShowDummyAtFrame && num < this.DummyPositions.Length)
		{
			this.dummyTeslaCoil.gameObject.SetActive(true);
		}
		else
		{
			this.dummyTeslaCoil.gameObject.SetActive(false);
		}
		if (this.dummyTeslaCoil.gameObject.activeSelf)
		{
			this.dummyTeslaCoil.transform.localPosition = this.DummyPositions[num - this.ShowDummyAtFrame] + this.DummyOffset;
			this.dummyTeslaCoil.transform.rotation = base.transform.rotation * Quaternion.Euler(0f, 0f, Mathf.Sign(base.transform.localScale.x) * this.DummyRotations[num - this.ShowDummyAtFrame]);
		}
	}

	// Token: 0x0600045C RID: 1116 RVA: 0x00032693 File Offset: 0x00030893
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (this.playerPhysics.IsGrounded())
		{
			this.playerPhysics.Move(Vec2.zero, simDeltaTime, true);
		}
	}

	// Token: 0x0400050D RID: 1293
	private SpriteAnimator animator;

	// Token: 0x0400050E RID: 1294
	private SpriteRenderer spriteRen;

	// Token: 0x0400050F RID: 1295
	private PlayerBody body;

	// Token: 0x04000510 RID: 1296
	private DPhysicsBox hitBox;

	// Token: 0x04000511 RID: 1297
	private Ability ability;

	// Token: 0x04000512 RID: 1298
	private PlayerPhysics playerPhysics;

	// Token: 0x04000513 RID: 1299
	private PlayerInfo playerInfo;

	// Token: 0x04000514 RID: 1300
	private IPlaceObject placeObject;

	// Token: 0x04000515 RID: 1301
	[SerializeField]
	private AnimationData animData;

	// Token: 0x04000516 RID: 1302
	[SerializeField]
	private SpriteRenderer dummyTeslaCoil;

	// Token: 0x04000517 RID: 1303
	[SerializeField]
	private Vector2[] DummyPositions;

	// Token: 0x04000518 RID: 1304
	[SerializeField]
	private float[] DummyRotations;

	// Token: 0x04000519 RID: 1305
	[SerializeField]
	private int ShowDummyAtFrame;

	// Token: 0x0400051A RID: 1306
	[SerializeField]
	private Vector2 DummyOffset;

	// Token: 0x0400051B RID: 1307
	[SerializeField]
	private GameObject ParticlePrefab;

	// Token: 0x0400051C RID: 1308
	[SerializeField]
	private Vec2 ParticlePlantOffset;

	// Token: 0x0400051D RID: 1309
	private ParticleSystem OnPlaceParticle;

	// Token: 0x0400051E RID: 1310
	private GameObject OnPlaceParticleObject;

	// Token: 0x0400051F RID: 1311
	private bool playDummyAnimation;
}
