using System;
using UnityEngine;

// Token: 0x0200009B RID: 155
public class EmptyPlayerIdHolder : MonoBehaviour, IPlayerIdHolder
{
	// Token: 0x060005E3 RID: 1507 RVA: 0x00041DDD File Offset: 0x0003FFDD
	public int GetPlayerId()
	{
		return this.id;
	}

	// Token: 0x060005E4 RID: 1508 RVA: 0x00041DE5 File Offset: 0x0003FFE5
	public Material GetPlayerMaterial()
	{
		return this.material;
	}

	// Token: 0x060005E5 RID: 1509 RVA: 0x00041DED File Offset: 0x0003FFED
	public void SetPlayerId(int id)
	{
		this.id = id;
	}

	// Token: 0x0400078D RID: 1933
	public int id = 1;

	// Token: 0x0400078E RID: 1934
	public Material material;
}
