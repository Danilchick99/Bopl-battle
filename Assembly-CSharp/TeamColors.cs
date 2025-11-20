using System;
using UnityEngine;

// Token: 0x020000EB RID: 235
[CreateAssetMenu(fileName = "TeamColors", menuName = "Dynaslimes/TeamColors", order = 1)]
public class TeamColors : ScriptableObject
{
	// Token: 0x170000C0 RID: 192
	public TeamColor this[int key]
	{
		get
		{
			return this.teamColors[key];
		}
		set
		{
			this.teamColors[key] = value;
		}
	}

	// Token: 0x170000C1 RID: 193
	// (get) Token: 0x060008B8 RID: 2232 RVA: 0x000588E0 File Offset: 0x00056AE0
	public int Length
	{
		get
		{
			return this.teamColors.Length;
		}
	}

	// Token: 0x04000AE2 RID: 2786
	public TeamColor[] teamColors;
}
