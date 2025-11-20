using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x0200000A RID: 10
public class BeamObject : MonoUpdatable
{
	// Token: 0x0600003A RID: 58 RVA: 0x00004DA2 File Offset: 0x00002FA2
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.fixTrans = base.GetComponent<FixTransform>();
		this.beamEffect = base.GetComponent<BeamEffect>();
		this.hitbox = base.GetComponent<DPhysicsBox>();
		this.explosion = base.GetComponent<Explosion>();
	}

	// Token: 0x0600003B RID: 59 RVA: 0x00004DDA File Offset: 0x00002FDA
	public void Initialize()
	{
		this.hitbox.ManualInit();
		this.beamEffect.Init();
	}

	// Token: 0x0600003C RID: 60 RVA: 0x00004DF4 File Offset: 0x00002FF4
	public void SetDimensions(Vec2 basePos, Fix width, Vec2 direction, Fix distance, Fix age, AnimationCurveFixed scaleAnim, int playerId, int beamId)
	{
		this.explosion.PlayerOwnerId = playerId;
		this.beamId = beamId;
		Fix y = scaleAnim.Evaluate(age);
		width *= this.baseWidth01 * y;
		this.fixTrans.position = basePos;
		base.transform.localScale = new Vector3(base.transform.localScale.x, (float)width, 1f);
		this.fixTrans.offset = new Vec2(distance * (Fix)0.5 + this.extraLength, Fix.Zero);
		this.hitbox.SetExtents(new Vec2(distance * (Fix)0.5 + this.extraLength, width));
		this.hitbox.right = Vec2.NormalizedSafe(direction);
		this.beamEffect.beamLength = (float)distance - this.visualOffset;
		this.hitbox.UpdatePhysicsPositions();
	}

	// Token: 0x0600003D RID: 61 RVA: 0x00004F08 File Offset: 0x00003108
	public override void Init()
	{
	}

	// Token: 0x0600003E RID: 62 RVA: 0x00004F0A File Offset: 0x0000310A
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x04000073 RID: 115
	[HideInInspector]
	public BeamEffect beamEffect;

	// Token: 0x04000074 RID: 116
	private DPhysicsBox hitbox;

	// Token: 0x04000075 RID: 117
	private FixTransform fixTrans;

	// Token: 0x04000076 RID: 118
	private Explosion explosion;

	// Token: 0x04000077 RID: 119
	public Fix baseWidth01;

	// Token: 0x04000078 RID: 120
	public float visualOffset;

	// Token: 0x04000079 RID: 121
	public Fix timeBeforeDisabled;

	// Token: 0x0400007A RID: 122
	private Fix timeSinceDisabled;

	// Token: 0x0400007B RID: 123
	public Fix extraLength;

	// Token: 0x0400007C RID: 124
	[HideInInspector]
	public int beamId;
}
