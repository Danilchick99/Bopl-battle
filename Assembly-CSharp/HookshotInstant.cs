using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000017 RID: 23
public class HookshotInstant : MonoUpdatable
{
	// Token: 0x06000099 RID: 153 RVA: 0x000086CF File Offset: 0x000068CF
	private void Awake()
	{
		this.fixTrans = base.GetComponent<FixTransform>();
		this.instantAbility = base.GetComponent<InstantAbility>();
	}

	// Token: 0x0600009A RID: 154 RVA: 0x000086EC File Offset: 0x000068EC
	public void UpdateCooldowns(PlayerBody body)
	{
		if (this.hasHadCooldownSet || (body.ropeBody != null && body.ropeBody.enabled && (int)body.ropeBody.ownerId == this.instantAbility.GetPlayerId() && this.ropeBody != null && this.ropeBody.number == body.ropeBody.number))
		{
			if (!this.hasHadCooldownSet)
			{
				InstantAbility instantAbility = this.instantAbility;
				if (instantAbility == null)
				{
					return;
				}
				instantAbility.SetCoolDown(Fix.Zero);
			}
			return;
		}
		this.hasHadCooldownSet = true;
		InstantAbility instantAbility2 = this.instantAbility;
		if (instantAbility2 == null)
		{
			return;
		}
		instantAbility2.SetCoolDown(this.cooldown);
	}

	// Token: 0x0600009B RID: 155 RVA: 0x00008789 File Offset: 0x00006989
	private bool ReelInSegment(RopeBody ropeBody, bool topAttachment)
	{
		ropeBody.segmentSeparation -= this.ReelInSpeed;
		if (ropeBody.segmentSeparation < this.reeledInSegmentSeparation)
		{
			ropeBody.segmentSeparation = this.reeledInSegmentSeparation;
			return true;
		}
		return false;
	}

	// Token: 0x0600009C RID: 156 RVA: 0x000087C4 File Offset: 0x000069C4
	public void UseAbility()
	{
		this.playerInfo = this.instantAbility.playerInfo;
		if (this.ropeBody != null && this.playerInfo.ropeBody != null && this.ropeBody.enabled && this.playerInfo.ropeBody.enabled && this.playerInfo.ropeBody.number == this.firedRopeNumber && (int)this.ropeBody.ownerId == this.playerInfo.playerId)
		{
			if (this.tickWhenUsedLast + 60 < Updater.SimulationTicks)
			{
				AudioManager.Get().Play("reelInFire");
			}
			this.tickWhenUsedLast = Updater.SimulationTicks;
			int num = this.playerInfo.topAttachment ? (this.ropeBody.segmentCount - 1) : 0;
			this.framesSinceReelIn++;
			if (this.framesSinceReelIn >= this.framesBetweenReelIns)
			{
				this.ropeBody.segmentSeparation = Fix.Max(this.ropeBody.segmentSeparation - this.ReelInSpeed / (Fix)((long)this.ropeBody.segmentCount), this.reeledInSegmentSeparation);
				bool flag = true;
				if (this.ropeBody.segmentSeparation < this.separationBeforeReelinDeletion)
				{
					flag = this.ropeBody.ReelInSegment(8);
				}
				if (!flag)
				{
					Vec2 u = Vec2.NormalizedSafe(this.ropeBody.segment[num] - this.playerInfo.slimeController.body.position) * (Fix)0.1;
					if (!this.playerInfo.isGrounded)
					{
						this.playerInfo.slimeController.body.position = this.ropeBody.segment[num] + u;
					}
					this.ropeBody.enabled = false;
					this.ropeBody.disabledThisFrame = true;
					this.ropeBody = null;
					AudioManager.Get().Play("hookshotLetGo");
				}
				this.framesSinceReelIn = 0;
				return;
			}
		}
		else
		{
			this.FireHook();
		}
	}

