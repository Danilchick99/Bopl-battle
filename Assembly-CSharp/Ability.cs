using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000087 RID: 135
public class Ability : AbilityMonoBehaviour, IPlayerIdHolder
{
	// Token: 0x17000065 RID: 101
	// (get) Token: 0x0600054A RID: 1354 RVA: 0x0003E2B6 File Offset: 0x0003C4B6
	public override bool IsRope
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000066 RID: 102
	// (get) Token: 0x0600054B RID: 1355 RVA: 0x0003E2B9 File Offset: 0x0003C4B9
	public override bool IgnoreNextCooldown
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17000067 RID: 103
	// (get) Token: 0x0600054C RID: 1356 RVA: 0x0003E2BC File Offset: 0x0003C4BC
	public override bool CooldownStoppedDuringTimeStop
	{
		get
		{
			return this.cooldownStoppedDuringTimeStop;
		}
	}

	// Token: 0x0600054D RID: 1357 RVA: 0x0003E2C4 File Offset: 0x0003C4C4
	public override void UpdateCooldowns(PlayerBody playerbody)
	{
	}

	// Token: 0x0600054E RID: 1358 RVA: 0x0003E2C6 File Offset: 0x0003C4C6
	public PlayerInfo GetPlayerInfo()
	{
		return this.playerInfo;
	}

	// Token: 0x0600054F RID: 1359 RVA: 0x0003E2CE File Offset: 0x0003C4CE
	public override Fix GetCooldown()
	{
		return this.Cooldown;
	}

	// Token: 0x06000550 RID: 1360 RVA: 0x0003E2D6 File Offset: 0x0003C4D6
	public Material GetPlayerMaterial()
	{
		return this.playerInfo.playerMaterial;
	}

	// Token: 0x06000551 RID: 1361 RVA: 0x0003E2E3 File Offset: 0x0003C4E3
	public int GetPlayerId()
	{
		return this.playerInfo.playerId;
	}

	// Token: 0x06000552 RID: 1362 RVA: 0x0003E2F0 File Offset: 0x0003C4F0
	public override void Init()
	{
	}

