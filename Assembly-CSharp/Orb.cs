using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000022 RID: 34
public class Orb : MonoUpdatable, ICollisionCallback
{
	// Token: 0x060000F7 RID: 247 RVA: 0x0000B86C File Offset: 0x00009A6C
	public void Initialize(Player player, int abilityButton012)
	{
		this.projectile.SetPlayerId(player.Id);
		this.body.velocity = Vec2.zero;
		this.arrow.enabled = true;
		this.state = Orb.OrbState.charging;
		this.prevScaleMod = Fix.One;
		this.ModifyScale(this.stopSize);
		this.hitbox.ManualInit();
		this.innerLocalPos = ((abilityButton012 == 0) ? this.innerLocalPos0 : ((abilityButton012 == 1) ? this.innerLocalPos1 : this.innerLocalPos2));
		this.innerCircle = base.transform.GetChild(1).GetComponent<SpriteRenderer>();
		this.UpdateInnerCirclePos();
		this.orbType = Orb.OrbType.orb;
		this.updateColor();
	}

	// Token: 0x060000F8 RID: 248 RVA: 0x0000B921 File Offset: 0x00009B21
	private void UpdateInnerCirclePos()
	{
		this.innerCircle.transform.position = this.innerLocalPos * (float)this.fixTrans.Scale + base.transform.position;
	}

	// Token: 0x060000F9 RID: 249 RVA: 0x0000B960 File Offset: 0x00009B60
	private void ModifyScale(Fix scaleMod)
	{
		Fix scale = scaleMod * this.fixTrans.Scale / this.prevScaleMod;
		this.hitbox.Scale = scale;
		this.prevScaleMod = scaleMod;
	}

	// Token: 0x060000FA RID: 250 RVA: 0x0000B9A0 File Offset: 0x00009BA0
	private void updateColor()
	{
		this.spriteRen.color = this.orbTypeColors[(int)this.orbType];
		this.arrow.color = this.orbTypeColors[(int)this.orbType];
		this.innerCircle.color = this.orbTypeColors[(int)this.orbType];
	}

	// Token: 0x060000FB RID: 251 RVA: 0x0000BA01 File Offset: 0x00009C01
	public void SetDirection(Vec2 dir)
	{
		if (dir == Vec2.zero)
		{
			dir = Vec2.up;
		}
		this.dir = dir;
		this.fixTrans.up = dir;
	}

	// Token: 0x060000FC RID: 252 RVA: 0x0000BA2A File Offset: 0x00009C2A
	public void SetOrbType(Orb.OrbType type)
	{
		this.orbType = type;
		this.updateColor();
	}

	// Token: 0x060000FD RID: 253 RVA: 0x0000BA39 File Offset: 0x00009C39
	public override void Init()
	{
	}

	// Token: 0x060000FE RID: 254 RVA: 0x0000BA3B File Offset: 0x00009C3B
	private void LateUpdate()
	{
		this.UpdateInnerCirclePos();
	}

