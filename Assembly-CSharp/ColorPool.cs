using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000108 RID: 264
public class ColorPool : MonoBehaviour
{
	// Token: 0x06000994 RID: 2452 RVA: 0x0005F844 File Offset: 0x0005DA44
	public Material GetMaterial(int playerId)
	{
		return this.colors[this.playerPos[playerId]];
	}

	// Token: 0x06000995 RID: 2453 RVA: 0x0005F85C File Offset: 0x0005DA5C
	public void SelectColor(int playerId)
	{
		this.colorTaken[this.playerPos[playerId]] = true;
		int num = 0;
		for (int i = 0; i < this.colorTaken.Length; i++)
		{
			if (this.colorTaken[i])
			{
				num++;
			}
		}
		if (num >= this.colors.Count)
		{
			return;
		}
		for (int j = 1; j < this.playerPos.Length; j++)
		{
			if (this.playerPos[j] == this.playerPos[playerId] && j != playerId)
			{
				this.NextPos(j);
			}
		}
	}

	// Token: 0x06000996 RID: 2454 RVA: 0x0005F8DB File Offset: 0x0005DADB
	public void DeselectColor(int playerId)
	{
		this.colorTaken[this.playerPos[playerId]] = false;
	}

	// Token: 0x06000997 RID: 2455 RVA: 0x0005F8F0 File Offset: 0x0005DAF0
	public void NextPos(int playerId)
	{
		int num = (this.playerPos[playerId] + 1) % this.colors.Count;
		while (this.colorTaken[num])
		{
			num = (num + 1) % this.colors.Count;
		}
		this.playerPos[playerId] = num;
	}

	// Token: 0x06000998 RID: 2456 RVA: 0x0005F939 File Offset: 0x0005DB39
	public int PlayerPos(int id)
	{
		return this.playerPos[id];
	}

	// Token: 0x06000999 RID: 2457 RVA: 0x0005F943 File Offset: 0x0005DB43
	public void SetPlayerPos(int id, int pos)
	{
		while (this.playerPos[id] != pos)
		{
			this.NextPos(id);
		}
	}

	// Token: 0x0600099A RID: 2458 RVA: 0x0005F95C File Offset: 0x0005DB5C
	public void PrevPos(int playerId)
	{
		int num = (this.playerPos[playerId] + this.colors.Count - 1) % this.colors.Count;
		while (this.colorTaken[num])
		{
			num = (num + this.colors.Count - 1) % this.colors.Count;
		}
		this.playerPos[playerId] = num;
	}

	// Token: 0x0600099B RID: 2459 RVA: 0x0005F9C0 File Offset: 0x0005DBC0
	private void Start()
	{
		this.colorTaken = new bool[this.colors.Count];
		this.playerPos = new int[Constants.MAX_PLAYERS + 1];
		for (int i = 1; i < Constants.MAX_PLAYERS + 1; i++)
		{
			this.playerPos[i] = (i - 1) % this.colors.Count;
		}
		for (int j = 0; j < this.colorTaken.Length; j++)
		{
			this.colorTaken[j] = false;
		}
	}

	// Token: 0x04000C14 RID: 3092
	public List<Material> colors;

	// Token: 0x04000C15 RID: 3093
	private int[] playerPos;

	// Token: 0x04000C16 RID: 3094
	private bool[] colorTaken;
}
