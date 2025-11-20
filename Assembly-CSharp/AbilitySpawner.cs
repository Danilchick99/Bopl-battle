using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000089 RID: 137
public class AbilitySpawner : MonoUpdatable
{
	// Token: 0x0600056D RID: 1389 RVA: 0x0003EAA8 File Offset: 0x0003CCA8
	public override void Init()
	{
	}

	// Token: 0x0600056E RID: 1390 RVA: 0x0003EAAA File Offset: 0x0003CCAA
	public void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x0600056F RID: 1391 RVA: 0x0003EAC0 File Offset: 0x0003CCC0
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.time += (GameTime.IsTimeStopped() ? Fix.Zero : simDeltaTime);
		if (this.time > this.SpawnDelay)
		{
			this.time = Fix.Zero;
			this.Spawn();
			this.spawns++;
			if (this.spawns >= this.MaxSpawns)
			{
				base.enabled = false;
			}
		}
	}

	// Token: 0x06000570 RID: 1392 RVA: 0x0003EB34 File Offset: 0x0003CD34
	private void Spawn()
	{
		DynamicAbilityPickup dynamicAbilityPickup = FixTransform.InstantiateFixed<DynamicAbilityPickup>(this.pickupPrefab, this.fixTrans.position);
		dynamicAbilityPickup.InitPickup(null, null, Updater.RandomUnitVector());
		dynamicAbilityPickup.SwapToRandomAbility();
	}

	// Token: 0x06000571 RID: 1393 RVA: 0x0003EB5E File Offset: 0x0003CD5E
	private void OnDrawGizmos()
	{
		Gizmos.DrawCube(base.transform.position, 5f * Vector3.one);
	}

	// Token: 0x040006E2 RID: 1762
	public DynamicAbilityPickup pickupPrefab;

	// Token: 0x040006E3 RID: 1763
	private Fix SpawnDelay = (Fix)40L;

	// Token: 0x040006E4 RID: 1764
	private int MaxSpawns = 3;

	// Token: 0x040006E5 RID: 1765
	private Fix time = Fix.Zero;

	// Token: 0x040006E6 RID: 1766
	private int spawns;

	// Token: 0x040006E7 RID: 1767
	private FixTransform fixTrans;
}
