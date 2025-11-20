using System;
using UnityEngine;

// Token: 0x020000D3 RID: 211
[CreateAssetMenu(fileName = "PlayerColors", menuName = "Dynaslimes/PlayerColors", order = 1)]
public class PlayerColors : ScriptableObject
{
	// Token: 0x170000B4 RID: 180
	public PlayerColor this[int key]
	{
		get
		{
			return this.playerColors[key];
		}
		set
		{
			this.playerColors[key] = value;
		}
	}

	// Token: 0x170000B5 RID: 181
	// (get) Token: 0x060007C2 RID: 1986 RVA: 0x00051004 File Offset: 0x0004F204
	public int Length
	{
		get
		{
			return this.playerColors.Length;
		}
	}

	// Token: 0x040009D1 RID: 2513
	public PlayerColor[] playerColors;
}
