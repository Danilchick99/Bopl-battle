using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000A7 RID: 167
public class HitboxAnticipation : MonoUpdatable
{
	// Token: 0x06000643 RID: 1603 RVA: 0x000446C8 File Offset: 0x000428C8
	public override void Init()
	{
	}

	// Token: 0x06000644 RID: 1604 RVA: 0x000446CA File Offset: 0x000428CA
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.OwnerId = base.GetComponent<Explosion>().PlayerOwnerId;
		this.physCollider = base.GetComponent<IPhysicsCollider>();
		this.physCollider.enabled = false;
		this.spriteRen = base.GetComponent<SpriteRenderer>();
	}

	// Token: 0x06000645 RID: 1605 RVA: 0x00044707 File Offset: 0x00042907
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.timePassed += simDeltaTime * GameTime.PlayerTimeScale;
		if (this.timePassed > this.timeBeforeActivatedHitbox)
		{
			this.physCollider.enabled = true;
		}
	}

	// Token: 0x040007F7 RID: 2039
	[SerializeField]
	private AnimationCurve ScaleAnimation;

	// Token: 0x040007F8 RID: 2040
	[SerializeField]
	private Fix timeBeforeActivatedHitbox = (Fix)0.5f;

	// Token: 0x040007F9 RID: 2041
	private int OwnerId;

	// Token: 0x040007FA RID: 2042
	private IPhysicsCollider physCollider;

	// Token: 0x040007FB RID: 2043
	private Fix timePassed = Fix.Zero;

	// Token: 0x040007FC RID: 2044
	private SpriteRenderer spriteRen;
}
