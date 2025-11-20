using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200016D RID: 365
public class TeleportIndicator : MonoUpdatable, ISpell
{
	// Token: 0x06000C6D RID: 3181 RVA: 0x00074A48 File Offset: 0x00072C48
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.fixTrans = base.GetComponent<FixTransform>();
		this.body = base.GetComponent<BoplBody>();
		this.hurtbox = base.GetComponent<DPhysicsCircle>();
		this.playerLayer = LayerMask.NameToLayer("Player");
		this.abilityLayer = LayerMask.NameToLayer("ability");
		this.groundLayer = LayerMask.NameToLayer("wall");
		this.lethalTerrain = LayerMask.NameToLayer("LethalTerrain");
		this.particle = base.GetComponent<ParticleSystem>();
		this.scale = Fix.One;
	}

	// Token: 0x06000C6E RID: 3182 RVA: 0x00074AD6 File Offset: 0x00072CD6
	public void SetParticleColor(Color c)
	{
		this.coreParticleRef.startColor = Color.Lerp(Color.white, c, 0.8f);
	}

	// Token: 0x06000C6F RID: 3183 RVA: 0x00074AF3 File Offset: 0x00072CF3
	public void SetScale(Fix newScale)
	{
		Teleport.UpdateParticleScale(this.particle, newScale, this.scale);
		this.scale = newScale;
	}

	// Token: 0x06000C70 RID: 3184 RVA: 0x00074B10 File Offset: 0x00072D10
	public void AddScale(Fix scaleDiff)
	{
		Fix fix = Fix.Max(Fix.Min(this.scale + scaleDiff, this.maxScale), this.minScale);
		this.SetScale(fix);
	}

	// Token: 0x06000C71 RID: 3185 RVA: 0x00074B47 File Offset: 0x00072D47
	public void TeleportEveryoneLaterThisFrame(Vec2 position, Fix playerTeleportRadius)
	{
		this.playerTeleportPosition = position;
		this.playerTeleportRadius = playerTeleportRadius;
		this.teleportEveryoneThisFrame = true;
	}

	// Token: 0x06000C72 RID: 3186 RVA: 0x00074B5E File Offset: 0x00072D5E
	private void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(base.transform.position, (float)this.teleportRadius);
	}

	// Token: 0x06000C73 RID: 3187 RVA: 0x00074B7C File Offset: 0x00072D7C
	private void DoTeleport()
	{
		Player player = PlayerHandler.Get().GetPlayer(this.ownerId);
		Fix one = Fix.One;
		if (player != null)
		{
			one = player.Scale;
		}
		int num = DetPhysics.Get().CircleCastAll(this.playerTeleportPosition, this.playerTeleportRadius * one, this.teleportableThings, ref TeleportIndicator.playerObjectsBuffer);
		int num2 = DetPhysics.Get().CircleCastAll(this.fixTrans.position, this.teleportRadius * this.scale, this.teleportableThings, ref TeleportIndicator.indicatorObjectsBuffer);
		Vec2 vec = this.fixTrans.position - this.playerTeleportPosition;
		for (int i = 0; i < num; i++)
		{
			this.teleportObject(TeleportIndicator.playerObjectsBuffer[i].fixTrans, vec);
		}
		for (int j = 0; j < num2; j++)
		{
			bool flag = false;
			for (int k = 0; k < num; k++)
			{
				flag |= (TeleportIndicator.indicatorObjectsBuffer[j].instanceId == TeleportIndicator.playerObjectsBuffer[k].instanceId);
			}
			if (!flag)
			{
				this.teleportObject(TeleportIndicator.indicatorObjectsBuffer[j].fixTrans, -vec);
			}
		}
	}

	// Token: 0x06000C74 RID: 3188 RVA: 0x00074CB4 File Offset: 0x00072EB4
	private void teleportObject(FixTransform teleportedObj, Vec2 diff)
	{
		if (teleportedObj.gameObject.layer == this.groundLayer && !teleportedObj.CompareTag("boulder"))
		{
			return;
		}
		if (teleportedObj.gameObject.layer == this.lethalTerrain && teleportedObj.GetComponent<IPlatformAttachable>() != null)
		{
			return;
		}
		Fix rotation = teleportedObj.rotation;
		if (teleportedObj.gameObject.layer == this.playerLayer || teleportedObj.gameObject.layer == this.abilityLayer)
		{
			PlayerPhysics component = teleportedObj.GetComponent<PlayerPhysics>();
			PlayerBody playerBody = (component != null) ? component.GetPlayerBody() : null;
			if (playerBody != null && !playerBody.IsDestroyed)
			{
				playerBody.AttachRope(null, playerBody.topAttachment);
				component.GetPlayerBody().selfImposedVelocity = Vec2.zero;
			}
			if (component != null && !component.IsDestroyed)
			{
				component.UnGround(true, false);
			}
		}
		SpriteRenderer spriteRenderer = teleportedObj.GetComponent<SpriteRenderer>();
		if (spriteRenderer == null)
		{
			SlimeController component2 = teleportedObj.GetComponent<SlimeController>();
			spriteRenderer = ((component2 != null) ? component2.GetPlayerSprite() : null);
		}
		if (spriteRenderer != null)
		{
			TeleportedObjectEffect teleportedObjectEffect = FixTransform.InstantiateFixed<TeleportedObjectEffect>(this.teleportingSpriteEffectPrefab, teleportedObj.position, rotation);
			teleportedObjectEffect.Initialize(teleportedObj, spriteRenderer);
			SpriteRenderer component3 = teleportedObjectEffect.GetComponent<SpriteRenderer>();
			component3.sprite = spriteRenderer.sprite;
			if (spriteRenderer.gameObject.layer == LayerMask.NameToLayer("RigidBodyAffector"))
			{
				component3.sprite = null;
				SpriteRenderer component4 = component3.transform.GetChild(0).GetComponent<SpriteRenderer>();
				if (component4 != null)
				{
					component4.sprite = null;
				}
			}
			teleportedObj.position += diff;
			teleportedObj.gameObject.SetActive(false);
		}
	}

	// Token: 0x06000C75 RID: 3189 RVA: 0x00074E46 File Offset: 0x00073046
	public override void Init()
	{
	}

	// Token: 0x06000C76 RID: 3190 RVA: 0x00074E48 File Offset: 0x00073048
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (this.teleportEveryoneThisFrame)
		{
			this.DoTeleport();
			this.teleportEveryoneThisFrame = false;
			Updater.DestroyFix(this);
			Updater.DestroyFix(this.body);
			Updater.DestroyFix(this.hurtbox);
			Updater.DestroyFix(this.fixTrans);
			this.particle.main.simulationSpeed = 3.6f;
			this.particle.Stop();
		}
	}

	// Token: 0x04000EED RID: 3821
	private FixTransform fixTrans;

	// Token: 0x04000EEE RID: 3822
	private BoplBody body;

	// Token: 0x04000EEF RID: 3823
	private DPhysicsCircle hurtbox;

	// Token: 0x04000EF0 RID: 3824
	public Fix teleportRadius;

	// Token: 0x04000EF1 RID: 3825
	public ParticleSystem coreParticleRef;

	// Token: 0x04000EF2 RID: 3826
	private ParticleSystem particle;

	// Token: 0x04000EF3 RID: 3827
	private int playerLayer;

	// Token: 0x04000EF4 RID: 3828
	private int abilityLayer;

	// Token: 0x04000EF5 RID: 3829
	private int groundLayer;

	// Token: 0x04000EF6 RID: 3830
	private int lethalTerrain;

	// Token: 0x04000EF7 RID: 3831
	[NonSerialized]
	public int ownerId;

	// Token: 0x04000EF8 RID: 3832
	public Fix maxScale;

	// Token: 0x04000EF9 RID: 3833
	public Fix minScale;

	// Token: 0x04000EFA RID: 3834
	private Fix scale;

	// Token: 0x04000EFB RID: 3835
	private bool teleportEveryoneThisFrame;

	// Token: 0x04000EFC RID: 3836
	private Fix playerTeleportRadius;

	// Token: 0x04000EFD RID: 3837
	private Vec2 playerTeleportPosition;

	// Token: 0x04000EFE RID: 3838
	public LayerMask teleportableThings;

	// Token: 0x04000EFF RID: 3839
	private static PhysicsParent[] playerObjectsBuffer = new PhysicsParent[100];

	// Token: 0x04000F00 RID: 3840
	private static PhysicsParent[] indicatorObjectsBuffer = new PhysicsParent[100];

	// Token: 0x04000F01 RID: 3841
	public TeleportedObjectEffect teleportingSpriteEffectPrefab;
}
