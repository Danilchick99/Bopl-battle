using System;
using BoplFixedMath;
using UnityEngine;

// Token: 0x020000A3 RID: 163
public class GameTime
{
	// Token: 0x1700006F RID: 111
	// (get) Token: 0x06000626 RID: 1574 RVA: 0x000441F4 File Offset: 0x000423F4
	// (set) Token: 0x06000627 RID: 1575 RVA: 0x000441FB File Offset: 0x000423FB
	public static Fix PlayerTimeScale { get; set; } = (Fix)1f;

	// Token: 0x06000628 RID: 1576 RVA: 0x00044203 File Offset: 0x00042403
	public static bool IsTimeStopped()
	{
		return GameTime.PlayerTimeScale < (Fix)0.01f;
	}

	// Token: 0x06000629 RID: 1577 RVA: 0x00044219 File Offset: 0x00042419
	public static bool IsTimeStoppedFor(int playerId)
	{
		return playerId != Constants.ENVIRONMENTAL_PLAYER_ID && GameTime.IsTimeStopped() && !PlayerHandler.Get().GetPlayer(playerId).isProtectedFromTimeStop;
	}

	// Token: 0x0600062A RID: 1578 RVA: 0x00044241 File Offset: 0x00042441
	public static float DeltaTime(int id)
	{
		if (PlayerHandler.Get().GetPlayer(id) == null)
		{
			return Time.deltaTime;
		}
		if (!PlayerHandler.Get().GetPlayer(id).isProtectedFromTimeStop)
		{
			return Time.deltaTime * (float)GameTime.PlayerTimeScale;
		}
		return Time.deltaTime;
	}

	// Token: 0x0600062B RID: 1579 RVA: 0x0004427F File Offset: 0x0004247F
	public static Fix FixedDeltaTime(int id, Fix simDeltaTime)
	{
		if (PlayerHandler.Get().GetPlayer(id) == null)
		{
			return simDeltaTime;
		}
		if (!PlayerHandler.Get().GetPlayer(id).isProtectedFromTimeStop)
		{
			return simDeltaTime * GameTime.PlayerTimeScale;
		}
		return simDeltaTime;
	}

	// Token: 0x0600062C RID: 1580 RVA: 0x000442AF File Offset: 0x000424AF
	public static Fix FixedDeltaTime(IPlayerIdHolder idHolder, Fix simDeltaTime)
	{
		if (idHolder == null)
		{
			return simDeltaTime;
		}
		return GameTime.FixedDeltaTime(idHolder.GetPlayerId(), simDeltaTime);
	}

	// Token: 0x0600062D RID: 1581 RVA: 0x000442C2 File Offset: 0x000424C2
	public static float DeltaTime(IPlayerIdHolder idHolder)
	{
		if (idHolder == null)
		{
			return Time.deltaTime;
		}
		return GameTime.DeltaTime(idHolder.GetPlayerId());
	}

	// Token: 0x040007E6 RID: 2022
	public static readonly Fix FixedTimeStep = Fix.One / (Fix)60L;
}
