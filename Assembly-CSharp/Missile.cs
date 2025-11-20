using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000B4 RID: 180
public class Missile : MonoUpdatable, ICollisionCallback
{
	// Token: 0x0600068F RID: 1679 RVA: 0x00045CA3 File Offset: 0x00043EA3
	public override void Init()
	{
		this.spawnTime = Time.time;
		AudioManager.Get().Play("startEngine");
	}

	// Token: 0x06000690 RID: 1680 RVA: 0x00045CC0 File Offset: 0x00043EC0
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.hitbox = base.GetComponent<IPhysicsCollider>();
		this.hitbox.RegisterCollisionCallback(this);
		this.body = base.GetComponent<BoplBody>();
		this.item = base.GetComponent<Item>();
		this.fixTrans = base.GetComponent<FixTransform>();
		this.spriteAnimator = base.GetComponent<SpriteAnimator>();
		this.particleSmoke = UnityEngine.Object.Instantiate<ParticleSystem>(this.particleSmokePrefab);
		this.UpdateParticlePosition();
	}

	// Token: 0x06000691 RID: 1681 RVA: 0x00045D34 File Offset: 0x00043F34
	private void OnDestroy()
	{
		if (this.particleSmoke != null && this != null)
		{
			this.particleSmoke.main.stopAction = ParticleSystemStopAction.Destroy;
			this.particleSmoke.Play();
			this.particleSmoke.Stop();
		}
		AudioManager.Get().Play("endEngine");
	}

	// Token: 0x06000692 RID: 1682 RVA: 0x00045D94 File Offset: 0x00043F94
	public void SteerAnimation(bool right)
	{
		if (this.isSteeringRight != right)
		{
			this.isSteeringRight = right;
			if (right)
			{
				int num = this.spriteAnimator.getNumberOfPassedSprites() - 1;
				int num2 = this.animData.GetAnimation("rocketR").Length;
				this.spriteAnimator.beginAnimation(this.animData.GetAnimation("rocketR"));
				this.spriteAnimator.SkipToSpriteOfIndex(num2 - num - 1);
				return;
			}
			int num3 = this.spriteAnimator.getNumberOfPassedSprites() - 1;
			int num4 = this.animData.GetAnimation("rocketL").Length;
			this.spriteAnimator.beginAnimation(this.animData.GetAnimation("rocketL"));
			this.spriteAnimator.SkipToSpriteOfIndex(num4 - num3 - 1);
		}
	}

	// Token: 0x06000693 RID: 1683 RVA: 0x00045E50 File Offset: 0x00044050
	public void Stabilize()
	{
		this.instabilityTicks = 0;
	}

	// Token: 0x06000694 RID: 1684 RVA: 0x00045E5C File Offset: 0x0004405C
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.instabilityTicks++;
		if (this.instabilityTicks >= 3)
		{
			if (!this.instable)
			{
				this.flameAnimator.transform.localScale *= this.flameSizeIncrease;
				this.flameAnimator.Init();
				this.instable = true;
			}
			if (!GameTime.IsTimeStopped() && !this.body.IsBeingHeld())
			{
				this.body.AddForce(this.fixTrans.up * this.instabilityAccel, ForceMode2D.Force);
			}
			this.particleSmoke.emission.rateOverTime = 150f;
		}
		else if (Vec2.Dot(this.fixTrans.up, this.body.velocity) < this.minimumForwardsSpeed && !GameTime.IsTimeStopped() && !this.body.IsBeingHeld())
		{
			this.body.AddForce(this.fixTrans.up * this.accel, ForceMode2D.Force);
		}
		if (GameTime.IsTimeStopped() && this.particleSmoke != null)
		{
			if (!this.particleSmoke.isPaused)
			{
				this.particleSmoke.Pause();
			}
			return;
		}
		if (this.particleSmoke.isPaused)
		{
			this.particleSmoke.Play();
		}
	}

	// Token: 0x06000695 RID: 1685 RVA: 0x00045FB7 File Offset: 0x000441B7
	private void OnDisable()
	{
		if (this.particleSmoke != null && this != null)
		{
			this.particleSmoke.Stop();
		}
	}

	// Token: 0x06000696 RID: 1686 RVA: 0x00045FDC File Offset: 0x000441DC
	private void OnEnable()
	{
		if (!GameTime.IsTimeStopped() && this.particleSmoke != null)
		{
			ParticleSystem particleSystem = this.particleSmoke;
			if (particleSystem != null)
			{
				particleSystem.Play();
			}
		}
		if (this.particleSmoke == null)
		{
			this.particleSmoke = UnityEngine.Object.Instantiate<ParticleSystem>(this.particleSmokePrefab);
			this.UpdateParticlePosition();
		}
	}

	// Token: 0x06000697 RID: 1687 RVA: 0x00046034 File Offset: 0x00044234
	private void UpdateParticlePosition()
	{
		if (this.particleSmoke == null)
		{
			return;
		}
		this.particleSmoke.transform.up = base.transform.up;
		this.particleSmoke.transform.localScale = Vector3.one * (float)this.fixTrans.Scale;
		this.particleSmoke.gameObject.transform.position = base.transform.position + base.transform.rotation * this.particleSmokeOffset * (float)this.fixTrans.Scale;
	}

	// Token: 0x06000698 RID: 1688 RVA: 0x000460EC File Offset: 0x000442EC
	private void Update()
	{
		if (Time.time > this.startEngineTime + this.spawnTime && !GameTime.IsTimeStopped())
		{
			AudioManager.Get().PlayOrContinueLoop("loopEngine");
		}
		this.UpdateParticlePosition();
	}

	// Token: 0x06000699 RID: 1689 RVA: 0x00046120 File Offset: 0x00044320
	public void OnCollide(CollisionInformation collision)
	{
		if (this == null || collision.layer == LayerMask.NameToLayer("RigidBodyAffector") || collision.layer == LayerMask.NameToLayer("Rope") || this.body.IsBeingHeld())
		{
			return;
		}
		FixTransform.InstantiateFixed<Explosion>(this.onHitExplosionPrefab, this.body.position).GetComponent<IPhysicsCollider>().Scale = this.fixTrans.Scale;
		if (!string.IsNullOrEmpty(this.soundEffectOnCol))
		{
			AudioManager.Get().Play(this.soundEffectOnCol);
		}
		Updater.DestroyFix(base.gameObject);
	}

	// Token: 0x04000856 RID: 2134
	public Fix minimumForwardsSpeed = (Fix)5L;

	// Token: 0x04000857 RID: 2135
	public Fix accel = (Fix)3L;

	// Token: 0x04000858 RID: 2136
	public AnimationData animData;

	// Token: 0x04000859 RID: 2137
	public ParticleSystem particleSmokePrefab;

	// Token: 0x0400085A RID: 2138
	public Vector2 particleSmokeOffset;

	// Token: 0x0400085B RID: 2139
	private ParticleSystem particleSmoke;

	// Token: 0x0400085C RID: 2140
	private BoplBody body;

	// Token: 0x0400085D RID: 2141
	private SpriteAnimator spriteAnimator;

	// Token: 0x0400085E RID: 2142
	private FixTransform fixTrans;

	// Token: 0x0400085F RID: 2143
	private bool isSteeringRight;

	// Token: 0x04000860 RID: 2144
	private IPhysicsCollider hitbox;

	// Token: 0x04000861 RID: 2145
	private Item item;

	// Token: 0x04000862 RID: 2146
	public PlayAnimation flameAnimator;

	// Token: 0x04000863 RID: 2147
	private int instabilityTicks;

	// Token: 0x04000864 RID: 2148
	public Fix instabilityAccel = (Fix)10L;

	// Token: 0x04000865 RID: 2149
	public float flameSizeIncrease = 1.4f;

	// Token: 0x04000866 RID: 2150
	private bool instable;

	// Token: 0x04000867 RID: 2151
	private float spawnTime;

	// Token: 0x04000868 RID: 2152
	public float startEngineTime = 1f;

	// Token: 0x04000869 RID: 2153
	public Explosion onHitExplosionPrefab;

	// Token: 0x0400086A RID: 2154
	public string soundEffectOnCol;
}