	// Token: 0x0600009D RID: 157 RVA: 0x000089E8 File Offset: 0x00006BE8
	private void FireHook()
	{
		this.hasHadCooldownSet = false;
		Player player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		AudioManager.Get().Play("hookshotFire");
		RopeBody ropeBody;
		if (!this.playerInfo.useRopeOnOtherPlayer)
		{
			Vec2 vec = this.fixTrans.position + player.AimVector() * this.hookSpawnOffset;
			Rope rope = FixTransform.InstantiateFixed<Rope>(this.ropePrefab, vec);
			ropeBody = rope.Initialize(vec, this.playerInfo.slimeController.body.position, this.playerInfo.isGrounded, this.playerInfo.playerId, this.startingSegmentSeparation, this.playerInfo.playerMaterial);
			this.firedRopeNumber = ropeBody.number;
			FixTransform.InstantiateFixed<RopeHook>(this.hookPrefab, vec).Initialize(ropeBody, true, ((player.AimVector() == Vec2.zero) ? Vec2.right : player.AimVector()) * this.hookSpeed, rope, this.playerInfo.playerId);
			this.playerInfo.slimeController.body.selfImposedVelocity = Vec2.zero;
			this.playerInfo.slimeController.body.AttachRope(null, false);
			this.playerInfo.slimeController.body.AttachRope(ropeBody, false);
			this.ropeBody = ropeBody;
			return;
		}
		Vec2 vec2 = this.playerInfo.playerToUseRopeOn.fixTrans.position + player.AimVector() * this.hookSpawnOffset;
		Rope rope2 = FixTransform.InstantiateFixed<Rope>(this.ropePrefab, vec2);
		int playerId = this.playerInfo.playerToUseRopeOn.fixTrans.GetComponent<IPlayerIdHolder>().GetPlayerId();
		ropeBody = rope2.Initialize(vec2, this.playerInfo.playerToUseRopeOn.fixTrans.position, this.playerInfo.isGrounded, this.playerInfo.playerId, this.startingSegmentSeparation, this.playerInfo.playerMaterial);
		this.firedRopeNumber = ropeBody.number;
		FixTransform.InstantiateFixed<RopeHook>(this.hookPrefab, vec2).Initialize(ropeBody, true, ((player.AimVector() == Vec2.zero) ? Vec2.right : player.AimVector()) * this.hookSpeed, rope2, playerId);
		this.playerInfo.slimeController.body.selfImposedVelocity = Vec2.zero;
		PlayerBody component = this.playerInfo.playerToUseRopeOn.fixTrans.GetComponent<PlayerBody>();
		if (component != null)
		{
			component.selfImposedVelocity = Vec2.zero;
			component.AttachRope(null, false);
			component.AttachRope(ropeBody, false);
		}
		else
		{
			BounceBall component2 = this.playerInfo.playerToUseRopeOn.fixTrans.GetComponent<BounceBall>();
			if (component2 != null)
			{
				component2.AttachRope(null, false);
			}
			if (component2 != null)
			{
				component2.AttachRope(ropeBody, false);
			}
		}
		this.hasHadCooldownSet = true;
		InstantAbility instantAbility = this.instantAbility;
		if (instantAbility == null)
		{
			return;
		}
		instantAbility.SetCoolDown(this.cooldown);
	}

	// Token: 0x0600009E RID: 158 RVA: 0x00008CDD File Offset: 0x00006EDD
	public override void Init()
	{
	}

	// Token: 0x0600009F RID: 159 RVA: 0x00008CDF File Offset: 0x00006EDF
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x040000FD RID: 253
	public Rope ropePrefab;

	// Token: 0x040000FE RID: 254
	public RopeHook hookPrefab;

	// Token: 0x040000FF RID: 255
	private FixTransform fixTrans;

	// Token: 0x04000100 RID: 256
	private InstantAbility instantAbility;

	// Token: 0x04000101 RID: 257
	private PlayerInfo playerInfo;

	// Token: 0x04000102 RID: 258
	public LayerMask layermask;

	// Token: 0x04000103 RID: 259
	public static int player1Ropes;

	// Token: 0x04000104 RID: 260
	public Fix hookSpawnOffset;

	// Token: 0x04000105 RID: 261
	public Fix hookSpeed;

	// Token: 0x04000106 RID: 262
	public int framesBetweenReelIns;

	// Token: 0x04000107 RID: 263
	private int framesSinceReelIn;

	// Token: 0x04000108 RID: 264
	private bool hasHadCooldownSet;

	// Token: 0x04000109 RID: 265
	public Fix startingSegmentSeparation;

	// Token: 0x0400010A RID: 266
	public Fix reeledInSegmentSeparation;

	// Token: 0x0400010B RID: 267
	public Fix ReelInSpeed;

	// Token: 0x0400010C RID: 268
	public Fix minimumSqrdRopeLength;

	// Token: 0x0400010D RID: 269
	public Fix separationBeforeReelinDeletion;

	// Token: 0x0400010E RID: 270
	public Fix cooldown;

	// Token: 0x0400010F RID: 271
	private int tickWhenUsedLast;

	// Token: 0x04000110 RID: 272
	private uint firedRopeNumber;

	// Token: 0x04000111 RID: 273
	private RopeBody ropeBody;
}
