using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000DF RID: 223
public class ReviveParticle : MonoUpdatable, IPlayerIdHolder
{
	// Token: 0x0600082B RID: 2091 RVA: 0x000539C8 File Offset: 0x00051BC8
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
	}

	// Token: 0x0600082C RID: 2092 RVA: 0x000539D0 File Offset: 0x00051BD0
	public int GetPlayerId()
	{
		if (this.slimeContToRevive == null)
		{
			return 1;
		}
		return this.slimeContToRevive.GetPlayerId();
	}

	// Token: 0x0600082D RID: 2093 RVA: 0x000539ED File Offset: 0x00051BED
	public Material GetPlayerMaterial()
	{
		if (this.slimeContToRevive == null)
		{
			return null;
		}
		return this.slimeContToRevive.GetPlayerMaterial();
	}

	// Token: 0x0600082E RID: 2094 RVA: 0x00053A0A File Offset: 0x00051C0A
	public override void Init()
	{
	}

	// Token: 0x0600082F RID: 2095 RVA: 0x00053A0C File Offset: 0x00051C0C
	public void InitRevive(RevivePositionIndicator targetIndicator, SlimeController playerToRevive, int playerCloneId)
	{
		this.spriteAnim = base.GetComponent<SpriteAnimator>();
		this.fixTrans = base.GetComponent<FixTransform>();
		this.targetIndicator = targetIndicator;
		this.slimeContToRevive = playerToRevive;
		this.playerCloneId = playerCloneId;
		this.distanceTravelled = Fix.Zero;
		this.hasArrived = false;
		this.distanceToTravel = Vec2.Magnitude(targetIndicator.GetPos() - this.fixTrans.position);
		Updater.RegisterUpdatable(this);
	}

	// Token: 0x06000830 RID: 2096 RVA: 0x00053A7F File Offset: 0x00051C7F
	public void SetPlayerId(int id)
	{
		throw new NotImplementedException();
	}

	// Token: 0x06000831 RID: 2097 RVA: 0x00053A88 File Offset: 0x00051C88
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (this.distanceTravelled <= this.distanceToTravel)
		{
			Fix y = SimDeltaTime;
			if (this.slimeContToRevive != null)
			{
				y = GameTime.FixedDeltaTime(this.slimeContToRevive.playerNumber, SimDeltaTime);
			}
			Vec2 pos = this.targetIndicator.GetPos();
			Vec2 vec = Vec2.NormalizedSafe(pos - this.fixTrans.position);
			vec *= this.speed * y;
			this.distanceTravelled += Fix.Abs(this.speed * y);
			if (this.distanceTravelled >= this.distanceToTravel && !this.hasArrived)
			{
				this.targetIndicator.End();
				this.fixTrans.position = pos;
				this.hasArrived = true;
				this.speed = Fix.Zero;
				AudioManager.Get().Play("reviveDing");
				this.spriteAnim.beginAnimThenDoAction(this.spawnEffect.GetAnimation("spawn"), delegate
				{
					Updater.DestroyFix(base.gameObject);
				});
				if (this.slimeContToRevive != null)
				{
					this.slimeContToRevive.ReSpawn(pos);
					return;
				}
			}
			else
			{
				this.fixTrans.position += vec;
			}
		}
	}

	// Token: 0x04000A4F RID: 2639
	private RevivePositionIndicator targetIndicator;

	// Token: 0x04000A50 RID: 2640
	private SlimeController slimeContToRevive;

	// Token: 0x04000A51 RID: 2641
	private Fix distanceToTravel;

	// Token: 0x04000A52 RID: 2642
	private Fix distanceTravelled;

	// Token: 0x04000A53 RID: 2643
	private SpriteAnimator spriteAnim;

	// Token: 0x04000A54 RID: 2644
	private FixTransform fixTrans;

	// Token: 0x04000A55 RID: 2645
	[SerializeField]
	private AnimationData spawnEffect;

	// Token: 0x04000A56 RID: 2646
	[SerializeField]
	private Fix speed;

	// Token: 0x04000A57 RID: 2647
	private bool hasArrived;

	// Token: 0x04000A58 RID: 2648
	private int playerCloneId;
}
