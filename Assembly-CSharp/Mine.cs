using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200006E RID: 110
[RequireComponent(typeof(Item))]
public class Mine : MonoUpdatable, ICollisionCallback
{
	// Token: 0x0600043B RID: 1083 RVA: 0x000312A4 File Offset: 0x0002F4A4
	public override void Init()
	{
		this.timeSinceSpawned = (Fix)0L;
		this.randomOffset = (Fix)1L - Updater.RandomFix((Fix)0L, (Fix)2L) * this.HoverPeriod;
		this.prevChaseDir = Vec2.right;
	}

	// Token: 0x0600043C RID: 1084 RVA: 0x000312FC File Offset: 0x0002F4FC
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.body = base.GetComponent<BoplBody>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.physicsCollider = base.GetComponent<IPhysicsCollider>();
		this.physicsCollider.RegisterCollisionCallback(this);
		this.item = base.GetComponent<Item>();
		Color color = this.Light.color;
		color.a = 0.7843137f;
		this.Light.color = color;
		this.maxAlpha = this.Light.color.a;
		this.originalLightScale = new Vector2(0.1708333f, 0.1708333f);
		this.state = Mine.MineState.off;
	}

	// Token: 0x0600043D RID: 1085 RVA: 0x000313A4 File Offset: 0x0002F5A4
	private void Update()
	{
		if (this.state == Mine.MineState.chasing || this.state == Mine.MineState.anticipation)
		{
			float num = (float)this.timeSinceSpawned % this.chasingBlinkSpeed;
			this.Light.transform.localScale = this.originalLightScale + Vector2.one * this.AnimateArmedFlash.Evaluate(num) * 0.25f;
			this.Light.color = new Color(this.Light.color.r, this.Light.color.g, this.Light.color.b, 0.25f * (2f + num) * this.maxAlpha);
			return;
		}
		if (this.timeSinceSpawned < this.TimeBeforeArmed)
		{
			this.Light.color = new Color(this.Light.color.r, this.Light.color.g, this.Light.color.b, 0f);
			return;
		}
		float num2 = Mathf.Sin((float)this.timeSinceSpawned * this.lightPeriod + (float)this.randomOffset);
		num2 = (1f + num2) * 0.25f + 0.4f;
		if (this.timeSinceSpawned - this.TimeBeforeArmed > 0L && this.timeSinceSpawned - this.TimeBeforeArmed < 1L)
		{
			num2 = Mathf.Max(Mathf.Lerp(1f, 0f, (float)this.timeSinceSpawned - (float)this.TimeBeforeArmed), num2);
			this.Light.transform.localScale = this.originalLightScale + Vector2.one * this.AnimateArmedFlash.Evaluate((float)this.timeSinceSpawned - (float)this.TimeBeforeArmed) * 0.25f;
		}
		this.Light.color = new Color(this.Light.color.r, this.Light.color.g, this.Light.color.b, num2 * this.maxAlpha);
	}

	// Token: 0x0600043E RID: 1086 RVA: 0x0003160B File Offset: 0x0002F80B
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x0600043F RID: 1087 RVA: 0x00031610 File Offset: 0x0002F810
	private FixTransform ScanForPlayers()
	{
		int num = DetPhysics.Get().CircleCastAll(this.body.position, this.scanRadius * this.physicsCollider.Scale, this.ScansFor, ref this.scanHitsBuffer);
		int i = 0;
		while (i < num)
		{
			IPlayerIdHolder component = this.scanHitsBuffer[i].fixTrans.GetComponent<IPlayerIdHolder>();
			if (component != null)
			{
				Player player = PlayerHandler.Get().GetPlayer(component.GetPlayerId());
				Player player2 = PlayerHandler.Get().GetPlayer(this.item.OwnerId);
				if (player == null || player.isInvisible || component.GetPlayerId() == player2.Id || player2.Team == player.Team)
				{
					i++;
					continue;
				}
			}
			return this.scanHitsBuffer[i].fixTrans;
		}
		return null;
	}

	// Token: 0x06000440 RID: 1088 RVA: 0x000316E8 File Offset: 0x0002F8E8
	public override void LateUpdateSim(Fix simDeltaTime)
	{
		Player player = PlayerHandler.Get().GetPlayer(this.item.OwnerId);
		if (GameTime.IsTimeStopped() && (player == null || !player.isProtectedFromTimeStop))
		{
			return;
		}
		this.timeSinceSpawned += simDeltaTime;
		Fix x = Fix.Cos(this.timeSinceSpawned * this.HoverPeriod + this.randomOffset);
		this.body.AddForce(new Vec2(Fix.Zero, x * this.HoverStr), ForceMode2D.Force);
		switch (this.state)
		{
		case Mine.MineState.off:
			if (this.timeSinceSpawned >= this.TimeBeforeArmed)
			{
				AudioManager.Get().Play("mineArmed");
				this.state = Mine.MineState.armed;
				return;
			}
			break;
		case Mine.MineState.armed:
		{
			if (GameTime.IsTimeStopped() || this.body.IsBeingHeld())
			{
				return;
			}
			FixTransform fixTransform = this.ScanForPlayers();
			if (fixTransform != null)
			{
				this.state = Mine.MineState.chasing;
				Vec2 v = fixTransform.position - this.body.position;
				this.prevChaseDir = Vec2.NormalizedSafe(v);
				AudioManager.Get().Play("mineArmedDouble");
				return;
			}
			break;
		}
		case Mine.MineState.chasing:
		{
			if (GameTime.IsTimeStopped() || this.body.IsBeingHeld())
			{
				return;
			}
			this.timeSinceAnticipation += GameTime.FixedDeltaTime(this.item.OwnerId, simDeltaTime);
			if (this.timeSinceAnticipation > this.chaseTime)
			{
				this.timeSinceAnticipation = Fix.Zero;
				this.state = Mine.MineState.anticipation;
				AudioManager.Get().Play("mineAnticipation");
			}
			FixTransform fixTransform2 = this.ScanForPlayers();
			if (!(fixTransform2 == null) && !fixTransform2.IsDestroyed)
			{
				Vec2 v2 = fixTransform2.position - this.body.position;
				if (Vec2.SqrMagnitude(v2) < (Fix)4L)
				{
					this.Detonate();
					return;
				}
				this.prevChaseDir = Vec2.NormalizedSafe(v2);
			}
			this.body.AddForce(this.prevChaseDir * this.chaseStrength, ForceMode2D.Force);
			return;
		}
		case Mine.MineState.anticipation:
			if (GameTime.IsTimeStopped())
			{
				return;
			}
			this.timeSinceAnticipation += GameTime.FixedDeltaTime(this.item.OwnerId, simDeltaTime);
			if (this.timeSinceAnticipation >= this.anticipationDuration)
			{
				this.Detonate();
				return;
			}
			this.Anticipation(this.timeSinceAnticipation);
			break;
		default:
			return;
		}
	}

	// Token: 0x06000441 RID: 1089 RVA: 0x00031958 File Offset: 0x0002FB58
	public void OnCollide(CollisionInformation collision)
	{
		if ((1 << collision.layer & this.Igniters.value) != 0 && this.state != Mine.MineState.anticipation && this.state != Mine.MineState.off)
		{
			if ((collision.layer == LayerMask.NameToLayer("LethalTerrain") && !collision.colliderPP.fixTrans.CompareTag("ChainLightning")) || (this.body.IsBeingHeld() && this.body.magnetGunHolder.hurtbox.HierarchyNumber == collision.colliderPP.hierarchyNumber))
			{
				return;
			}
			this.timeSinceAnticipation = this.anticipationDuration * (Fix)0.8;
			this.state = Mine.MineState.anticipation;
			AudioManager.Get().Play("mineAnticipation");
		}
	}

	// Token: 0x06000442 RID: 1090 RVA: 0x00031A28 File Offset: 0x0002FC28
	public void SetMaterial(Material playerMaterial)
	{
		this.spriteRen.material = playerMaterial;
		float a = this.Light.color.a;
		Color color = playerMaterial.GetColor("_ShadowColor");
		if (playerMaterial.name.StartsWith("blackSlime"))
		{
			color.r = 1f;
			color.g = 1f;
			color.b = 1f;
		}
		color.a = a;
		this.Light.color = color;
	}

	// Token: 0x06000443 RID: 1091 RVA: 0x00031AA8 File Offset: 0x0002FCA8
	private void Anticipation(Fix timePassed)
	{
		this.Shake(Fix.Lerp(Fix.Zero, this.shakeForce, timePassed / this.anticipationDuration));
	}

	// Token: 0x06000444 RID: 1092 RVA: 0x00031ACC File Offset: 0x0002FCCC
	public void Detonate()
	{
		Explosion explosion = FixTransform.InstantiateFixed<Explosion>(this.Explosion, this.body.position);
		explosion.GetComponent<IPhysicsCollider>().Scale = this.physicsCollider.Scale;
		explosion.PlayerOwnerId = this.item.OwnerId;
		if (this.SoundToPlayOnDetonation != null)
		{
			AudioManager.Get().Play(this.SoundToPlayOnDetonation);
		}
		Updater.DestroyFix(base.gameObject);
	}

	// Token: 0x06000445 RID: 1093 RVA: 0x00031B38 File Offset: 0x0002FD38
	private void Shake(Fix shake)
	{
		this.body.position -= this.prevVelocityChange;
		Vec2 v = Updater.RandomInsideUnitCircle() * shake * (Fix)3L;
		Vec2 u = v - this.prevRandVector;
		this.body.position += u;
		this.prevRandVector = v;
		this.prevVelocityChange = u;
	}

	// Token: 0x040004E2 RID: 1250
	private Mine.MineState state;

	// Token: 0x040004E3 RID: 1251
	public SpriteRenderer Light;

	// Token: 0x040004E4 RID: 1252
	public Fix HoverStr = (Fix)1L;

	// Token: 0x040004E5 RID: 1253
	public Fix HoverPeriod = (Fix)1L;

	// Token: 0x040004E6 RID: 1254
	public Fix TimeBeforeArmed = (Fix)2L;

	// Token: 0x040004E7 RID: 1255
	public Fix chaseTime = Fix.Zero;

	// Token: 0x040004E8 RID: 1256
	private BoplBody body;

	// Token: 0x040004E9 RID: 1257
	private IPhysicsCollider physicsCollider;

	// Token: 0x040004EA RID: 1258
	private Item item;

	// Token: 0x040004EB RID: 1259
	private SpriteRenderer spriteRen;

	// Token: 0x040004EC RID: 1260
	private Fix randomOffset;

	// Token: 0x040004ED RID: 1261
	public LayerMask Igniters;

	// Token: 0x040004EE RID: 1262
	public LayerMask ScansFor;

	// Token: 0x040004EF RID: 1263
	private Fix timeSinceAnticipation = Fix.Zero;

	// Token: 0x040004F0 RID: 1264
	private Fix timeSinceSpawned;

	// Token: 0x040004F1 RID: 1265
	private Vector2 originalLightScale;

	// Token: 0x040004F2 RID: 1266
	public float lightPeriod = 1f;

	// Token: 0x040004F3 RID: 1267
	private float maxAlpha;

	// Token: 0x040004F4 RID: 1268
	[SerializeField]
	private AnimationCurve AnimateArmedFlash;

	// Token: 0x040004F5 RID: 1269
	public float chasingBlinkSpeed = 0.25f;

	// Token: 0x040004F6 RID: 1270
	public Fix chaseStrength = Fix.One;

	// Token: 0x040004F7 RID: 1271
	private Vec2 prevChaseDir;

	// Token: 0x040004F8 RID: 1272
	[SerializeField]
	private Fix scanRadius = (Fix)3f;

	// Token: 0x040004F9 RID: 1273
	private PhysicsParent[] scanHitsBuffer = new PhysicsParent[4];

	// Token: 0x040004FA RID: 1274
	public Fix shakeForce;

	// Token: 0x040004FB RID: 1275
	public Fix anticipationDuration = Fix.One;

	// Token: 0x040004FC RID: 1276
	public Explosion Explosion;

	// Token: 0x040004FD RID: 1277
	public string SoundToPlayOnDetonation;

	// Token: 0x040004FE RID: 1278
	private Vec2 prevRandVector;

	// Token: 0x040004FF RID: 1279
	private Vec2 prevVelocityChange;

	// Token: 0x0200018E RID: 398
	public enum MineState
	{
		// Token: 0x04000FEA RID: 4074
		off,
		// Token: 0x04000FEB RID: 4075
		armed,
		// Token: 0x04000FEC RID: 4076
		chasing,
		// Token: 0x04000FED RID: 4077
		anticipation
	}
}
