using System;

// Token: 0x020000BC RID: 188
public struct InputPacket
{
	// Token: 0x040008FC RID: 2300
	public uint seqNumber;

	// Token: 0x040008FD RID: 2301
	public byte joystickAngle;

	// Token: 0x040008FE RID: 2302
	public bool jump;

	// Token: 0x040008FF RID: 2303
	public bool ab1;

	// Token: 0x04000900 RID: 2304
	public bool ab2;

	// Token: 0x04000901 RID: 2305
	public bool ab3;

	// Token: 0x04000902 RID: 2306
	public bool start;

	// Token: 0x04000903 RID: 2307
	public bool select;

	// Token: 0x04000904 RID: 2308
	public bool w;

	// Token: 0x04000905 RID: 2309
	public bool a;

	// Token: 0x04000906 RID: 2310
	public bool s;

	// Token: 0x04000907 RID: 2311
	public bool d;

	// Token: 0x04000908 RID: 2312
	public byte targetDelayBufferSize;
}
