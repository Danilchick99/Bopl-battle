using System;

// Token: 0x020000B7 RID: 183
public struct StartRequestPacket
{
	// Token: 0x040008C8 RID: 2248
	public ushort seqNum;

	// Token: 0x040008C9 RID: 2249
	public uint seed;

	// Token: 0x040008CA RID: 2250
	public byte nrOfPlayers;

	// Token: 0x040008CB RID: 2251
	public byte nrOfAbilites;

	// Token: 0x040008CC RID: 2252
	public byte currentLevel;

	// Token: 0x040008CD RID: 2253
	public byte frameBufferSize;

	// Token: 0x040008CE RID: 2254
	public byte isDemoMask;

	// Token: 0x040008CF RID: 2255
	public ulong p1_id;

	// Token: 0x040008D0 RID: 2256
	public ulong p2_id;

	// Token: 0x040008D1 RID: 2257
	public ulong p3_id;

	// Token: 0x040008D2 RID: 2258
	public ulong p4_id;

	// Token: 0x040008D3 RID: 2259
	public byte p1_color;

	// Token: 0x040008D4 RID: 2260
	public byte p2_color;

	// Token: 0x040008D5 RID: 2261
	public byte p3_color;

	// Token: 0x040008D6 RID: 2262
	public byte p4_color;

	// Token: 0x040008D7 RID: 2263
	public byte p1_team;

	// Token: 0x040008D8 RID: 2264
	public byte p2_team;

	// Token: 0x040008D9 RID: 2265
	public byte p3_team;

	// Token: 0x040008DA RID: 2266
	public byte p4_team;

	// Token: 0x040008DB RID: 2267
	public byte p1_ability1;

	// Token: 0x040008DC RID: 2268
	public byte p1_ability2;

	// Token: 0x040008DD RID: 2269
	public byte p1_ability3;

	// Token: 0x040008DE RID: 2270
	public byte p2_ability1;

	// Token: 0x040008DF RID: 2271
	public byte p2_ability2;

	// Token: 0x040008E0 RID: 2272
	public byte p2_ability3;

	// Token: 0x040008E1 RID: 2273
	public byte p3_ability1;

	// Token: 0x040008E2 RID: 2274
	public byte p3_ability2;

	// Token: 0x040008E3 RID: 2275
	public byte p3_ability3;

	// Token: 0x040008E4 RID: 2276
	public byte p4_ability1;

	// Token: 0x040008E5 RID: 2277
	public byte p4_ability2;

	// Token: 0x040008E6 RID: 2278
	public byte p4_ability3;
}
