using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200008E RID: 142
public class AntiLockPlatform : MonoUpdatable
{
	// Token: 0x06000586 RID: 1414 RVA: 0x0003F218 File Offset: 0x0003D418
	public override void Init()
	{
		this.currentTarget = 0;
	}

	// Token: 0x06000587 RID: 1415 RVA: 0x0003F221 File Offset: 0x0003D421
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.animVel = base.GetComponent<AnimateVelocity>();
		this.body = base.GetComponent<BoplBody>();
		this.srr = base.GetComponent<StickyRoundedRectangle>();
	}

	// Token: 0x06000588 RID: 1416 RVA: 0x0003F250 File Offset: 0x0003D450
	public override void UpdateSim(Fix simDeltaTime)
	{
		if (GameTime.IsTimeStopped() || Updater.SimTimeSinceLevelLoaded < this.DelaySeconds || GameSessionHandler.SuddenDeathInProgress || this.currentTarget >= this.OrbitPath.Length)
		{
			return;
		}
		Vec2 v = this.OrbitPath[this.currentTarget] - this.body.position;
		this.body.AddForce(Vec2.NormalizedSafe(v) * this.OrbitForce, ForceMode2D.Force);
		this.animVel.HomePosition = this.body.position;
		if (this.HasPassedCurrentTarget())
		{
			this.currentTarget = (this.currentTarget + 1) % this.OrbitPath.Length;
		}
	}

	// Token: 0x06000589 RID: 1417 RVA: 0x0003F304 File Offset: 0x0003D504
	private bool HasPassedCurrentTarget()
	{
		Vec2 vec = this.OrbitPath[this.currentTarget];
		Vec2 u = this.OrbitPath[(this.currentTarget - 1 + this.OrbitPath.Length) % this.OrbitPath.Length];
		Vec2 v = vec - u;
		Vec2 u2 = this.body.position - vec;
		return Vec2.Dot(v, u2) > 0L;
	}

	// Token: 0x0600058A RID: 1418 RVA: 0x0003F370 File Offset: 0x0003D570
	private void OnDrawGizmos()
	{
		if (this.OrbitPath.Length < 0)
		{
			return;
		}
		Gizmos.DrawSphere((Vector3)this.OrbitPath[0], 1f);
		for (int i = 1; i < this.OrbitPath.Length; i++)
		{
			Gizmos.DrawLine((Vector3)this.OrbitPath[i], (Vector3)this.OrbitPath[i - 1]);
			Gizmos.DrawSphere((Vector3)this.OrbitPath[i], 0.5f);
		}
		Gizmos.DrawLine((Vector3)this.OrbitPath[this.OrbitPath.Length - 1], (Vector3)this.OrbitPath[0]);
		Vector3 vector = (Vector3)new Vec2(SceneBounds.BlastZone_XMin, SceneBounds.BlastZone_YMax);
		Vector3 vector2 = (Vector3)new Vec2(SceneBounds.BlastZone_XMax, SceneBounds.BlastZone_YMax);
		Vector3 vector3 = (Vector3)new Vec2(SceneBounds.BlastZone_XMin, SceneBounds.WaterHeight);
		Vector3 vector4 = (Vector3)new Vec2(SceneBounds.BlastZone_XMax, SceneBounds.WaterHeight);
		Gizmos.DrawLine(vector, vector3);
		Gizmos.DrawLine(vector3, vector4);
		Gizmos.DrawLine(vector4, vector2);
		Gizmos.DrawLine(vector2, vector);
	}

	// Token: 0x040006FE RID: 1790
	private AnimateVelocity animVel;

	// Token: 0x040006FF RID: 1791
	private BoplBody body;

	// Token: 0x04000700 RID: 1792
	private StickyRoundedRectangle srr;

	// Token: 0x04000701 RID: 1793
	public Fix OrbitForce = (Fix)100L;

	// Token: 0x04000702 RID: 1794
	public Vec2[] OrbitPath;

	// Token: 0x04000703 RID: 1795
	public Fix DelaySeconds = (Fix)30L;

	// Token: 0x04000704 RID: 1796
	private int currentTarget;
}
