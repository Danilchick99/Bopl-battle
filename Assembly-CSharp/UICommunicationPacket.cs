using System;

// Token: 0x020000BA RID: 186
public struct UICommunicationPacket
{
	// Token: 0x1700007D RID: 125
	// (get) Token: 0x060006C4 RID: 1732 RVA: 0x00048CBF File Offset: 0x00046EBF
	public UIPacketType PacketTypeAsEnum
	{
		get
		{
			return (UIPacketType)this.packetType;
		}
	}

	// Token: 0x040008F7 RID: 2295
	public byte packetType;
}
