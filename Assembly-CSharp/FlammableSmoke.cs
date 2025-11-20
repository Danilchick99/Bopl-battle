using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200009D RID: 157
public class FlammableSmoke : MonoUpdatable, ICollisionCallback
{
	// Token: 0x060005F0 RID: 1520 RVA: 0x00041F67 File Offset: 0x00040167
	public void SetPlayerOwnerId(int id)
	{
		this.item.OwnerId = id;
	}

	// Token: 0x060005F1 RID: 1521 RVA: 0x00041F78 File Offset: 0x00040178
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.item = base.GetComponent<Item>();
		this.spriteAnimator = base.GetComponent<SpriteAnimator>();
		this.circleCollider = base.GetComponent<DPhysicsCircle>();
		this.circleCollider.RegisterCollisionCallback(this);
		this.fixTrans = base.GetComponent<FixTransform>();
		this.circleCollider.radius = this.SmokeRadius[0] * this.circleCollider.Scale;
		this.childSpriteRen = base.transform.GetChild(0).GetComponent<SpriteRenderer>();
		this.childSpriteRen.sprite = this.animData.GetAnimation("enter")[0].sprite;
		base.GetComponent<SpriteRenderer>().sprite = this.childSpriteRen.sprite;
	}

	// Token: 0x060005F2 RID: 1522 RVA: 0x00042044 File Offset: 0x00040244
	public override void Init()
	{
		this.enter = true;
		this.spriteAnimator.beginAnimThenDoAction(this.animData.GetAnimation("enter"), new Action(this.Loop));
		this.childSpriteRen.sprite = this.spriteAnimator.getCurrentSprite();
		this.detonationDelay = Updater.RandomFix(this.minDetonationDelay, this.maxDetonationDelay);
		this.timeSinceDetonated = (Fix)(-1L);
	}

	// Token: 0x060005F3 RID: 1523 RVA: 0x000420B9 File Offset: 0x000402B9
	private void Loop()
	{
		this.enter = false;
		this.spriteAnimator.beginAnimation(this.animData.GetAnimation("loop"));
	}

	// Token: 0x060005F4 RID: 1524 RVA: 0x000420E0 File Offset: 0x000402E0
	public override void UpdateSim(Fix simDeltaTime)
	{
		int num = this.enter ? (this.spriteAnimator.getNumberOfPassedSprites() - 1) : (this.SmokeRadius.Length - 1);
		this.circleCollider.radius = this.SmokeRadius[num] * this.circleCollider.Scale;
		this.childSpriteRen.sprite = this.spriteAnimator.getCurrentSprite();
		if (this.timeSinceDetonated >= 0L)
		{
			this.timeSinceDetonated += simDeltaTime * GameTime.PlayerTimeScale;
			if (this.timeSinceDetonated > this.detonationDelay)
			{
				Explosion explosion = FixTransform.InstantiateFixed<Explosion>(this.ExplosionPrefab, this.fixTrans.position);
				explosion.GetComponent<IPhysicsCollider>().Scale = this.circleCollider.Scale;
				AchievementHandler.RegisterSmokeExplosion(this.item.OwnerId);
				explosion.PlayerOwnerId = this.item.OwnerId;
				Updater.DestroyFix(base.gameObject);
			}
		}
	}

	// Token: 0x060005F5 RID: 1525 RVA: 0x000421E4 File Offset: 0x000403E4
	public void Ignite()
	{
		this.timeSinceDetonated = Fix.Zero;
		this.circleCollider.enabled = false;
	}

	// Token: 0x060005F6 RID: 1526 RVA: 0x00042200 File Offset: 0x00040400
	public void OnCollide(CollisionInformation collision)
	{
		Explosion component = collision.colliderPP.fixTrans.GetComponent<Explosion>();
		if (component != null && !component.IsDestroyed && component.igniteFlammables)
		{
			this.Ignite();
		}
	}

	// Token: 0x04000799 RID: 1945
	public Explosion ExplosionPrefab;

	// Token: 0x0400079A RID: 1946
	public AnimationData animData;

	// Token: 0x0400079B RID: 1947
	public Fix[] SmokeRadius;

	// Token: 0x0400079C RID: 1948
	private Item item;

	// Token: 0x0400079D RID: 1949
	private SpriteAnimator spriteAnimator;

	// Token: 0x0400079E RID: 1950
	private SpriteRenderer childSpriteRen;

	// Token: 0x0400079F RID: 1951
	private DPhysicsCircle circleCollider;

	// Token: 0x040007A0 RID: 1952
	private FixTransform fixTrans;

	// Token: 0x040007A1 RID: 1953
	private bool enter;

	// Token: 0x040007A2 RID: 1954
	public Fix maxDetonationDelay = (Fix)0.5f;

	// Token: 0x040007A3 RID: 1955
	public Fix minDetonationDelay = (Fix)0.5f;

	// Token: 0x040007A4 RID: 1956
	private Fix timeSinceDetonated = (Fix)(-1L);

	// Token: 0x040007A5 RID: 1957
	private Fix detonationDelay;
}