	// Token: 0x06000553 RID: 1363 RVA: 0x0003E2F4 File Offset: 0x0003C4F4
	public void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.abilityComponents = base.GetComponents<IAbilityComponent>();
		this.potentialCollider = base.GetComponent<IPhysicsCollider>();
		this.spriteRen = base.GetComponent<SpriteRenderer>();
		this.playerBody = base.GetComponent<PlayerBody>();
		this.playerCol = base.GetComponent<PlayerCollision>();
	}

	// Token: 0x06000554 RID: 1364 RVA: 0x0003E343 File Offset: 0x0003C543
	public override PlayerCollision GetPlayerCollision()
	{
		return this.playerCol;
	}

	// Token: 0x06000555 RID: 1365 RVA: 0x0003E34B File Offset: 0x0003C54B
	public override SlimeController GetSlimeController()
	{
		return this.slimeController;
	}

	// Token: 0x06000556 RID: 1366 RVA: 0x0003E354 File Offset: 0x0003C554
	public override void EnterAbility(PlayerInfo playerInfo, Action<AbilityExitInfo> onExitAbility)
	{
		this.playerInfo = playerInfo;
		this.onExitAbility = onExitAbility;
		base.gameObject.SetActive(true);
		this.slimeController = playerInfo.slimeController;
		if (this.playerCol != null && !this.playerCol.IsDestroyed && this.slimeController != null && !this.slimeController.IsDestroyed && this.slimeController.GetPlayerCollision() != null && !this.slimeController.GetPlayerCollision().IsDestroyed)
		{
			this.playerCol.CopyIgnoredColliderFrom(this.slimeController.GetPlayerCollision());
		}
		if (this.playerBody != null && playerInfo.ropeBody != null)
		{
			this.playerBody.AttachRope(playerInfo.ropeBody, playerInfo.topAttachment);
		}
		if (this.potentialCollider != null)
		{
			this.potentialCollider.Scale = PlayerHandler.Get().GetPlayer(playerInfo.playerId).Scale;
		}
		Player player = PlayerHandler.Get().GetPlayer(playerInfo.playerId);
		if (player != null)
		{
			player.SetPosition(this.potentialCollider.position, this.slimeController);
		}
		for (int i = 0; i < this.abilityComponents.Length; i++)
		{
			this.abilityComponents[i].OnEnterAbility();
		}
	}

	// Token: 0x06000557 RID: 1367 RVA: 0x0003E499 File Offset: 0x0003C699
	private void LateUpdate()
	{
		Invisibility.SetAlphaBasedOnPlayerInvisibiltyTime(PlayerHandler.Get().GetPlayer(this.playerInfo.playerId), this.spriteRen);
	}

	// Token: 0x06000558 RID: 1368 RVA: 0x0003E4BC File Offset: 0x0003C6BC
	public override void UpdateSim(Fix simDeltaTime)
	{
		Player player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		if (this.potentialCollider != null)
		{
			if (player.Scale != this.prevScale)
			{
				Fix scaleMultiplier = player.Scale / this.prevScale;
				this.prevScale = player.Scale;
				for (int i = 0; i < this.abilityComponents.Length; i++)
				{
					this.abilityComponents[i].OnScaleChanged(scaleMultiplier);
				}
			}
			this.potentialCollider.Scale = player.Scale;
			if (player != null)
			{
				player.SetPosition(this.potentialCollider.position, this.slimeController);
			}
		}
	}

	// Token: 0x06000559 RID: 1369 RVA: 0x0003E564 File Offset: 0x0003C764
	public override void ExitAbility(AbilityExitInfo exitInfo)
	{
		if (this.playerBody != null && this.playerBody.ropeBody != null)
		{
			exitInfo.topAttachment = this.playerBody.topAttachment;
			exitInfo.ropeAttachment = this.playerBody.ropeBody;
			this.playerBody.EnterAbilityClearRope();
		}
		if (this.playerCol != null && !this.playerCol.IsDestroyed && this.slimeController != null && !this.slimeController.IsDestroyed && this.slimeController.GetPlayerCollision() != null && !this.slimeController.GetPlayerCollision().IsDestroyed)
		{
			this.slimeController.GetPlayerCollision().CopyIgnoredColliderFrom(this.playerCol);
		}
		Player player = PlayerHandler.Get().GetPlayer(this.playerInfo.playerId);
		if (player != null)
		{
			player.SetPosition(this.potentialCollider.position, this.slimeController);
		}
		base.gameObject.SetActive(false);
		this.onExitAbility(exitInfo);
	}

	// Token: 0x0600055A RID: 1370 RVA: 0x0003E675 File Offset: 0x0003C875
	public void SetPlayerId(int id)
	{
		this.playerInfo.playerId = id;
	}

	// Token: 0x0600055B RID: 1371 RVA: 0x0003E683 File Offset: 0x0003C883
	public override bool IsInstant()
	{
		return false;
	}

	// Token: 0x0600055C RID: 1372 RVA: 0x0003E686 File Offset: 0x0003C886
	public override bool IsCastable(Player player)
	{
		return this.isCastable;
	}

	// Token: 0x040006CB RID: 1739
	public Fix Cooldown;

	// Token: 0x040006CC RID: 1740
	public bool KillPlayersOnContact;

	// Token: 0x040006CD RID: 1741
	private PlayerInfo playerInfo;

	// Token: 0x040006CE RID: 1742
	private Action<AbilityExitInfo> onExitAbility;

	// Token: 0x040006CF RID: 1743
	public bool isPushable;

	// Token: 0x040006D0 RID: 1744
	public bool cooldownStoppedDuringTimeStop;

	// Token: 0x040006D1 RID: 1745
	private IAbilityComponent[] abilityComponents;

	// Token: 0x040006D2 RID: 1746
	private IPhysicsCollider potentialCollider;

	// Token: 0x040006D3 RID: 1747
	private SpriteRenderer spriteRen;

	// Token: 0x040006D4 RID: 1748
	private PlayerBody playerBody;

	// Token: 0x040006D5 RID: 1749
	private PlayerCollision playerCol;

	// Token: 0x040006D6 RID: 1750
	private SlimeController slimeController;

	// Token: 0x040006D7 RID: 1751
	private Fix prevScale = Fix.One;

	// Token: 0x040006D8 RID: 1752
	public bool isCastable = true;
}
