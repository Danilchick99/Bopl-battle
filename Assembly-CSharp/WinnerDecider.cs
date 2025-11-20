using System;
using System.Collections.Generic;

// Token: 0x02000109 RID: 265
public class WinnerDecider : IComparer<Player>
{
	// Token: 0x0600099D RID: 2461 RVA: 0x0005FA44 File Offset: 0x0005DC44
	public int Compare(Player x, Player y)
	{
		if (x.GamesWon == y.GamesWon)
		{
			return y.Kills.CompareTo(x.Kills);
		}
		return y.GamesWon.CompareTo(x.GamesWon);
	}
}