	// Token: 0x060000FF RID: 255 RVA: 0x0000BA44 File Offset: 0x00009C44
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (this.delayedEnable && this.framesUntilEnable <= 0)
		{
			this.arrow.enabled = true;
			this.delayedEnable = false;
		}
		this.framesUntilEnable--;
		if (GameTime.IsTimeStopped())
		{
			return;
		}
		if (this.state == Orb.OrbState.charging)
		{
			this.body.velocity *= this.stopFriction01;
			this.ModifyScale(Fix.Lerp(this.prevScaleMod, this.stopSize, this.scaleLerpFactor01));
		}
		else
		{
			this.body.velocity *= this.friction01;
		}
		if (this.isFiringBeam)
		{
			Fix y = Fix.One;
			Fix fix = this.beamDuration;
			if (this.timeSinceBeamStart + this.exitScaleTime > fix && this.timeSinceBeamStart + this.exitScaleTime > fix)
			{
				Fix t = (this.exitScaleTime - (fix - this.timeSinceBeamStart)) / this.exitScaleTime;
				y = this.exitScaleAnim.Evaluate(t);
			}
			DetPhysics.BeamBody beamBody = new DetPhysics.BeamBody
			{
				ownerId = this.projectile.PlayerOwnerId,
				colors = this.beamColors,
				direction = Vec2.down,
				scale = Fix.One * y,
				position = this.body.position + Vec2.down * (this.hitbox.radius + (Fix)0.1),
				distance = DetPhysics.Get().maxBeamDistance,
				timePassed = this.timeSinceBeamStart,
				id = base.HierarchyNumber
			};
			if (beamBody.position.y >= Constants.WATER_HEIGHT || Constants.leveltype == LevelType.space)
			{
				DetPhysics.Get().AddBeamBody(beamBody);
			}
			this.timeSinceBeamStart += SimDeltaTime;
			if (this.timeSinceBeamStart > this.beamDuration)
			{
				this.isFiringBeam = false;
				this.timeSinceBeamStart = Fix.Zero;
			}
		}
		if (this.bounces > 30)
		{
			Updater.DestroyFix(base.gameObject);
		}
	}

	// Token: 0x06000100 RID: 256 RVA: 0x0000BC90 File Offset: 0x00009E90
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.projectile = base.GetComponent<Projectile>();
		this.fixTrans = base.GetComponent<FixTransform>();
		this.hitbox = base.GetComponent<DPhysicsCircle>();
		this.body = base.GetComponent<BoplBody>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.hitbox.RegisterCollisionCallback(this);
		this.arrow = base.transform.GetChild(0).GetComponent<SpriteRenderer>();
		this.arrow.enabled = false;
		this.shootQuantum = base.GetComponent<ShootQuantum>();
		this.shootScaleChanges = base.GetComponents<ShootScaleChange>();
		this.shootDuplicator = base.GetComponent<ShootDuplicator>();
	}

	// Token: 0x06000101 RID: 257 RVA: 0x0000BD34 File Offset: 0x00009F34
	private bool ignoreCollision(int hierarchyNumber)
	{
		int simulationTicks = Updater.SimulationTicks;
		bool flag = false;
		for (int i = 0; i < this.colliders.Length; i++)
		{
			flag |= (this.colliders[i].hierarchyNumber == hierarchyNumber);
			if (this.colliders[i].hierarchyNumber == hierarchyNumber && simulationTicks > this.colliders[i].simulationTickOfLastBounce + 20)
			{
				this.colliders[i].simulationTickOfLastBounce = simulationTicks;
				return false;
			}
		}
		if (!flag)
		{
			this.colliders[this.ringBufferHead] = new Orb.HitObject
			{
				hierarchyNumber = hierarchyNumber,
				simulationTickOfLastBounce = simulationTicks
			};
			this.ringBufferHead = (this.ringBufferHead + 1) % 30;
			return false;
		}
		return true;
	}

	// Token: 0x06000102 RID: 258 RVA: 0x0000BDF4 File Offset: 0x00009FF4
	void ICollisionCallback.OnCollide(CollisionInformation collision)
	{
		bool flag = collision.layer == LayerMask.NameToLayer("wall");
		if (collision.layer == LayerMask.NameToLayer("Explosion") || collision.layer == LayerMask.NameToLayer("Rope"))
		{
			return;
		}
		if (this.orbType == Orb.OrbType.orb)
		{
			AudioManager.Get().PlayWithRandomPitchVariation("spawnOrb", 0.2f);
		}
		if (this.ignoreCollision(collision.colliderPP.hierarchyNumber))
		{
			return;
		}
		if (flag)
		{
			collision.normal = collision.colliderPP.fixTrans.GetComponent<StickyRoundedRectangle>().currentNormal(collision.contactPoint);
		}
		if (flag)
		{
			this.body.velocity = this.wallAcc * collision.normal;
		}
		else
		{
			collision.normal = Vec2.NormalizedSafe(collision.colliderPP.fixTrans.position - this.fixTrans.position);
			this.body.velocity = -this.wallAcc * collision.normal;
		}
		if (collision.layer == LayerMask.NameToLayer("Player"))
		{
			PlayerBody component = collision.colliderPP.fixTrans.GetComponent<PlayerBody>();
			if (component)
			{
				component.AddForce(collision.normal * this.playerForce);
			}
		}
		Tools.Debug_DrawLine(collision.contactPoint, collision.contactPoint + this.body.velocity / (Fix)4L, Color.red, 4f);
		this.bounces++;
		if (this.orbType == Orb.OrbType.duplicator && collision.colliderPP.fixTrans.IsDuplicated && this.simTicksAtLastDuplication + 20 > Updater.SimulationTicks)
		{
			return;
		}
		switch (this.orbType)
		{
		case Orb.OrbType.orb:
			break;
		case Orb.OrbType.blink:
		{
			RaycastInformation hit = new RaycastInformation
			{
				pp = collision.colliderPP,
				farDist = Fix.Zero,
				farPos = collision.contactPoint,
				layer = collision.layer,
				nearDist = Fix.Zero,
				nearPos = collision.contactPoint
			};
			bool flag2 = true;
			this.shootQuantum.BlinkObject(hit, collision.contactPoint, this.dir, this.dir, ref flag2, this.projectile.PlayerOwnerId, true);
			this.shootQuantum.spawnRayCastEffect((Vector2)collision.contactPoint, (Vector2)this.dir, 0f, true, collision.normal, false);
			AudioManager.Get().Play("laserShoot");
			return;
		}
		case Orb.OrbType.grow:
		{
			RaycastInformation hit2 = new RaycastInformation
			{
				pp = collision.colliderPP,
				farDist = Fix.Zero,
				farPos = collision.contactPoint,
				layer = collision.layer,
				nearDist = Fix.Zero,
				nearPos = collision.contactPoint
			};
			bool flag3 = true;
			ShootScaleChange shootScaleChange = this.shootScaleChanges[0];
			shootScaleChange.ApplyScaleChange(hit2, collision.contactPoint, this.dir, ref flag3, this.projectile.PlayerOwnerId);
			shootScaleChange.spawnRayCastEffect((Vector2)collision.contactPoint, (Vector2)this.dir, 0f, true, false);
			AudioManager.Get().Play("grow");
			AudioManager.Get().Play("shrink");
			return;
		}
		case Orb.OrbType.shrink:
		{
			RaycastInformation hit3 = new RaycastInformation
			{
				pp = collision.colliderPP,
				farDist = Fix.Zero,
				farPos = collision.contactPoint,
				layer = collision.layer,
				nearDist = Fix.Zero,
				nearPos = collision.contactPoint
			};
			bool flag4 = true;
			ShootScaleChange shootScaleChange2 = this.shootScaleChanges[1];
			shootScaleChange2.ApplyScaleChange(hit3, collision.contactPoint, this.dir, ref flag4, this.projectile.PlayerOwnerId);
			shootScaleChange2.spawnRayCastEffect((Vector2)collision.contactPoint, (Vector2)this.dir, 0f, true, false);
			AudioManager.Get().Play("shrink");
			return;
		}
		case Orb.OrbType.duplicator:
		{
			RaycastInformation hit4 = new RaycastInformation
			{
				pp = collision.colliderPP,
				farDist = Fix.Zero,
				farPos = collision.contactPoint,
				layer = collision.layer,
				nearDist = Fix.Zero,
				nearPos = collision.contactPoint
			};
			bool flag5 = true;
			if (collision.layer == LayerMask.NameToLayer("Player"))
			{
				int playerId = collision.colliderPP.fixTrans.GetComponent<IPlayerIdHolder>().GetPlayerId();
				if (Updater.SimulationTicks < this.lastPlayerClonedTick + 20 && this.lastPlayerClonedId == playerId)
				{
					return;
				}
				this.lastPlayerClonedId = playerId;
				this.lastPlayerClonedTick = Updater.SimulationTicks;
			}
			this.simTicksAtLastDuplication = Updater.SimulationTicks;
			this.shootDuplicator.ApplyDuplicationEffect(hit4, collision.colliderPP.fixTrans.position, collision.contactPoint, collision.colliderPP.fixTrans.gameObject, -collision.normal, this.fixTrans.position, collision.layer, this.projectile.PlayerOwnerId, ref flag5, true);
			this.shootDuplicator.spawnRayCastEffect((Vector2)collision.contactPoint, (Vector2)collision.normal, 0.01f, true, false);
			AudioManager.Get().PlayRandomWithPrefix("beamSparks", 0f);
			break;
		}
		default:
			return;
		}
	}

	// Token: 0x06000103 RID: 259 RVA: 0x0000C368 File Offset: 0x0000A568
	public void Release(Vec2 dir)
	{
		if (dir == Vec2.zero)
		{
			dir = Vec2.up;
		}
		this.dir = dir;
		this.body.velocity = dir * this.speed;
		this.projectile.canHurtOwner = true;
		this.arrow.enabled = false;
		this.state = Orb.OrbState.released;
		this.ModifyScale(this.travelSize);
	}

	// Token: 0x06000104 RID: 260 RVA: 0x0000C3D2 File Offset: 0x0000A5D2
	public void Stop()
	{
		this.state = Orb.OrbState.charging;
		this.arrow.enabled = false;
		this.delayedEnable = true;
		this.framesUntilEnable = 1;
	}

	// Token: 0x06000105 RID: 261 RVA: 0x0000C3F5 File Offset: 0x0000A5F5
	public bool killsOnContact()
	{
		return this.orbType == Orb.OrbType.orb;
	}

	// Token: 0x06000106 RID: 262 RVA: 0x0000C400 File Offset: 0x0000A600
	public void ApplyBeam(DetPhysics.BeamBody beamBody)
	{
		if (this.orbType != Orb.OrbType.beam)
		{
			this.beamCharge01 = Fix.Zero;
			this.orbType = Orb.OrbType.beam;
			this.isFiringBeam = false;
			this.beamColors = beamBody.colors;
			this.updateColor();
		}
		this.beamCharge01 += this.beamChargeRate01 * GameTime.FixedTimeStep;
		if (this.beamCharge01 > Fix.One)
		{
			this.beamCharge01 = Fix.One;
			this.isFiringBeam = true;
		}
	}

	// Token: 0x0400017B RID: 379
	private Orb.OrbState state;

	// Token: 0x0400017C RID: 380
	private Color[] orbTypeColors = new Color[]
	{
		Color.black,
		Color.cyan,
		(Color.green + Color.yellow) * 0.5f,
		(Color.red + Color.yellow) * 0.5f,
		Color.blue,
		Color.red
	};

	// Token: 0x0400017D RID: 381
	[NonSerialized]
	public Orb.OrbType orbType;

	// Token: 0x0400017E RID: 382
	public Fix speed;

	// Token: 0x0400017F RID: 383
	private Vector3 innerLocalPos;

	// Token: 0x04000180 RID: 384
	private SpriteRenderer innerCircle;

	// Token: 0x04000181 RID: 385
	public Vector2 innerLocalPos0;

	// Token: 0x04000182 RID: 386
	public Vector2 innerLocalPos1;

	// Token: 0x04000183 RID: 387
	public Vector2 innerLocalPos2;

	// Token: 0x04000184 RID: 388
	private Fix prevScaleMod;

	// Token: 0x04000185 RID: 389
	private Vec2 dir;

	// Token: 0x04000186 RID: 390
	public Fix friction01;

	// Token: 0x04000187 RID: 391
	public Fix stopFriction01;

	// Token: 0x04000188 RID: 392
	public Fix stoppingAcc;

	// Token: 0x04000189 RID: 393
	public Fix stopSize;

	// Token: 0x0400018A RID: 394
	public Fix travelSize;

	// Token: 0x0400018B RID: 395
	public Fix scaleLerpFactor01;

	// Token: 0x0400018C RID: 396
	public Fix playerForce;

	// Token: 0x0400018D RID: 397
	public Fix exitScaleTime;

	// Token: 0x0400018E RID: 398
	public AnimationCurveFixed exitScaleAnim;

	// Token: 0x0400018F RID: 399
	private ShootQuantum shootQuantum;

	// Token: 0x04000190 RID: 400
	private ShootScaleChange[] shootScaleChanges;

	// Token: 0x04000191 RID: 401
	private ShootDuplicator shootDuplicator;

	// Token: 0x04000192 RID: 402
	private const int ringBuffersize = 30;

	// Token: 0x04000193 RID: 403
	private Orb.HitObject[] colliders = new Orb.HitObject[30];

	// Token: 0x04000194 RID: 404
	private int ringBufferHead;

	// Token: 0x04000195 RID: 405
	private int lastPlayerClonedId;

	// Token: 0x04000196 RID: 406
	private int lastPlayerClonedTick;

	// Token: 0x04000197 RID: 407
	private const int maxBouncesBeforeSelfDestroy = 30;

	// Token: 0x04000198 RID: 408
	private int bounces;

	// Token: 0x04000199 RID: 409
	private const int ticksBetweenBounces = 20;

	// Token: 0x0400019A RID: 410
	private int simTicksAtLastDuplication = -1000;

	// Token: 0x0400019B RID: 411
	private Fix timeSinceBeamStart;

	// Token: 0x0400019C RID: 412
	public Fix beamDuration;

	// Token: 0x0400019D RID: 413
	private DetPhysics.BeamColors beamColors;

	// Token: 0x0400019E RID: 414
	public Fix wallAcc;

	// Token: 0x0400019F RID: 415
	private SpriteRenderer arrow;

	// Token: 0x040001A0 RID: 416
	private SpriteRenderer spriteRen;

	// Token: 0x040001A1 RID: 417
	[NonSerialized]
	public FixTransform fixTrans;

	// Token: 0x040001A2 RID: 418
	private Projectile projectile;

	// Token: 0x040001A3 RID: 419
	private DPhysicsCircle hitbox;

	// Token: 0x040001A4 RID: 420
	private BoplBody body;

	// Token: 0x040001A5 RID: 421
	private bool delayedEnable;

	// Token: 0x040001A6 RID: 422
	private int framesUntilEnable;

	// Token: 0x040001A7 RID: 423
	private bool isFiringBeam;

	// Token: 0x040001A8 RID: 424
	private Fix beamCharge01;

	// Token: 0x040001A9 RID: 425
	public Fix beamChargeRate01;

	// Token: 0x0200017F RID: 383
	public enum OrbState
	{
		// Token: 0x04000F86 RID: 3974
		charging,
		// Token: 0x04000F87 RID: 3975
		released,
		// Token: 0x04000F88 RID: 3976
		bounced
	}

	// Token: 0x02000180 RID: 384
	public enum OrbType
	{
		// Token: 0x04000F8A RID: 3978
		orb,
		// Token: 0x04000F8B RID: 3979
		blink,
		// Token: 0x04000F8C RID: 3980
		grow,
		// Token: 0x04000F8D RID: 3981
		shrink,
		// Token: 0x04000F8E RID: 3982
		duplicator,
		// Token: 0x04000F8F RID: 3983
		beam
	}

	// Token: 0x02000181 RID: 385
	public struct HitObject
	{
		// Token: 0x04000F90 RID: 3984
		public int hierarchyNumber;

		// Token: 0x04000F91 RID: 3985
		public int simulationTickOfLastBounce;
	}
}
