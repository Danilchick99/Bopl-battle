using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x02000076 RID: 118
public class Revive : MonoUpdatable
{
	// Token: 0x06000481 RID: 1153 RVA: 0x00034D0F File Offset: 0x00032F0F
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
	}

	// Token: 0x06000482 RID: 1154 RVA: 0x00034D17 File Offset: 0x00032F17
	public override void Init()
	{
	}

	// Token: 0x06000483 RID: 1155 RVA: 0x00034D1C File Offset: 0x00032F1C
	public void SetReviveFlag(GameObject indicator)
	{
		if (this.reviveIndicator != null && !this.reviveIndicator.IsDestroyed)
		{
			this.reviveIndicator.End();
			int num = this.player.RespawnPositions.Count - 1;
			while (num >= 0 && num < this.player.RespawnPositions.Count)
			{
				if (this.player.RespawnPositions[num] == null || (this.player.RespawnPositions[num] != null && this.player.RespawnPositions[num].IsDestroyed))
				{
					this.player.RespawnPositions.RemoveAt(num);
				}
				else
				{
					num--;
				}
			}
		}
		this.reviveIndicator = indicator.GetComponent<RevivePositionIndicator>();
		this.player = PlayerHandler.Get().GetPlayer(base.GetComponent<IPlayerIdHolder>().GetPlayerId());
		this.player.ExtraLife = ReviveStatus.willReviveOnDeath;
		this.player.ReviveInstance = this;
		this.player.RespawnPositions.Add(this.reviveIndicator);
	}

	// Token: 0x06000484 RID: 1156 RVA: 0x00034E37 File Offset: 0x00033037
	public override void UpdateSim(Fix SimDeltaTime)
	{
	}

	// Token: 0x04000573 RID: 1395
	private Player player;

	// Token: 0x04000574 RID: 1396
	[SerializeField]
	private Vec2 positionOffset;

	// Token: 0x04000575 RID: 1397
	private RevivePositionIndicator reviveIndicator;
}
