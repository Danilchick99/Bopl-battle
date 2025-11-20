using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000DE RID: 222
public class ReviveEffect : MonoUpdatable, IPlayerIdHolder
{
	// Token: 0x06000821 RID: 2081 RVA: 0x00053828 File Offset: 0x00051A28
	public void Init(Player player, List<ReviveEffect.SlimeControllerRevival> playersToRevive)
	{
		this.spriteAnim = base.GetComponent<SpriteAnimator>();
		this.fixTrans = base.GetComponent<FixTransform>();
		this.player = player;
		this.playersToRevive = playersToRevive;
		this.spriteAnim.beginAnimThenDoAction(this.animData.GetAnimation("wisp"), new Action(this.Shoot));
	}

	// Token: 0x06000822 RID: 2082 RVA: 0x00053882 File Offset: 0x00051A82
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
	}

	// Token: 0x06000823 RID: 2083 RVA: 0x0005388C File Offset: 0x00051A8C
	private void Shoot()
	{
		if (this.playersToRevive == null || this.playersToRevive.Count == 0)
		{
			this.SelfDestruct();
			return;
		}
		for (int i = 0; i < this.playersToRevive.Count; i++)
		{
			Vec2 vec = Vec2.NormalizedSafe(this.playersToRevive[i].reviveIndicator.GetPos() - this.fixTrans.position);
			ReviveParticle reviveParticle = FixTransform.InstantiateFixed<ReviveParticle>(this.Particle, this.fixTrans.position);
			if (vec != Vec2.zero)
			{
				reviveParticle.GetComponent<FixTransform>().right = vec;
				this.fixTrans.right = vec;
			}
			reviveParticle.InitRevive(this.playersToRevive[i].reviveIndicator, this.playersToRevive[i].sm, i);
		}
		this.spriteAnim.beginAnimThenDoAction(this.animData.GetAnimation("shoot"), new Action(this.SelfDestruct));
	}

	// Token: 0x06000824 RID: 2084 RVA: 0x00053989 File Offset: 0x00051B89
	private void SelfDestruct()
	{
		Updater.DestroyFix(base.gameObject);
	}

	// Token: 0x06000825 RID: 2085 RVA: 0x00053996 File Offset: 0x00051B96
	public void SetPlayerId(int id)
	{
		throw new Exception("cannot set this player");
	}

	// Token: 0x06000826 RID: 2086 RVA: 0x000539A2 File Offset: 0x00051BA2
	public int GetPlayerId()
	{
		return this.player.Id;
	}

	// Token: 0x06000827 RID: 2087 RVA: 0x000539AF File Offset: 0x00051BAF
	public Material GetPlayerMaterial()
	{
		return this.player.Color;
	}

	// Token: 0x06000828 RID: 2088 RVA: 0x000539BC File Offset: 0x00051BBC
	public override void Init()
	{
	}

	// Token: 0x06000829 RID: 2089 RVA: 0x000539BE File Offset: 0x00051BBE
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x04000A46 RID: 2630
	[SerializeField]
	private AnimationData animData;

	// Token: 0x04000A47 RID: 2631
	[SerializeField]
	private ReviveParticle Particle;

	// Token: 0x04000A48 RID: 2632
	private SpriteAnimator spriteAnim;

	// Token: 0x04000A49 RID: 2633
	private List<ReviveEffect.SlimeControllerRevival> playersToRevive;

	// Token: 0x04000A4A RID: 2634
	private FixTransform fixTrans;

	// Token: 0x04000A4B RID: 2635
	private Player player;

	// Token: 0x04000A4C RID: 2636
	public SlimeController emptyPlayerPrefab;

	// Token: 0x04000A4D RID: 2637
	public GameObject[] AbilityReadyIndicators;

	// Token: 0x04000A4E RID: 2638
	public TeamColors teamColors;

	// Token: 0x0200019B RID: 411
	public struct SlimeControllerRevival
	{
		// Token: 0x0400102A RID: 4138
		public SlimeController sm;

		// Token: 0x0400102B RID: 4139
		public RevivePositionIndicator reviveIndicator;
	}
}
