using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000012 RID: 18
public class Fireball : MonoUpdatable, ICollisionCallback
{
	// Token: 0x06000076 RID: 118 RVA: 0x00007CF1 File Offset: 0x00005EF1
	public override void Init()
	{
	}

	// Token: 0x06000077 RID: 119 RVA: 0x00007CF3 File Offset: 0x00005EF3
	public void Initialize(Vec2 direction)
	{
		this.direction = direction;
		this.velocity = this.speed * direction;
	}

	// Token: 0x06000078 RID: 120 RVA: 0x00007D10 File Offset: 0x00005F10
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.hitbox = base.GetComponent<DPhysicsCircle>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.hitbox.RegisterCollisionCallback(this);
		this.underground = false;
		this.turnRotation = new Vec2(this.angularTurnSpeed);
		this.wallLayer = LayerMask.NameToLayer("wall");
	}

	// Token: 0x06000079 RID: 121 RVA: 0x00007D70 File Offset: 0x00005F70
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (this.underground)
		{
			this.spriteRen.color = Color.blue;
			Vec2.NormalizedSafe(this.groundPos - this.hitbox.position);
			this.hitbox.Scale += this.sizeIncrease * GameTime.PlayerTimeScale * SimDeltaTime;
			this.wasUnderground = true;
		}
		else
		{
			this.timeSpentUnderground = Fix.Zero;
			this.wasUnderground = false;
		}
		this.hitbox.position += this.velocity * GameTime.PlayerTimeScale * SimDeltaTime;
		this.underground = false;
	}

	// Token: 0x0600007A RID: 122 RVA: 0x00007E2C File Offset: 0x0000602C
	public void OnCollide(CollisionInformation collision)
	{
		if (collision.layer == this.wallLayer)
		{
			this.underground = true;
			this.groundPos = collision.colliderPP.fixTrans.position;
			this.groundUp = collision.colliderPP.fixTrans.up;
		}
	}

	// Token: 0x040000DF RID: 223
	private Vec2 direction = Vec2.right;

	// Token: 0x040000E0 RID: 224
	private Vec2 velocity = Vec2.right;

	// Token: 0x040000E1 RID: 225
	private int wallLayer;

	// Token: 0x040000E2 RID: 226
	private SpriteRenderer spriteRen;

	// Token: 0x040000E3 RID: 227
	private DPhysicsCircle hitbox;

	// Token: 0x040000E4 RID: 228
	public Fix speed;

	// Token: 0x040000E5 RID: 229
	public Fix angularTurnSpeed;

	// Token: 0x040000E6 RID: 230
	public Fix undergroundSpeedIncrease;

	// Token: 0x040000E7 RID: 231
	private Vec2 turnRotation;

	// Token: 0x040000E8 RID: 232
	public Fix sizeIncrease;

	// Token: 0x040000E9 RID: 233
	public Fix undergroundSpeed;

	// Token: 0x040000EA RID: 234
	private Fix timeSpentUnderground;

	// Token: 0x040000EB RID: 235
	private bool wasUnderground;

	// Token: 0x040000EC RID: 236
	private bool underground;

	// Token: 0x040000ED RID: 237
	private Vec2 groundPos;

	// Token: 0x040000EE RID: 238
	private Vec2 groundUp;
}
