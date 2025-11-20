using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000028 RID: 40
public class RopeHook : MonoUpdatable, ICollisionCallback
{
	// Token: 0x0600012F RID: 303 RVA: 0x0000D98E File Offset: 0x0000BB8E
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.hitbox = base.GetComponent<DPhysicsCircle>();
		this.fixTrans = base.GetComponent<FixTransform>();
		this.ropeAttachment = base.GetComponent<RopeAttachment>();
		this.hitbox.RegisterCollisionCallback(this);
	}

	// Token: 0x06000130 RID: 304 RVA: 0x0000D9C8 File Offset: 0x0000BBC8
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (this == null || base.IsDestroyed)
		{
			return;
		}
		this.ropeBody.SetTimeInAir(Fix.Zero, this.topAttachment);
		Fix fix = this.segmentSpeedFalloff01;
		int num = 2;
		while (num < this.ropeBody.segmentCount && num < this.segmentsAffectedBySpeed)
		{
			this.ropeBody.segment[this.ropeBody.segmentCount - num] += this.velocity * SimDeltaTime * fix;
			fix *= this.segmentSpeedFalloff01;
			num++;
		}
		this.timePassed += SimDeltaTime;
		if (this.timePassed > this.timeUntilFall)
		{
			Updater.DestroyFix(this.rope.gameObject);
			Updater.DestroyFix(base.gameObject);
			this.ropeBody.enabled = false;
			this.ropeBody.disabledThisFrame = true;
			return;
		}
		this.hitbox.position += this.velocity * SimDeltaTime;
	}

	// Token: 0x06000131 RID: 305 RVA: 0x0000DAEC File Offset: 0x0000BCEC
	public void Initialize(RopeBody ropeBody, bool topAttachment, Vec2 velocity, Rope rope, int endPlayerId)
	{
		this.endPlayerId = endPlayerId;
		this.ropeBody = ropeBody;
		this.velocity = velocity;
		this.topAttachment = topAttachment;
		this.rope = rope;
		if (Constants.leveltype == LevelType.grass)
		{
			this.ropeAttachment.GetComponent<SpriteRenderer>().color = Color.black;
		}
		else
		{
			this.ropeAttachment.GetComponent<SpriteRenderer>().color = Color.white;
		}
		this.hitbox.ManualInit();
		this.ropeAttachment.AttachToNonPlatform(this.fixTrans, Vec2.zero, ropeBody, topAttachment);
	}

	// Token: 0x06000132 RID: 306 RVA: 0x0000DB74 File Offset: 0x0000BD74
	public void OnCollide(CollisionInformation collision)
	{
		if (this == null || base.IsDestroyed || this.ropeBody == null || !this.ropeBody.enabled)
		{
			return;
		}
		Vec2 v = collision.collider.Pos();
		if (collision.layer == LayerMask.NameToLayer("LethalTerrain") || collision.layer == LayerMask.NameToLayer("NonLethalTerrain") || collision.layer == LayerMask.NameToLayer("wall"))
		{
			if (!collision.collider.OverlapPoint(this.fixTrans.position))
			{
				return;
			}
			v = this.fixTrans.position;
		}
		else
		{
			Debug.DrawRay((Vector3)this.fixTrans.position, Vector2.up * 2f, Color.cyan, 10f);
			Debug.DrawRay((Vector3)this.fixTrans.position, Vector2.right * 2f, Color.cyan, 10f);
			Debug.DrawRay((Vector3)this.fixTrans.position, -Vector2.up * 2f, Color.cyan, 10f);
			Debug.DrawRay((Vector3)this.fixTrans.position, -Vector2.right * 2f, Color.cyan, 10f);
		}
		if (collision.layer == LayerMask.NameToLayer("Player"))
		{
			IPlayerIdHolder component = collision.colliderPP.fixTrans.GetComponent<IPlayerIdHolder>();
			if (component == null)
			{
				return;
			}
			if (component.GetPlayerId() == this.endPlayerId || component.GetPlayerId() == (int)this.ropeBody.ownerId)
			{
				return;
			}
		}
		UnityEngine.Object.Instantiate<ParticleSystem>(this.onHitParticlePrefab, (Vector2)collision.contactPoint, Quaternion.identity).transform.up = (base.transform.position - (Vector2)collision.contactPoint).normalized;
		if (this.rope != null)
		{
			this.rope.hookArrived = true;
		}
		if (collision.layer == LayerMask.NameToLayer("wall"))
		{
			this.ropeBody.mass_start = Fix.One;
			this.ropeBody.force_start = Vec2.zero;
			if (this.ropeBody.timeSinceHookArrived < 0L)
			{
				this.ropeBody.timeSinceHookArrived = Fix.Zero;
			}
			AudioManager.Get().Play("hookshotOnHit");
			this.ropeAttachment.AttachToPlatform(this.fixTrans.position, collision.colliderPP.fixTrans.GetComponent<StickyRoundedRectangle>(), this.ropeBody, true);
		}
		else if (collision.layer == LayerMask.NameToLayer("Player"))
		{
			AudioManager.Get().Play("hookshotHitPlayer");
			PlayerBody component2 = collision.colliderPP.fixTrans.GetComponent<PlayerBody>();
			if (!(component2 == null))
			{
				if (component2.ropeBody != null && component2.ropeBody.number != this.ropeBody.number)
				{
					component2.ropeBody.Dettach(true);
					component2.ropeBody.Dettach(false);
					component2.ropeBody = null;
				}
				component2.AttachRope(this.ropeBody, true);
				if (this.ropeBody.timeSinceHookArrived < 0L)
				{
					this.ropeBody.timeSinceHookArrived = Fix.Zero;
				}
				Updater.DestroyFix(base.gameObject);
				return;
			}
			this.ropeBody.mass_start = Fix.One;
			this.ropeBody.force_start = Vec2.zero;
			Vec2 vec = v - collision.colliderPP.fixTrans.position;
			Vec2 u = new Vec2(-collision.colliderPP.fixTrans.rotation);
			vec = Vec2.ComplexMul(vec, u) / collision.colliderPP.fixTrans.Scale;
			this.ropeAttachment.AttachToNonPlatform(collision.colliderPP.fixTrans, vec, this.ropeBody, true);
			if (this.ropeBody.timeSinceHookArrived < 0L)
			{
				this.ropeBody.timeSinceHookArrived = Fix.Zero;
			}
		}
		else
		{
			if (collision.layer != LayerMask.NameToLayer("LethalTerrain") && collision.layer != LayerMask.NameToLayer("NonLethalTerrain") && collision.layer != LayerMask.NameToLayer("Projectile") && collision.layer != LayerMask.NameToLayer("item") && collision.layer != LayerMask.NameToLayer("RigidBodyAffector") && collision.layer != LayerMask.NameToLayer("orb"))
			{
				return;
			}
			this.ropeBody.mass_start = Fix.One;
			this.ropeBody.force_start = Vec2.zero;
			AudioManager.Get().Play("hookshotOnHit");
			Vec2 vec2 = v - collision.colliderPP.fixTrans.position;
			Vec2 u2 = new Vec2(-collision.colliderPP.fixTrans.rotation);
			vec2 = Vec2.ComplexMul(vec2, u2) / collision.colliderPP.fixTrans.Scale;
			this.ropeAttachment.AttachToNonPlatform(collision.colliderPP.fixTrans, vec2, this.ropeBody, true);
			this.ropeAttachment.blackHole = collision.colliderPP.fixTrans.GetComponent<BlackHole>();
			if (this.ropeBody.timeSinceHookArrived < 0L)
			{
				this.ropeBody.timeSinceHookArrived = Fix.Zero;
			}
		}
		if (this.hitbox != null && !this.hitbox.IsDestroyed)
		{
			Updater.DestroyFix(this.hitbox);
		}
		if (!base.IsDestroyed)
		{
			Updater.DestroyFix(this);
		}
	}

	// Token: 0x06000133 RID: 307 RVA: 0x0000E141 File Offset: 0x0000C341
	public override void Init()
	{
	}

	// Token: 0x040001EB RID: 491
	private DPhysicsCircle hitbox;

	// Token: 0x040001EC RID: 492
	private FixTransform fixTrans;

	// Token: 0x040001ED RID: 493
	public ParticleSystem onHitParticlePrefab;

	// Token: 0x040001EE RID: 494
	public int segmentsAffectedBySpeed = 8;

	// Token: 0x040001EF RID: 495
	public Fix segmentSpeedFalloff01;

	// Token: 0x040001F0 RID: 496
	public Fix timeUntilFall;

	// Token: 0x040001F1 RID: 497
	private Fix timePassed;

	// Token: 0x040001F2 RID: 498
	private Vec2 velocity;

	// Token: 0x040001F3 RID: 499
	private int endPlayerId;

	// Token: 0x040001F4 RID: 500
	private bool topAttachment;

	// Token: 0x040001F5 RID: 501
	private RopeBody ropeBody;

	// Token: 0x040001F6 RID: 502
	private RopeAttachment ropeAttachment;

	// Token: 0x040001F7 RID: 503
	private Rope rope;
}
