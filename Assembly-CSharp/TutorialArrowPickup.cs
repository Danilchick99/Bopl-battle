using System;
using BoplFixedMath;

// Token: 0x02000172 RID: 370
public class TutorialArrowPickup : MonoUpdatable, ICollisionCallback
{
	// Token: 0x06000C8F RID: 3215 RVA: 0x0007595D File Offset: 0x00073B5D
	public override void Init()
	{
		this.startPos = this.hitbox.position;
	}

	// Token: 0x06000C90 RID: 3216 RVA: 0x00075970 File Offset: 0x00073B70
	public void OnCollide(CollisionInformation collision)
	{
		TutorialGameHandler.UnlockAbility(this.abilityToUnlock, this.sm);
		AudioManager.Get().Play("abilityPickup");
		Updater.DestroyFix(base.gameObject);
	}

	// Token: 0x06000C91 RID: 3217 RVA: 0x000759A0 File Offset: 0x00073BA0
	public override void UpdateSim(Fix SimDeltaTime)
	{
		this.timePassed += SimDeltaTime;
		this.hitbox.position = this.startPos + Vec2.up * Fix.Sin(this.timePassed * this.hoverSpeed) * this.hoverAmplitude;
	}

	// Token: 0x06000C92 RID: 3218 RVA: 0x00075A00 File Offset: 0x00073C00
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.hitbox = base.GetComponent<DPhysicsCircle>();
		this.hitbox.RegisterCollisionCallback(this);
	}

	// Token: 0x04000F19 RID: 3865
	private Vec2 startPos;

	// Token: 0x04000F1A RID: 3866
	public SlimeController sm;

	// Token: 0x04000F1B RID: 3867
	public int abilityToUnlock;

	// Token: 0x04000F1C RID: 3868
	private Fix timePassed;

	// Token: 0x04000F1D RID: 3869
	public Fix hoverSpeed;

	// Token: 0x04000F1E RID: 3870
	public Fix hoverAmplitude;

	// Token: 0x04000F1F RID: 3871
	private DPhysicsCircle hitbox;
}
