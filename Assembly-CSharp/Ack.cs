using System;

// Token: 0x020000BE RID: 190
public struct Ack
{
	// Token: 0x1700007E RID: 126
	// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00048CC7 File Offset: 0x00046EC7
	public UIPingType PacketTypeAsEnum
	{
		get
		{
			return (UIPingType)this.playerId;
		}
	}

	// Token: 0x0400090B RID: 2315
	public byte playerId;

	// Token: 0x0400090C RID: 2316
	public byte level;

	// Token: 0x0400090D RID: 2317
	public uint seqNumber;
}
