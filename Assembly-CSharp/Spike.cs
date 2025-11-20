using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000081 RID: 129
public class Spike : MonoUpdatable, IAbilityComponent
{
	// Token: 0x060004FD RID: 1277 RVA: 0x0003B642 File Offset: 0x00039842
	public void OnScaleChanged(Fix scaleMultiplier)
	{
	}

	// Token: 0x060004FE RID: 1278 RVA: 0x0003B644 File Offset: 0x00039844
	public override void Init()
	{
	}

	// Token: 0x060004FF RID: 1279 RVA: 0x0003B648 File Offset: 0x00039848
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animator = base.GetComponent<SpriteAnimator>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.body = base.GetComponent<PlayerBody>();
		this.hitBox = base.GetComponent<DPhysicsBox>();
		this.ability = base.GetComponent<Ability>();
		this.playerPhysics = base.GetComponent<PlayerPhysics>();
		this.dustParticle = UnityEngine.Object.Instantiate<GameObject>(this.dustParticlePrefab, base.transform.position, Quaternion.identity).GetComponentInChildren<ParticleSystem>();
		this.dustParticleFar = UnityEngine.Object.Instantiate<GameObject>(this.dustParticle2Prefab, base.transform.position, Quaternion.identity).GetComponentInChildren<ParticleSystem>();
		this.shakeCam = GameObject.FindGameObjectWithTag("ShakableCamera").GetComponent<ShakableCamera>();
	}

	// Token: 0x06000500 RID: 1280 RVA: 0x0003B704 File Offset: 0x00039904
	public void OnEnterAbility()
	{
		this.spriteRen.enabled = true;
		this.playerInfo = this.ability.GetPlayerInfo();
		this.spriteRen.material = this.playerInfo.playerMaterial;
		this.body.rotation = this.playerInfo.rotation;
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("cast"), new Action(this.CastSpike));
		this.playerPhysics.SyncPhysicsTo(this.playerInfo);
		this.hitBox.UpdatePhysicsPositions();
		this.body.position = this.playerInfo.position;
		float x = (float)(this.playerInfo.isFacingRight ? 1 : -1);
		base.transform.localScale = new Vector3(x, base.transform.localScale.y, base.transform.localScale.z);
	}

	// Token: 0x06000501 RID: 1281 RVA: 0x0003B7F8 File Offset: 0x000399F8
	private void CastSpike()
	{
		StickyRoundedRectangle attachedGround = this.playerPhysics.getAttachedGround();
		if (attachedGround == null || attachedGround.IsDestroyed || !attachedGround.ThisGameObject().activeInHierarchy)
		{
			this.ExitAbility();
			return;
		}
		this.groundRect = attachedGround.GetComponent<DPhysicsRoundedRect>();
		if (this.currentSpike != null)
		{
			Updater.DestroyFix(this.currentSpike.gameObject);
		}
		Vec2 vec = attachedGround.currentNormal(this.body.position);
		Fix zero = Fix.Zero;
		Fix zero2 = Fix.Zero;
		if (!Raycast.RayCastRoundedRect(this.body.position, -vec, this.groundRect.GetRoundedRect(), out zero, out zero2))
		{
			MonoBehaviour.print("Spike raycast inexplicibly missed");
			this.ExitAbility();
			return;
		}
		Vec2 vec2 = this.body.position - vec * zero2;
		AudioManager.Get().Play("spikeRock");
		this.dustParticle.transform.parent.position = base.transform.position;
		this.dustParticle.transform.parent.up = base.transform.up;
		this.dustParticle.Play();
		this.dustParticleFar.transform.parent.position = (Vector3)vec2;
		this.dustParticleFar.transform.parent.up = base.transform.up;
		this.dustParticleFar.Play();
		this.shakeCam.AddTrauma(this.trauma);
		Vec2 pos = vec2;
		this.currentSpike = FixTransform.InstantiateFixed<SpikeAttack>(this.spikePrefab, pos);
		FixTransform component = this.currentSpike.GetComponent<FixTransform>();
		component.up = vec;
		component.transform.SetParent(this.groundRect.transform);
		this.currentSpike.transform.localScale = new Vector3(1f / attachedGround.transform.localScale.x, 1f / attachedGround.transform.localScale.x, 1f);
		this.currentSpike.Initialize(vec2, this.surfaceOffset, attachedGround, this.hitBox.Scale, true, false);
		attachedGround.GetGroundBody().AddForceAtPosition(vec * this.castForce, this.body.position, ForceMode2D.Force);
		this.animator.beginAnimThenDoAction(this.animData.GetAnimation("recover"), delegate
		{
			this.ExitAbility();
		});
	}

	// Token: 0x06000502 RID: 1282 RVA: 0x0003BA70 File Offset: 0x00039C70
	public void ExitAbility(AbilityExitInfo exitInfo)
	{
		this.body.rotation = Fix.Zero;
		exitInfo.groundedSpeed = Vec2.Magnitude(this.body.selfImposedVelocity);
		exitInfo.isGrounded = this.playerPhysics.IsGrounded();
		exitInfo.isFacingRight = this.playerInfo.isFacingRight;
		exitInfo.radius = this.playerPhysics.radius;
		if (this.playerPhysics.IsGrounded())
		{
			this.playerPhysics.getAttachedGround().currentNormal(this.body.position);
			exitInfo.position = this.body.position;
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
		this.ability.ExitAbility(exitInfo);
	}

	// Token: 0x06000503 RID: 1283 RVA: 0x0003BB90 File Offset: 0x00039D90
	private void ExitAbility()
	{
		this.ExitAbility(default(AbilityExitInfo));
	}

	// Token: 0x06000504 RID: 1284 RVA: 0x0003BBAC File Offset: 0x00039DAC
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (this.playerPhysics.IsGrounded())
		{
			this.playerPhysics.Move(Vec2.zero, simDeltaTime, true);
		}
	}

	// Token: 0x04000649 RID: 1609
	private SpriteAnimator animator;

	// Token: 0x0400064A RID: 1610
	private SpriteRenderer spriteRen;

	// Token: 0x0400064B RID: 1611
	private PlayerBody body;

	// Token: 0x0400064C RID: 1612
	private DPhysicsBox hitBox;

	// Token: 0x0400064D RID: 1613
	private Ability ability;

	// Token: 0x0400064E RID: 1614
	private PlayerPhysics playerPhysics;

	// Token: 0x0400064F RID: 1615
	private PlayerInfo playerInfo;

	// Token: 0x04000650 RID: 1616
	private SpikeAttack currentSpike;

	// Token: 0x04000651 RID: 1617
	private DPhysicsRoundedRect groundRect;

	// Token: 0x04000652 RID: 1618
	private ParticleSystem dustParticle;

	// Token: 0x04000653 RID: 1619
	private ParticleSystem dustParticleFar;

	// Token: 0x04000654 RID: 1620
	[SerializeField]
	private GameObject dustParticlePrefab;

	// Token: 0x04000655 RID: 1621
	[SerializeField]
	private GameObject dustParticle2Prefab;

	// Token: 0x04000656 RID: 1622
	[SerializeField]
	private AnimationData animData;

	// Token: 0x04000657 RID: 1623
	private ShakableCamera shakeCam;

	// Token: 0x04000658 RID: 1624
	[SerializeField]
	private SpikeAttack spikePrefab;

	// Token: 0x04000659 RID: 1625
	[SerializeField]
	private Fix surfaceOffset = (Fix)0.5f;

	// Token: 0x0400065A RID: 1626
	[SerializeField]
	private float trauma = 0.3f;

	// Token: 0x0400065B RID: 1627
	[SerializeField]
	private Fix castForce = (Fix)10L;
}
