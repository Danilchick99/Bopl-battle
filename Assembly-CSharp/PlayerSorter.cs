using System;
using System.Collections.Generic;

// Token: 0x02000104 RID: 260
public class PlayerSorter : IComparer<Player>
{
	// Token: 0x0600096B RID: 2411 RVA: 0x0005E4F5 File Offset: 0x0005C6F5
	public int Compare(Player x, Player y)
	{
		if (x.IsMostRecentWinner && y.IsMostRecentWinner)
		{
			return 0;
		}
		if (x.IsMostRecentWinner)
		{
			return -1000000;
		}
		if (y.IsMostRecentWinner)
		{
			return 1000000;
		}
		return y.GamesWon - x.GamesWon;
	}
}
