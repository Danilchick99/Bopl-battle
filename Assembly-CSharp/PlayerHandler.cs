using System;
using System.Collections.Generic;

// Token: 0x020000D4 RID: 212
public class PlayerHandler
{
	// Token: 0x060007C4 RID: 1988 RVA: 0x00051016 File Offset: 0x0004F216
	public void ResetForNextStage()
	{
	}

	// Token: 0x060007C5 RID: 1989 RVA: 0x00051018 File Offset: 0x0004F218
	public Player GetPlayer(int playerId)
	{
		for (int i = 0; i < this.playerList.Count; i++)
		{
			if (playerId == this.playerList[i].Id)
			{
				return this.playerList[i];
			}
		}
		return null;
	}

	// Token: 0x060007C6 RID: 1990 RVA: 0x0005105D File Offset: 0x0004F25D
	private PlayerHandler()
	{
		this.playerList = new List<Player>();
	}

	// Token: 0x060007C7 RID: 1991 RVA: 0x00051070 File Offset: 0x0004F270
	public int NumberOfPlayers()
	{
		if (this.playerList != null)
		{
			return this.playerList.Count;
		}
		return 0;
	}

	// Token: 0x060007C8 RID: 1992 RVA: 0x00051087 File Offset: 0x0004F287
	public void SetPlayerList(List<Player> playerlist)
	{
		this.playerList = playerlist;
	}

	// Token: 0x060007C9 RID: 1993 RVA: 0x00051090 File Offset: 0x0004F290
	public static PlayerHandler Get()
	{
		if (PlayerHandler.instance == null)
		{
			PlayerHandler.instance = new PlayerHandler();
		}
		return PlayerHandler.instance;
	}

	// Token: 0x060007CA RID: 1994 RVA: 0x000510A8 File Offset: 0x0004F2A8
	public List<Player> PlayerList()
	{
		return this.playerList;
	}

	// Token: 0x060007CB RID: 1995 RVA: 0x000510B0 File Offset: 0x0004F2B0
	public int TeamsLeft()
	{
		int num = 0;
		for (int i = 0; i < this.playerList.Count; i++)
		{
			if (this.playerList[i].IsAlive)
			{
				bool flag = false;
				for (int j = i + 1; j < this.playerList.Count; j++)
				{
					flag |= (this.playerList[j].IsAlive && this.playerList[j].Team == this.playerList[i].Team);
				}
				if (!flag)
				{
					num++;
				}
			}
		}
		return num;
	}

	// Token: 0x060007CC RID: 1996 RVA: 0x0005114C File Offset: 0x0004F34C
	public bool HasAliveTeammate(int playerId)
	{
		bool flag = false;
		Player player = this.GetPlayer(playerId);
		for (int i = 0; i < this.playerList.Count; i++)
		{
			flag |= (this.playerList[i].IsAlive && this.playerList[i].Team == player.Team);
		}
		return flag;
	}

	// Token: 0x060007CD RID: 1997 RVA: 0x000511AC File Offset: 0x0004F3AC
	public int NumberOfTeams()
	{
		int num = 0;
		for (int i = 0; i < this.playerList.Count; i++)
		{
			bool flag = false;
			for (int j = i + 1; j < this.playerList.Count; j++)
			{
				flag |= (this.playerList[j].Team == this.playerList[i].Team);
			}
			if (!flag)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x040009D2 RID: 2514
	private static PlayerHandler instance;

	// Token: 0x040009D3 RID: 2515
	private List<Player> playerList;
}
