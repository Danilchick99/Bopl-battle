using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000077 RID: 119
public class RevivePositionIndicator : MonoUpdatable, IPlayerIdHolder, ISpell
{
	// Token: 0x06000486 RID: 1158 RVA: 0x00034E41 File Offset: 0x00033041
	public Vec2 GetPos()
	{
		return this.fixTrans.position;
	}

	// Token: 0x06000487 RID: 1159 RVA: 0x00034E4E File Offset: 0x0003304E
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.particle = base.GetComponent<ParticleSystem>();
		this.fixTrans = base.GetComponent<FixTransform>();
		this.body = base.GetComponent<BoplBody>();
		this.hurtbox = base.GetComponent<DPhysicsCircle>();
	}

	// Token: 0x06000488 RID: 1160 RVA: 0x00034E86 File Offset: 0x00033086
	public int GetPlayerId()
	{
		return this.id;
	}

	// Token: 0x06000489 RID: 1161 RVA: 0x00034E8E File Offset: 0x0003308E
	public Material GetPlayerMaterial()
	{
		return null;
	}

	// Token: 0x0600048A RID: 1162 RVA: 0x00034E94 File Offset: 0x00033094
	public void SetPlayerId(int id)
	{
		this.id = id;
		Player player = PlayerHandler.Get().GetPlayer(id);
		if (player != null && this.particle != null)
		{
			this.particle.main.startColor = player.Color.GetColor("_ShadowColor");
		}
	}

	// Token: 0x0600048B RID: 1163 RVA: 0x00034EED File Offset: 0x000330ED
	public override void Init()
	{
	}

	// Token: 0x0600048C RID: 1164 RVA: 0x00034EF0 File Offset: 0x000330F0
	public override void UpdateSim(Fix SimDeltaTime)
	{
		Vec2 vec = this.body.position;
		Vec2 offset = new Vec2((Fix)2L, (Fix)2L);
		vec = SceneBounds.ClampInsideCameraMaxBounds(vec, offset);
		if (vec.y < SceneBounds.WaterHeight && !Constants.isSpaceLevel)
		{
			vec.y = SceneBounds.WaterHeight;
		}
		this.body.position = vec;
	}

	// Token: 0x0600048D RID: 1165 RVA: 0x00034F58 File Offset: 0x00033158
	public void End()
	{
		if (this == null || base.gameObject == null)
		{
			return;
		}
		if (this.particle == null)
		{
			Updater.DestroyFix(base.gameObject);
			return;
		}
		UnityEngine.Object.Destroy(base.gameObject, this.particle.main.duration);
		this.particle.Stop(true, ParticleSystemStopBehavior.StopEmitting);
		Updater.DestroyFix(this);
		Updater.DestroyFix(this.body);
		Updater.DestroyFix(this.hurtbox);
		Updater.DestroyFix(this.fixTrans);
	}

	// Token: 0x0600048E RID: 1166 RVA: 0x00034FEC File Offset: 0x000331EC
	public void AddScale(Fix scaleDiff)
	{
		Fix scale = this.body.Scale;
		this.body.Scale += scaleDiff;
		base.transform.GetChild(0).transform.localScale = base.transform.localScale;
		base.transform.GetChild(1).transform.localScale = base.transform.localScale;
	}

	// Token: 0x04000576 RID: 1398
	private ParticleSystem particle;

	// Token: 0x04000577 RID: 1399
	private FixTransform fixTrans;

	// Token: 0x04000578 RID: 1400
	private BoplBody body;

	// Token: 0x04000579 RID: 1401
	private DPhysicsCircle hurtbox;

	// Token: 0x0400057A RID: 1402
	private int id;
}
