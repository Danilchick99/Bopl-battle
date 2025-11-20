using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000003 RID: 3
public class AirwaveCaster_DEBUG : MonoUpdatable
{
	// Token: 0x06000005 RID: 5 RVA: 0x0000225A File Offset: 0x0000045A
	private void Start()
	{
	}

	// Token: 0x06000006 RID: 6 RVA: 0x0000225C File Offset: 0x0000045C
	public void OnDrawGizmos()
	{
		Gizmos.DrawWireSphere(base.transform.position, 1f);
		if (this.timePassed > this.CastFrequency / (Fix)3L)
		{
			Gizmos.DrawWireSphere(base.transform.position, 2f);
		}
		if (this.timePassed > this.CastFrequency * (Fix)2L / (Fix)3L)
		{
			Gizmos.DrawWireSphere(base.transform.position, 3f);
		}
	}

	// Token: 0x06000007 RID: 7 RVA: 0x000022F2 File Offset: 0x000004F2
	public override void Init()
	{
		this.timePassed = Fix.Zero;
	}

	// Token: 0x06000008 RID: 8 RVA: 0x000022FF File Offset: 0x000004FF
	private void Awake()
	{
		this.fixTrans = base.GetComponent<FixTransform>();
		Updater.RegisterUpdatable(this);
	}

	// Token: 0x06000009 RID: 9 RVA: 0x00002314 File Offset: 0x00000514
	public override void UpdateSim(Fix SimDeltaTime)
	{
		this.timePassed += SimDeltaTime;
		if (this.timePassed > this.CastFrequency)
		{
			FixTransform.InstantiateFixed<FixTransform>(this.airwavePrefab, this.fixTrans.position);
			this.timePassed = Fix.Zero;
		}
	}

	// Token: 0x04000009 RID: 9
	public Fix CastFrequency = (Fix)4L;

	// Token: 0x0400000A RID: 10
	private FixTransform fixTrans;

	// Token: 0x0400000B RID: 11
	private Fix timePassed;

	// Token: 0x0400000C RID: 12
	public FixTransform airwavePrefab;
}
