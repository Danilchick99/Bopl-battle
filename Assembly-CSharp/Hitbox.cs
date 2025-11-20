using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000015 RID: 21
public class Hitbox : MonoUpdatable, IPlayerIdHolder
{
	// Token: 0x06000088 RID: 136 RVA: 0x000081A1 File Offset: 0x000063A1
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
	}

	// Token: 0x06000089 RID: 137 RVA: 0x000081A9 File Offset: 0x000063A9
	public override void Init()
	{
	}

	// Token: 0x0600008A RID: 138 RVA: 0x000081AC File Offset: 0x000063AC
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (this.hitboxHandler == null)
		{
			Updater.DestroyFix(base.gameObject);
			return;
		}
		if (this.hitboxHandler.gameObject.activeInHierarchy != base.gameObject.activeInHierarchy)
		{
			base.gameObject.SetActive(this.hitboxHandler.gameObject.activeInHierarchy);
		}
	}

	// Token: 0x0600008B RID: 139 RVA: 0x0000820B File Offset: 0x0000640B
	public void Initialize(HitboxCombo hitboxHandler, int playerId)
	{
		this.hitboxHandler = hitboxHandler;
		this.id = playerId;
	}

	// Token: 0x0600008C RID: 140 RVA: 0x0000821B File Offset: 0x0000641B
	public void SetPlayerId(int id)
	{
		this.id = id;
	}

	// Token: 0x0600008D RID: 141 RVA: 0x00008224 File Offset: 0x00006424
	public int GetPlayerId()
	{
		return this.id;
	}

	// Token: 0x0600008E RID: 142 RVA: 0x0000822C File Offset: 0x0000642C
	public Material GetPlayerMaterial()
	{
		return null;
	}

	// Token: 0x040000F6 RID: 246
	private int id;

	// Token: 0x040000F7 RID: 247
	private HitboxCombo hitboxHandler;
}
