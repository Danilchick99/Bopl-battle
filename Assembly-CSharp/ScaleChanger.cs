using System;
using BoplFixedMath;

// Token: 0x0200007A RID: 122
public class ScaleChanger : MonoUpdatable
{
	// Token: 0x060004B4 RID: 1204 RVA: 0x00036C20 File Offset: 0x00034E20
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
	}

	// Token: 0x060004B5 RID: 1205 RVA: 0x00036C28 File Offset: 0x00034E28
	public override void Init()
	{
	}

	// Token: 0x060004B6 RID: 1206 RVA: 0x00036C2C File Offset: 0x00034E2C
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (this.timePassed > this.scaleAnimation.Duration() || this.victim == null || this.victim.IsDestroyed)
		{
			Updater.DestroyFix(base.gameObject);
			return;
		}
		if (this.player == null)
		{
			if (GameTime.IsTimeStopped())
			{
				return;
			}
			this.timePassed += SimDeltaTime;
			if (this.victim.GetPhysicsParent().fixTrans != null)
			{
				Fix fix = Fix.Zero;
				if (this.victim.GetBody().inverseMass > 0L && this.victim.GetBody().inverseMass * this.victim.Scale > this.inverseMassBeforeConsideredBig)
				{
					fix = this.scaleAnimation.Evaluate(this.timePassed) * this.smallNonPlayersMultiplier;
				}
				else
				{
					fix = this.scaleAnimation.Evaluate(this.timePassed) * this.multiplier;
				}
				if (this.spell != null)
				{
					this.spell.AddScale(fix);
					return;
				}
				this.victim.Scale += fix;
				return;
			}
		}
		else
		{
			if (GameTime.IsTimeStopped() && !this.player.isProtectedFromTimeStop)
			{
				return;
			}
			this.player.Scale += this.scaleAnimation.Evaluate(this.timePassed) * this.PlayerMultiplier;
			this.timePassed += SimDeltaTime;
		}
	}

	// Token: 0x060004B7 RID: 1207 RVA: 0x00036DC0 File Offset: 0x00034FC0
	private void fun(Fix SimDeltaTime)
	{
		if (this.victim.GetPhysicsParent().fixTrans != null && this.victim.GetPhysicsParent().fixTrans.gameObject.activeSelf)
		{
			this.timePassed += SimDeltaTime;
			this.victim.Scale += this.scaleAnimation.Evaluate(this.timePassed) * this.multiplier;
		}
	}

	// Token: 0x040005BE RID: 1470
	public AnimationCurveFixed scaleAnimation;

	// Token: 0x040005BF RID: 1471
	public Fix multiplier;

	// Token: 0x040005C0 RID: 1472
	public Fix PlayerMultiplier;

	// Token: 0x040005C1 RID: 1473
	public Fix smallNonPlayersMultiplier;

	// Token: 0x040005C2 RID: 1474
	public Fix inverseMassBeforeConsideredBig;

	// Token: 0x040005C3 RID: 1475
	public IPhysicsCollider victim;

	// Token: 0x040005C4 RID: 1476
	public Player player;

	// Token: 0x040005C5 RID: 1477
	private Fix timePassed;

	// Token: 0x040005C6 RID: 1478
	[NonSerialized]
	public ISpell spell;
}
