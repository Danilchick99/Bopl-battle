using System;
using UnityEngine;

// Token: 0x02000137 RID: 311
public class WinnerTriangleCanvas : MonoBehaviour
{
	// Token: 0x06000AF4 RID: 2804 RVA: 0x0006938D File Offset: 0x0006758D
	private void Awake()
	{
		WinnerTriangleCanvas.instance = this;
	}

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x06000AF5 RID: 2805 RVA: 0x00069395 File Offset: 0x00067595
	public static bool HasBeenSpawned
	{
		get
		{
			return WinnerTriangleCanvas.instance != null;
		}
	}

	// Token: 0x04000DAA RID: 3498
	public static WinnerTriangleCanvas instance;

	// Token: 0x04000DAB RID: 3499
	public CharacterStatsList charStatsList;
}
