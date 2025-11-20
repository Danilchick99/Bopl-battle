using System;
using BoplFixedMath;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x020000AA RID: 170
public class InstantAbility : AbilityMonoBehaviour, IPlayerIdHolder
{
	// Token: 0x17000074 RID: 116
	// (get) Token: 0x06000656 RID: 1622 RVA: 0x0004476F File Offset: 0x0004296F
	public override bool IsRope
	{
		get
		{
			return this.isHookshot;
		}
	}

	// Token: 0x17000075 RID: 117
	// (get) Token: 0x06000657 RID: 1623 RVA: 0x00044777 File Offset: 0x00042977
	public override bool CooldownStoppedDuringTimeStop
	{
		get
		{
			return this.cooldownStoppedDuringTimeStop;
		}
	}

	// Token: 0x17000076 RID: 118
	// (get) Token: 0x06000658 RID: 1624 RVA: 0x0004477F File Offset: 0x0004297F
	public override bool IgnoreNextCooldown
	{
		get
		{
			return this.ignoreNextCooldown;
		}
	}

	// Token: 0x06000659 RID: 1625 RVA: 0x00044787 File Offset: 0x00042987
	public override PlayerCollision GetPlayerCollision()
	{
		return null;
	}

	// Token: 0x0600065A RID: 1626 RVA: 0x0004478A File Offset: 0x0004298A
	public override SlimeController GetSlimeController()
	{
		return this.slimeController;
	}

	// Token: 0x0600065B RID: 1627 RVA: 0x00044792 File Offset: 0x00042992
	public override void UpdateCooldowns(PlayerBody playerBody)
	{
		if (this.IsRope)
		{
			HookshotInstant hookshotInstant = this.hookshotInstant;
			if (hookshotInstant == null)
			{
				return;
			}
			hookshotInstant.UpdateCooldowns(playerBody);
		}
	}

	// Token: 0x0600065C RID: 1628 RVA: 0x000447AD File Offset: 0x000429AD
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.ignoreNextCooldown = false;
		if (this.isHookshot)
		{
			this.hookshotInstant = base.GetComponent<HookshotInstant>();
		}
		this.fixTrans = base.GetComponent<FixTransform>();
	}

	// Token: 0x0600065D RID: 1629 RVA: 0x000447DC File Offset: 0x000429DC
	public override void EnterAbility(PlayerInfo playerInfo, Action<AbilityExitInfo> onExitAbility)
	{
		this.playerInfo = playerInfo;
		base.gameObject.SetActive(true);
		this.slimeController = playerInfo.slimeController;
		this.fixTrans.position = playerInfo.position;
		UnityEvent unityEvent = this.funcOnEnter;
		if (unityEvent != null)
		{
			unityEvent.Invoke();
		}
		if (this.EffectOnEnter != null)
		{
			FixTransform.InstantiateFixed(this.EffectOnEnter, playerInfo.position);
		}
		if (!string.IsNullOrEmpty(this.AudioOnCast))
		{
			AudioManager.Get().Play(this.AudioOnCast);
		}
		base.gameObject.SetActive(false);
	}

	// Token: 0x0600065E RID: 1630 RVA: 0x00044873 File Offset: 0x00042A73
	public override void ExitAbility(AbilityExitInfo info)
	{
		base.gameObject.SetActive(false);
	}

	// Token: 0x0600065F RID: 1631 RVA: 0x00044881 File Offset: 0x00042A81
	public override Fix GetCooldown()
	{
		return this.cooldown;
	}

	// Token: 0x06000660 RID: 1632 RVA: 0x00044889 File Offset: 0x00042A89
	public void SetCoolDown(Fix newCooldown)
	{
		this.cooldown = newCooldown;
	}

	// Token: 0x06000661 RID: 1633 RVA: 0x00044892 File Offset: 0x00042A92
	public Material GetPlayerMaterial()
	{
		return this.playerInfo.playerMaterial;
	}

	// Token: 0x06000662 RID: 1634 RVA: 0x0004489F File Offset: 0x00042A9F
	public int GetPlayerId()
	{
		return this.playerInfo.playerId;
	}

	// Token: 0x06000663 RID: 1635 RVA: 0x000448AC File Offset: 0x00042AAC
	public override bool IsInstant()
	{
		return true;
	}

	// Token: 0x06000664 RID: 1636 RVA: 0x000448AF File Offset: 0x00042AAF
	public void SetPlayerId(int id)
	{
		this.playerInfo.playerId = id;
	}

	// Token: 0x06000665 RID: 1637 RVA: 0x000448BD File Offset: 0x00042ABD
	public override bool IsCastable(Player player)
	{
		return !this.isInvisibilty || player == null || !player.isInvisible;
	}

	// Token: 0x06000666 RID: 1638 RVA: 0x000448D5 File Offset: 0x00042AD5
	public override void Init()
	{
	}

	// Token: 0x06000667 RID: 1639 RVA: 0x000448D7 File Offset: 0x00042AD7
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x040007FE RID: 2046
	public GameObject EffectOnEnter;

	// Token: 0x040007FF RID: 2047
	public UnityEvent funcOnEnter;

	// Token: 0x04000800 RID: 2048
	public string AudioOnCast;

	// Token: 0x04000801 RID: 2049
	[NonSerialized]
	public PlayerInfo playerInfo;

	// Token: 0x04000802 RID: 2050
	private FixTransform fixTrans;

	// Token: 0x04000803 RID: 2051
	[SerializeField]
	private Fix cooldown = Fix.One;

	// Token: 0x04000804 RID: 2052
	public bool isHookshot;

	// Token: 0x04000805 RID: 2053
	public bool cooldownStoppedDuringTimeStop;

	// Token: 0x04000806 RID: 2054
	[NonSerialized]
	public bool ignoreNextCooldown;

	// Token: 0x04000807 RID: 2055
	private SlimeController slimeController;

	// Token: 0x04000808 RID: 2056
	private HookshotInstant hookshotInstant;

	// Token: 0x04000809 RID: 2057
	public bool isInvisibilty;
}
