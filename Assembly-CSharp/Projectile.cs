using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000DB RID: 219
public class Projectile : MonoUpdatable, IPlayerIdHolder
{
	// Token: 0x170000B9 RID: 185
	// (get) Token: 0x06000803 RID: 2051 RVA: 0x00052F76 File Offset: 0x00051176
	// (set) Token: 0x06000804 RID: 2052 RVA: 0x00052F7E File Offset: 0x0005117E
	public int PlayerOwnerId
	{
		get
		{
			return this.playerOwnerId;
		}
		set
		{
			this.playerOwnerId = value;
		}
	}

	// Token: 0x06000805 RID: 2053 RVA: 0x00052F88 File Offset: 0x00051188
	private void OnDrawGizmos()
	{
		if (this.canHurtOwner)
		{
			DPhysicsCircle component = base.GetComponent<DPhysicsCircle>();
			if (component)
			{
				Gizmos.DrawWireSphere(base.transform.position, (float)component.radius * 5f);
			}
		}
	}

	// Token: 0x06000806 RID: 2054 RVA: 0x00052FCE File Offset: 0x000511CE
	public void SetPlayerId(int id)
	{
		this.playerOwnerId = id;
	}

	// Token: 0x06000807 RID: 2055 RVA: 0x00052FD7 File Offset: 0x000511D7
	public int GetPlayerId()
	{
		return this.playerOwnerId;
	}

	// Token: 0x06000808 RID: 2056 RVA: 0x00052FDF File Offset: 0x000511DF
	public Material GetPlayerMaterial()
	{
		return null;
	}

	// Token: 0x06000809 RID: 2057 RVA: 0x00052FE2 File Offset: 0x000511E2
	public override void Init()
	{
	}

	// Token: 0x0600080A RID: 2058 RVA: 0x00052FE4 File Offset: 0x000511E4
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		this.body = base.GetComponent<BoplBody>();
	}

	// Token: 0x0600080B RID: 2059 RVA: 0x00052FF8 File Offset: 0x000511F8
	public void DelayedEnableHurtOwner(Fix delay)
	{
		this.EnableHurtOwnerSeconds = delay;
	}

	// Token: 0x0600080C RID: 2060 RVA: 0x00053004 File Offset: 0x00051204
	public override void UpdateSim(Fix simDeltaTime)
	{
		this.timePassed += simDeltaTime * GameTime.PlayerTimeScale;
		if (this.EnableHurtOwnerSeconds > 0L && this.timePassed > this.EnableHurtOwnerSeconds)
		{
			this.canHurtOwner = true;
			this.EnableHurtOwnerSeconds = (Fix)(-1L);
		}
	}

	// Token: 0x04000A2E RID: 2606
	private int playerOwnerId;

	// Token: 0x04000A2F RID: 2607
	private BoplBody body;

	// Token: 0x04000A30 RID: 2608
	public bool IgnitesExplosives = true;

	// Token: 0x04000A31 RID: 2609
	public bool canHurtOwner;

	// Token: 0x04000A32 RID: 2610
	private Fix EnableHurtOwnerSeconds = (Fix)(-1L);

	// Token: 0x04000A33 RID: 2611
	[HideInInspector]
	public Fix timePassed;
}
