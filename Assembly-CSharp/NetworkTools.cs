using System;
using System.Collections.Generic;

// Token: 0x020000C7 RID: 199
public class NetworkTools
{
	// Token: 0x060006C6 RID: 1734 RVA: 0x00048CCF File Offset: 0x00046ECF
	public static uint SwapBytesIfLittleEndian(uint x)
	{
		if (BitConverter.IsLittleEndian)
		{
			return NetworkTools.SwapBytes(x);
		}
		return x;
	}

	// Token: 0x060006C7 RID: 1735 RVA: 0x00048CE0 File Offset: 0x00046EE0
	public static ushort SwapBytesIfLittleEndian(ushort x)
	{
		if (BitConverter.IsLittleEndian)
		{
			return NetworkTools.SwapBytes(x);
		}
		return x;
	}

	// Token: 0x060006C8 RID: 1736 RVA: 0x00048CF1 File Offset: 0x00046EF1
	public static ulong SwapBytesIfLittleEndian(ulong x)
	{
		if (BitConverter.IsLittleEndian)
		{
			return NetworkTools.SwapBytes(x);
		}
		return x;
	}

	// Token: 0x060006C9 RID: 1737 RVA: 0x00048D02 File Offset: 0x00046F02
	public static ushort SwapBytes(ushort x)
	{
		return (ushort)((int)((ushort)((x & 255) << 8)) | (x >> 8 & 255));
	}

	// Token: 0x060006CA RID: 1738 RVA: 0x00048D19 File Offset: 0x00046F19
	public static uint SwapBytes(uint x)
	{
		return ((x & 255U) << 24) + ((x & 65280U) << 8) + ((x & 16711680U) >> 8) + ((x & 4278190080U) >> 24);
	}

	// Token: 0x060006CB RID: 1739 RVA: 0x00048D44 File Offset: 0x00046F44
	public static ulong SwapBytes(ulong x)
	{
		return ((x & 255UL) << 56) + ((x & 65280UL) << 40) + ((x & 16711680UL) << 24) + ((x & (ulong)-16777216) << 8) + ((x & 1095216660480UL) >> 8) + ((x & 280375465082880UL) >> 24) + ((x & 71776119061217280UL) >> 40) + ((x & 18374686479671623680UL) >> 56);
	}

	// Token: 0x060006CC RID: 1740 RVA: 0x00048DBC File Offset: 0x00046FBC
	public static UICommunicationPacket ReadUICom(byte[] data)
	{
		return new UICommunicationPacket
		{
			packetType = data[0]
		};
	}

	// Token: 0x060006CD RID: 1741 RVA: 0x00048DDC File Offset: 0x00046FDC
	public static void EncodeUICom(ref byte[] data, UIPacketType type)
	{
		data[0] = (byte)type;
	}

	// Token: 0x060006CE RID: 1742 RVA: 0x00048DE4 File Offset: 0x00046FE4
	public static LobbyStateUpdate ReadLobbyStateUpdate(byte[] data)
	{
		return new LobbyStateUpdate
		{
			color = data[0],
			team = data[1],
			isReady = data[2]
		};
	}

	// Token: 0x060006CF RID: 1743 RVA: 0x00048E18 File Offset: 0x00047018
	public static void EncodeLobbyStateUpdate(ref byte[] data, byte color, byte team, byte isReady)
	{
		data[0] = color;
		data[1] = team;
		data[2] = isReady;
	}

	// Token: 0x060006D0 RID: 1744 RVA: 0x00048E29 File Offset: 0x00047029
	public static void EncodeLobbyInit(ref byte[] data, LobbyInit init)
	{
		data[0] = init.nrOfAbilites;
		data[1] = init.extraByte;
	}

	// Token: 0x060006D1 RID: 1745 RVA: 0x00048E40 File Offset: 0x00047040
	public static LobbyInit ReadLobbyInit(byte[] data)
	{
		return new LobbyInit
		{
			nrOfAbilites = data[0],
			extraByte = data[1]
		};
	}

	// Token: 0x060006D2 RID: 1746 RVA: 0x00048E6C File Offset: 0x0004706C
	public static SimpleLobbyReady ReadSimpleLobbyReady(byte[] data)
	{
		return new SimpleLobbyReady
		{
			ability1 = data[0],
			ability2 = data[1],
			ability3 = data[2],
			meaninglesByte = data[3]
		};
	}

	// Token: 0x060006D3 RID: 1747 RVA: 0x00048EAA File Offset: 0x000470AA
	public static void EncodeSimpleLobbyReady(ref byte[] data, int ability1, int ability2, int ability3)
	{
		data[0] = (byte)ability1;
		data[1] = (byte)ability2;
		data[2] = (byte)ability3;
		data[3] = 0;
	}

	// Token: 0x060006D4 RID: 1748 RVA: 0x00048EC4 File Offset: 0x000470C4
	public static LobbyReadyPacket ReadLobbyReadyPacket(byte[] data, ref byte[] ulongConversionHelperArray)
	{
		ulongConversionHelperArray[0] = data[7];
		ulongConversionHelperArray[1] = data[8];
		ulongConversionHelperArray[2] = data[9];
		ulongConversionHelperArray[3] = data[10];
		ulongConversionHelperArray[4] = data[11];
		ulongConversionHelperArray[5] = data[12];
		ulongConversionHelperArray[6] = data[13];
		ulongConversionHelperArray[7] = data[14];
		ulong steamId = NetworkTools.SwapBytesIfLittleEndian(BitConverter.ToUInt64(ulongConversionHelperArray, 0));
		return new LobbyReadyPacket
		{
			color = data[0],
			team = data[1],
			ability1 = data[2],
			ability2 = data[3],
			ability3 = data[4],
			usesKeyboardAndMouse = data[5],
			ownsFullGame = data[6],
			steamId = steamId
		};
	}

	// Token: 0x060006D5 RID: 1749 RVA: 0x00048F74 File Offset: 0x00047174
	public static void EncodeLobbyReadyPacket(ref byte[] data, int color, int team, int ability1, int ability2, int ability3, byte usesKeyBoardAndMouse, bool ownsFullGame, ulong steamId)
	{
		int num = 0;
		data[num++] = (byte)color;
		data[num++] = (byte)team;
		data[num++] = (byte)ability1;
		data[num++] = (byte)ability2;
		data[num++] = (byte)ability3;
		data[num++] = usesKeyBoardAndMouse;
		data[num++] = (ownsFullGame ? 1 : 0);
		steamId = NetworkTools.SwapBytesIfLittleEndian(steamId);
		byte[] bytes = BitConverter.GetBytes(steamId);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		data[num++] = bytes[4];
		data[num++] = bytes[5];
		data[num++] = bytes[6];
		data[num++] = bytes[7];
	}

	// Token: 0x060006D6 RID: 1750 RVA: 0x0004903C File Offset: 0x0004723C
	public static StartRequestPacket ReadStartRequest(byte[] data, ref byte[] uintConversionHelperArray, ref byte[] ulongConversionHelperArray, ref byte[] ushortConversionHelperArray)
	{
		StartRequestPacket result = default(StartRequestPacket);
		int num = 0;
		ushortConversionHelperArray[0] = data[num++];
		ushortConversionHelperArray[1] = data[num++];
		result.seqNum = NetworkTools.SwapBytesIfLittleEndian(BitConverter.ToUInt16(ushortConversionHelperArray, 0));
		uintConversionHelperArray[0] = data[num++];
		uintConversionHelperArray[1] = data[num++];
		uintConversionHelperArray[2] = data[num++];
		uintConversionHelperArray[3] = data[num++];
		result.seed = NetworkTools.SwapBytesIfLittleEndian(BitConverter.ToUInt32(uintConversionHelperArray, 0));
		result.nrOfPlayers = data[num++];
		result.nrOfAbilites = data[num++];
		result.currentLevel = data[num++];
		result.frameBufferSize = data[num++];
		result.isDemoMask = data[num++];
		ulongConversionHelperArray[0] = data[num++];
		ulongConversionHelperArray[1] = data[num++];
		ulongConversionHelperArray[2] = data[num++];
		ulongConversionHelperArray[3] = data[num++];
		ulongConversionHelperArray[4] = data[num++];
		ulongConversionHelperArray[5] = data[num++];
		ulongConversionHelperArray[6] = data[num++];
		ulongConversionHelperArray[7] = data[num++];
		result.p1_id = NetworkTools.SwapBytesIfLittleEndian(BitConverter.ToUInt64(ulongConversionHelperArray, 0));
		ulongConversionHelperArray[0] = data[num++];
		ulongConversionHelperArray[1] = data[num++];
		ulongConversionHelperArray[2] = data[num++];
		ulongConversionHelperArray[3] = data[num++];
		ulongConversionHelperArray[4] = data[num++];
		ulongConversionHelperArray[5] = data[num++];
		ulongConversionHelperArray[6] = data[num++];
		ulongConversionHelperArray[7] = data[num++];
		result.p2_id = NetworkTools.SwapBytesIfLittleEndian(BitConverter.ToUInt64(ulongConversionHelperArray, 0));
		ulongConversionHelperArray[0] = data[num++];
		ulongConversionHelperArray[1] = data[num++];
		ulongConversionHelperArray[2] = data[num++];
		ulongConversionHelperArray[3] = data[num++];
		ulongConversionHelperArray[4] = data[num++];
		ulongConversionHelperArray[5] = data[num++];
		ulongConversionHelperArray[6] = data[num++];
		ulongConversionHelperArray[7] = data[num++];
		result.p3_id = NetworkTools.SwapBytesIfLittleEndian(BitConverter.ToUInt64(ulongConversionHelperArray, 0));
		ulongConversionHelperArray[0] = data[num++];
		ulongConversionHelperArray[1] = data[num++];
		ulongConversionHelperArray[2] = data[num++];
		ulongConversionHelperArray[3] = data[num++];
		ulongConversionHelperArray[4] = data[num++];
		ulongConversionHelperArray[5] = data[num++];
		ulongConversionHelperArray[6] = data[num++];
		ulongConversionHelperArray[7] = data[num++];
		result.p4_id = NetworkTools.SwapBytesIfLittleEndian(BitConverter.ToUInt64(ulongConversionHelperArray, 0));
		result.p1_color = data[num++];
		result.p2_color = data[num++];
		result.p3_color = data[num++];
		result.p4_color = data[num++];
		result.p1_team = data[num++];
		result.p2_team = data[num++];
		result.p3_team = data[num++];
		result.p4_team = data[num++];
		result.p1_ability1 = data[num++];
		result.p1_ability2 = data[num++];
		result.p1_ability3 = data[num++];
		result.p2_ability1 = data[num++];
		result.p2_ability2 = data[num++];
		result.p2_ability3 = data[num++];
		result.p3_ability1 = data[num++];
		result.p3_ability2 = data[num++];
		result.p3_ability3 = data[num++];
		result.p4_ability1 = data[num++];
		result.p4_ability2 = data[num++];
		result.p4_ability3 = data[num++];
		return result;
	}

	// Token: 0x060006D7 RID: 1751 RVA: 0x000493CC File Offset: 0x000475CC
	public static void EncodeStartRequest(ref byte[] data, StartRequestPacket p)
	{
		int num = 0;
		p.seqNum = NetworkTools.SwapBytesIfLittleEndian(p.seqNum);
		byte[] bytes = BitConverter.GetBytes(p.seqNum);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		p.seed = NetworkTools.SwapBytesIfLittleEndian(p.seed);
		bytes = BitConverter.GetBytes(p.seed);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		data[num++] = p.nrOfPlayers;
		data[num++] = p.nrOfAbilites;
		data[num++] = p.currentLevel;
		data[num++] = p.frameBufferSize;
		data[num++] = p.isDemoMask;
		p.p1_id = NetworkTools.SwapBytesIfLittleEndian(p.p1_id);
		bytes = BitConverter.GetBytes(p.p1_id);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		data[num++] = bytes[4];
		data[num++] = bytes[5];
		data[num++] = bytes[6];
		data[num++] = bytes[7];
		p.p2_id = NetworkTools.SwapBytesIfLittleEndian(p.p2_id);
		bytes = BitConverter.GetBytes(p.p2_id);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		data[num++] = bytes[4];
		data[num++] = bytes[5];
		data[num++] = bytes[6];
		data[num++] = bytes[7];
		p.p3_id = NetworkTools.SwapBytesIfLittleEndian(p.p3_id);
		bytes = BitConverter.GetBytes(p.p3_id);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		data[num++] = bytes[4];
		data[num++] = bytes[5];
		data[num++] = bytes[6];
		data[num++] = bytes[7];
		p.p4_id = NetworkTools.SwapBytesIfLittleEndian(p.p4_id);
		bytes = BitConverter.GetBytes(p.p4_id);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		data[num++] = bytes[4];
		data[num++] = bytes[5];
		data[num++] = bytes[6];
		data[num++] = bytes[7];
		data[num++] = p.p1_color;
		data[num++] = p.p2_color;
		data[num++] = p.p3_color;
		data[num++] = p.p4_color;
		data[num++] = p.p1_team;
		data[num++] = p.p2_team;
		data[num++] = p.p3_team;
		data[num++] = p.p4_team;
		data[num++] = p.p1_ability1;
		data[num++] = p.p1_ability2;
		data[num++] = p.p1_ability3;
		data[num++] = p.p2_ability1;
		data[num++] = p.p2_ability2;
		data[num++] = p.p2_ability3;
		data[num++] = p.p3_ability1;
		data[num++] = p.p3_ability2;
		data[num++] = p.p3_ability3;
		data[num++] = p.p4_ability1;
		data[num++] = p.p4_ability2;
		data[num++] = p.p4_ability3;
	}

	// Token: 0x060006D8 RID: 1752 RVA: 0x00049790 File Offset: 0x00047990
	public static void EncodeUIAckOrPingForNetwork(ref byte[] data, uint seqNum, UIPingType pingType)
	{
		NetworkTools.EncodeAckForNetwork(ref data, new Ack
		{
			playerId = (byte)pingType,
			seqNumber = seqNum
		});
	}

	// Token: 0x060006D9 RID: 1753 RVA: 0x000497C0 File Offset: 0x000479C0
	public static void EncodeAckForNetwork(ref byte[] data, Ack ack)
	{
		int num = 0;
		data[num++] = ack.playerId;
		data[num++] = ack.level;
		byte[] bytes = BitConverter.GetBytes(NetworkTools.SwapBytesIfLittleEndian(ack.seqNumber));
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
	}

	// Token: 0x060006DA RID: 1754 RVA: 0x00049828 File Offset: 0x00047A28
	public static Ack ReadAck(byte[] data, ref byte[] uintConversionHelperArray)
	{
		Ack ack = default(Ack);
		ack.playerId = data[0];
		ack.level = data[1];
		int num = 2;
		uintConversionHelperArray[0] = data[num++];
		uintConversionHelperArray[1] = data[num++];
		uintConversionHelperArray[2] = data[num++];
		uintConversionHelperArray[3] = data[num++];
		ack.seqNumber = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		ack.seqNumber = NetworkTools.SwapBytesIfLittleEndian(ack.seqNumber);
		return ack;
	}

	// Token: 0x060006DB RID: 1755 RVA: 0x000498A4 File Offset: 0x00047AA4
	public static void EncodeCheckSum(ref byte[] data, uint seqNum, byte level, ulong cs, byte localPlayerId)
	{
		int num = 0;
		data[num] = localPlayerId;
		num++;
		data[num] = level;
		num++;
		seqNum = NetworkTools.SwapBytesIfLittleEndian(seqNum);
		byte[] bytes = BitConverter.GetBytes(seqNum);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		cs = NetworkTools.SwapBytesIfLittleEndian(cs);
		bytes = BitConverter.GetBytes(cs);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		data[num++] = bytes[4];
		data[num++] = bytes[5];
		data[num++] = bytes[6];
		data[num++] = bytes[7];
	}

	// Token: 0x060006DC RID: 1756 RVA: 0x00049968 File Offset: 0x00047B68
	public static ChecksumPacket ReadChecksum(ref byte[] data, ref byte[] ulongConversionHelperArray, ref byte[] uintConversionHelperArray)
	{
		int num = 1;
		ChecksumPacket checksumPacket;
		checksumPacket.level = data[num++];
		uintConversionHelperArray[0] = data[num++];
		uintConversionHelperArray[1] = data[num++];
		uintConversionHelperArray[2] = data[num++];
		uintConversionHelperArray[3] = data[num++];
		checksumPacket.seqNumber = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		checksumPacket.seqNumber = NetworkTools.SwapBytesIfLittleEndian(checksumPacket.seqNumber);
		ulongConversionHelperArray[0] = data[num++];
		ulongConversionHelperArray[1] = data[num++];
		ulongConversionHelperArray[2] = data[num++];
		ulongConversionHelperArray[3] = data[num++];
		ulongConversionHelperArray[4] = data[num++];
		ulongConversionHelperArray[5] = data[num++];
		ulongConversionHelperArray[6] = data[num++];
		ulongConversionHelperArray[7] = data[num++];
		checksumPacket.checkSum = BitConverter.ToUInt64(ulongConversionHelperArray, 0);
		checksumPacket.checkSum = NetworkTools.SwapBytesIfLittleEndian(checksumPacket.checkSum);
		return checksumPacket;
	}

	// Token: 0x060006DD RID: 1757 RVA: 0x00049A5C File Offset: 0x00047C5C
	public static void EncodeInputForNetwork(ref byte[] data, byte level, TimedInputPacket[] last32Inputs, bool includeWASD, byte localPlayerId, float timePassed)
	{
		int num = 0;
		data[num++] = localPlayerId;
		data[num++] = level;
		byte[] bytes = BitConverter.GetBytes(NetworkTools.SwapBytesIfLittleEndian(last32Inputs[0].input.seqNumber));
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		bytes = BitConverter.GetBytes(timePassed);
		if (BitConverter.IsLittleEndian)
		{
			data[num++] = bytes[3];
			data[num++] = bytes[2];
			data[num++] = bytes[1];
			data[num++] = bytes[0];
		}
		else
		{
			data[num++] = bytes[0];
			data[num++] = bytes[1];
			data[num++] = bytes[2];
			data[num++] = bytes[3];
		}
		data[num] = last32Inputs[num++].input.targetDelayBufferSize;
		for (int i = 0; i < 32; i++)
		{
			data[num++] = last32Inputs[i].input.joystickAngle;
		}
		uint num2 = 0U;
		uint num3 = 0U;
		uint num4 = 0U;
		uint num5 = 0U;
		uint num6 = 0U;
		uint num7 = 0U;
		for (int j = 0; j < 32; j++)
		{
			uint num8 = 1U << j;
			if (last32Inputs[j].input.jump)
			{
				num2 |= num8;
			}
			if (last32Inputs[j].input.ab1)
			{
				num3 |= num8;
			}
			if (last32Inputs[j].input.ab2)
			{
				num4 |= num8;
			}
			if (last32Inputs[j].input.ab3)
			{
				num5 |= num8;
			}
			if (last32Inputs[j].input.start)
			{
				num6 |= num8;
			}
			if (last32Inputs[j].input.select)
			{
				num7 |= num8;
			}
		}
		if (BitConverter.IsLittleEndian)
		{
			num2 = NetworkTools.SwapBytes(num2);
			num3 = NetworkTools.SwapBytes(num3);
			num4 = NetworkTools.SwapBytes(num4);
			num5 = NetworkTools.SwapBytes(num5);
			num6 = NetworkTools.SwapBytes(num6);
			num7 = NetworkTools.SwapBytes(num7);
		}
		bytes = BitConverter.GetBytes(num2);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		bytes = BitConverter.GetBytes(num3);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		bytes = BitConverter.GetBytes(num4);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		bytes = BitConverter.GetBytes(num5);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		bytes = BitConverter.GetBytes(num6);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		bytes = BitConverter.GetBytes(num7);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		if (!includeWASD)
		{
			return;
		}
		uint num9 = 0U;
		uint num10 = 0U;
		uint num11 = 0U;
		uint num12 = 0U;
		for (int k = 0; k < 32; k++)
		{
			uint num13 = 1U << k;
			if (last32Inputs[k].input.w)
			{
				num9 |= num13;
			}
			if (last32Inputs[k].input.a)
			{
				num10 |= num13;
			}
			if (last32Inputs[k].input.s)
			{
				num11 |= num13;
			}
			if (last32Inputs[k].input.d)
			{
				num12 |= num13;
			}
		}
		if (BitConverter.IsLittleEndian)
		{
			num9 = NetworkTools.SwapBytes(num9);
			num10 = NetworkTools.SwapBytes(num10);
			num11 = NetworkTools.SwapBytes(num11);
			num12 = NetworkTools.SwapBytes(num12);
		}
		bytes = BitConverter.GetBytes(num9);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		bytes = BitConverter.GetBytes(num10);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		bytes = BitConverter.GetBytes(num11);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
		bytes = BitConverter.GetBytes(num12);
		data[num++] = bytes[0];
		data[num++] = bytes[1];
		data[num++] = bytes[2];
		data[num++] = bytes[3];
	}

	// Token: 0x060006DE RID: 1758 RVA: 0x00049F44 File Offset: 0x00048144
	public static uint ReadInputPacketUpdateSeqNum(byte[] data, ref byte[] uintConversionHelperArray)
	{
		int num = 2;
		uintConversionHelperArray[0] = data[num++];
		uintConversionHelperArray[1] = data[num++];
		uintConversionHelperArray[2] = data[num++];
		uintConversionHelperArray[3] = data[num++];
		return NetworkTools.SwapBytesIfLittleEndian(BitConverter.ToUInt32(uintConversionHelperArray, 0));
	}

	// Token: 0x060006DF RID: 1759 RVA: 0x00049F8C File Offset: 0x0004818C
	public static byte ReadInputPacketUpdateLevel(byte[] data)
	{
		return data[1];
	}

	// Token: 0x060006E0 RID: 1760 RVA: 0x00049F94 File Offset: 0x00048194
	public static InputPacketUpdate ReadInputPacketUpdate(byte[] data, int size, ref byte[] uintConversionHelperArray)
	{
		InputPacketUpdate inputPacketUpdate = default(InputPacketUpdate);
		int num = 1;
		inputPacketUpdate.level = data[num++];
		uintConversionHelperArray[0] = data[num++];
		uintConversionHelperArray[1] = data[num++];
		uintConversionHelperArray[2] = data[num++];
		uintConversionHelperArray[3] = data[num++];
		inputPacketUpdate.seqNumber = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		if (BitConverter.IsLittleEndian)
		{
			uintConversionHelperArray[3] = data[num++];
			uintConversionHelperArray[2] = data[num++];
			uintConversionHelperArray[1] = data[num++];
			uintConversionHelperArray[0] = data[num++];
		}
		else
		{
			uintConversionHelperArray[0] = data[num++];
			uintConversionHelperArray[1] = data[num++];
			uintConversionHelperArray[2] = data[num++];
			uintConversionHelperArray[3] = data[num++];
		}
		inputPacketUpdate.timePassed = BitConverter.ToSingle(uintConversionHelperArray, 0);
		inputPacketUpdate.targetDelayBufferSize = data[num++];
		inputPacketUpdate.joystickAngle = new byte[32];
		for (int i = 0; i < 32; i++)
		{
			inputPacketUpdate.joystickAngle[i] = data[num++];
		}
		uintConversionHelperArray[0] = data[num++];
		uintConversionHelperArray[1] = data[num++];
		uintConversionHelperArray[2] = data[num++];
		uintConversionHelperArray[3] = data[num++];
		inputPacketUpdate.jump = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		uintConversionHelperArray[0] = data[num++];
		uintConversionHelperArray[1] = data[num++];
		uintConversionHelperArray[2] = data[num++];
		uintConversionHelperArray[3] = data[num++];
		inputPacketUpdate.ab1 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		uintConversionHelperArray[0] = data[num++];
		uintConversionHelperArray[1] = data[num++];
		uintConversionHelperArray[2] = data[num++];
		uintConversionHelperArray[3] = data[num++];
		inputPacketUpdate.ab2 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		uintConversionHelperArray[0] = data[num++];
		uintConversionHelperArray[1] = data[num++];
		uintConversionHelperArray[2] = data[num++];
		uintConversionHelperArray[3] = data[num++];
		inputPacketUpdate.ab3 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		uintConversionHelperArray[0] = data[num++];
		uintConversionHelperArray[1] = data[num++];
		uintConversionHelperArray[2] = data[num++];
		uintConversionHelperArray[3] = data[num++];
		inputPacketUpdate.start = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		uintConversionHelperArray[0] = data[num++];
		uintConversionHelperArray[1] = data[num++];
		uintConversionHelperArray[2] = data[num++];
		uintConversionHelperArray[3] = data[num++];
		inputPacketUpdate.select = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		if (BitConverter.IsLittleEndian)
		{
			inputPacketUpdate.ab1 = NetworkTools.SwapBytes(inputPacketUpdate.ab1);
			inputPacketUpdate.ab2 = NetworkTools.SwapBytes(inputPacketUpdate.ab2);
			inputPacketUpdate.ab3 = NetworkTools.SwapBytes(inputPacketUpdate.ab3);
			inputPacketUpdate.select = NetworkTools.SwapBytes(inputPacketUpdate.select);
			inputPacketUpdate.start = NetworkTools.SwapBytes(inputPacketUpdate.start);
			inputPacketUpdate.jump = NetworkTools.SwapBytes(inputPacketUpdate.jump);
			inputPacketUpdate.seqNumber = NetworkTools.SwapBytes(inputPacketUpdate.seqNumber);
		}
		if (size <= num + 1)
		{
			return inputPacketUpdate;
		}
		uintConversionHelperArray[0] = data[num++];
		uintConversionHelperArray[1] = data[num++];
		uintConversionHelperArray[2] = data[num++];
		uintConversionHelperArray[3] = data[num++];
		inputPacketUpdate.w = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		uintConversionHelperArray[0] = data[num++];
		uintConversionHelperArray[1] = data[num++];
		uintConversionHelperArray[2] = data[num++];
		uintConversionHelperArray[3] = data[num++];
		inputPacketUpdate.a = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		uintConversionHelperArray[0] = data[num++];
		uintConversionHelperArray[1] = data[num++];
		uintConversionHelperArray[2] = data[num++];
		uintConversionHelperArray[3] = data[num++];
		inputPacketUpdate.s = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		uintConversionHelperArray[0] = data[num++];
		uintConversionHelperArray[1] = data[num++];
		uintConversionHelperArray[2] = data[num++];
		uintConversionHelperArray[3] = data[num++];
		inputPacketUpdate.d = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		if (BitConverter.IsLittleEndian)
		{
			inputPacketUpdate.w = NetworkTools.SwapBytes(inputPacketUpdate.w);
			inputPacketUpdate.a = NetworkTools.SwapBytes(inputPacketUpdate.a);
			inputPacketUpdate.s = NetworkTools.SwapBytes(inputPacketUpdate.s);
			inputPacketUpdate.d = NetworkTools.SwapBytes(inputPacketUpdate.d);
		}
		return inputPacketUpdate;
	}

	// Token: 0x060006E1 RID: 1761 RVA: 0x0004A3CC File Offset: 0x000485CC
	public static Queue<InputPacketQuad> DeSerializeReplay(byte[] serializedReplay, out StartRequestPacket startParameters)
	{
		byte[] array = new byte[2];
		byte[] array2 = new byte[4];
		byte[] array3 = new byte[8];
		startParameters = NetworkTools.ReadStartRequest(serializedReplay, ref array2, ref array3, ref array);
		Queue<InputPacketQuad> queue = new Queue<InputPacketQuad>((serializedReplay.Length - 105) / 332);
		byte[] array4 = new byte[83];
		new TimedInputPacket[32];
		InputPacket[] array5 = new InputPacket[32];
		InputPacket[] array6 = new InputPacket[32];
		InputPacket[] array7 = new InputPacket[32];
		InputPacket[] array8 = new InputPacket[32];
		int i = 105;
		while (i < serializedReplay.Length)
		{
			Array.Copy(serializedReplay, i, array4, 0, array4.Length);
			InputPacketUpdate update = NetworkTools.ReadInputPacketUpdate(array4, array4.Length, ref array2);
			i += array4.Length;
			Array.Copy(serializedReplay, i, array4, 0, array4.Length);
			InputPacketUpdate update2 = NetworkTools.ReadInputPacketUpdate(array4, array4.Length, ref array2);
			i += array4.Length;
			Array.Copy(serializedReplay, i, array4, 0, array4.Length);
			InputPacketUpdate update3 = NetworkTools.ReadInputPacketUpdate(array4, array4.Length, ref array2);
			i += array4.Length;
			Array.Copy(serializedReplay, i, array4, 0, array4.Length);
			InputPacketUpdate update4 = NetworkTools.ReadInputPacketUpdate(array4, array4.Length, ref array2);
			i += array4.Length;
			NetworkTools.ReadInputPackets(update, ref array5);
			NetworkTools.ReadInputPackets(update2, ref array6);
			NetworkTools.ReadInputPackets(update3, ref array7);
			NetworkTools.ReadInputPackets(update4, ref array8);
			for (int j = 0; j < 32; j++)
			{
				InputPacketQuad item = new InputPacketQuad
				{
					p1 = array5[j],
					p2 = array6[j],
					p3 = array7[j],
					p4 = array8[j]
				};
				queue.Enqueue(item);
			}
		}
		return queue;
	}

	// Token: 0x060006E2 RID: 1762 RVA: 0x0004A57C File Offset: 0x0004877C
	public static byte[] SerializeReplay(List<InputPacketQuad> replay, byte[] startRequestEncoded)
	{
		int num = 32 - replay.Count % 32;
		uint seqNumber = replay[replay.Count - 1].p1.seqNumber;
		for (int i = 0; i < num; i++)
		{
			replay.Add(new InputPacketQuad
			{
				p1 = new InputPacket
				{
					seqNumber = seqNumber
				},
				p2 = new InputPacket
				{
					seqNumber = seqNumber
				},
				p3 = new InputPacket
				{
					seqNumber = seqNumber
				},
				p4 = new InputPacket
				{
					seqNumber = seqNumber
				}
			});
		}
		byte[] array = new byte[332 * replay.Count / 32 + 105];
		Array.Copy(startRequestEncoded, array, 105);
		int num2 = 105;
		byte[] array2 = new byte[83];
		TimedInputPacket[] array3 = new TimedInputPacket[32];
		for (int j = 0; j < replay.Count; j += 32)
		{
			for (int k = 0; k < 32; k++)
			{
				array3[k].input = replay[j + k].p1;
			}
			NetworkTools.EncodeInputForNetwork(ref array2, 0, array3, true, 1, 0f);
			array2.CopyTo(array, num2);
			num2 += 83;
			for (int l = 0; l < 32; l++)
			{
				array3[l].input = replay[j + l].p2;
			}
			NetworkTools.EncodeInputForNetwork(ref array2, 0, array3, true, 2, 0f);
			array2.CopyTo(array, num2);
			num2 += 83;
			for (int m = 0; m < 32; m++)
			{
				array3[m].input = replay[j + m].p3;
			}
			NetworkTools.EncodeInputForNetwork(ref array2, 0, array3, true, 3, 0f);
			array2.CopyTo(array, num2);
			num2 += 83;
			for (int n = 0; n < 32; n++)
			{
				array3[n].input = replay[j + n].p4;
			}
			NetworkTools.EncodeInputForNetwork(ref array2, 0, array3, true, 4, 0f);
			array2.CopyTo(array, num2);
			num2 += 83;
		}
		return array;
	}

	// Token: 0x060006E3 RID: 1763 RVA: 0x0004A7C0 File Offset: 0x000489C0
	private static int read32InputPacketsForPlayer1(List<InputPacketQuad> replayToFill, InputPacketQuad current, byte[] data, int index, ref byte[] uintConversionHelperArray)
	{
		byte b = data[index++];
		int num = replayToFill.Count - 32;
		byte b2 = 0;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num2 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int i = 0; i < 32; i++)
			{
				InputPacketQuad value = replayToFill[num + i];
				value.p1.jump = ((1U << i & num2) > 0U);
				replayToFill[num + i] = value;
			}
		}
		b2 = 1;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num3 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int j = 0; j < 32; j++)
			{
				InputPacketQuad value2 = replayToFill[num + j];
				value2.p1.ab1 = ((1U << j & num3) > 0U);
				replayToFill[num + j] = value2;
			}
		}
		b2 = 2;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num4 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int k = 0; k < 32; k++)
			{
				InputPacketQuad value3 = replayToFill[num + k];
				value3.p1.ab2 = ((1U << k & num4) > 0U);
				replayToFill[num + k] = value3;
			}
		}
		b2 = 3;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num5 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int l = 0; l < 32; l++)
			{
				InputPacketQuad value4 = replayToFill[num + l];
				value4.p1.ab3 = ((1U << l & num5) > 0U);
				replayToFill[num + l] = value4;
			}
		}
		b2 = 4;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num6 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int m = 0; m < 32; m++)
			{
				InputPacketQuad value5 = replayToFill[num + m];
				value5.p1.w = ((1U << m & num6) > 0U);
				replayToFill[num + m] = value5;
			}
		}
		b2 = 5;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num7 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int n = 0; n < 32; n++)
			{
				InputPacketQuad value6 = replayToFill[num + n];
				value6.p1.a = ((1U << n & num7) > 0U);
				replayToFill[num + n] = value6;
			}
		}
		b2 = 6;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num8 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int num9 = 0; num9 < 32; num9++)
			{
				InputPacketQuad value7 = replayToFill[num + num9];
				value7.p1.s = ((1U << num9 & num8) > 0U);
				replayToFill[num + num9] = value7;
			}
		}
		b2 = 7;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num10 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int num11 = 0; num11 < 32; num11++)
			{
				InputPacketQuad value8 = replayToFill[num + num11];
				value8.p1.d = ((1U << num11 & num10) > 0U);
				replayToFill[num + num11] = value8;
			}
		}
		uintConversionHelperArray[0] = data[index++];
		uintConversionHelperArray[1] = data[index++];
		uintConversionHelperArray[2] = data[index++];
		uintConversionHelperArray[3] = data[index++];
		uint num12 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		byte joystickAngle = current.p1.joystickAngle;
		for (int num13 = 0; num13 < 32; num13++)
		{
			uint num14 = 1U << num13;
			if ((num12 & num14) != 0U)
			{
				InputPacketQuad inputPacketQuad = replayToFill[num + num13];
				inputPacketQuad.p1.joystickAngle = data[index++];
				joystickAngle = inputPacketQuad.p1.joystickAngle;
				replayToFill[num + num13] = inputPacketQuad;
			}
			else
			{
				InputPacketQuad value9 = replayToFill[num + num13];
				value9.p1.joystickAngle = joystickAngle;
				replayToFill[num + num13] = value9;
			}
		}
		return index;
	}

	// Token: 0x060006E4 RID: 1764 RVA: 0x0004AD30 File Offset: 0x00048F30
	private static int read32InputPacketsForPlayer2(List<InputPacketQuad> replayToFill, InputPacketQuad current, byte[] data, int index, ref byte[] uintConversionHelperArray)
	{
		byte b = data[index++];
		int num = replayToFill.Count - 32;
		byte b2 = 0;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num2 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int i = 0; i < 32; i++)
			{
				InputPacketQuad value = replayToFill[num + i];
				value.p2.jump = ((1U << i & num2) > 0U);
				replayToFill[num + i] = value;
			}
		}
		b2 = 1;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num3 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int j = 0; j < 32; j++)
			{
				InputPacketQuad value2 = replayToFill[num + j];
				value2.p2.ab1 = ((1U << j & num3) > 0U);
				replayToFill[num + j] = value2;
			}
		}
		b2 = 2;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num4 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int k = 0; k < 32; k++)
			{
				InputPacketQuad value3 = replayToFill[num + k];
				value3.p2.ab2 = ((1U << k & num4) > 0U);
				replayToFill[num + k] = value3;
			}
		}
		b2 = 3;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num5 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int l = 0; l < 32; l++)
			{
				InputPacketQuad value4 = replayToFill[num + l];
				value4.p2.ab3 = ((1U << l & num5) > 0U);
				replayToFill[num + l] = value4;
			}
		}
		b2 = 4;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num6 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int m = 0; m < 32; m++)
			{
				InputPacketQuad value5 = replayToFill[num + m];
				value5.p2.w = ((1U << m & num6) > 0U);
				replayToFill[num + m] = value5;
			}
		}
		b2 = 5;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num7 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int n = 0; n < 32; n++)
			{
				InputPacketQuad value6 = replayToFill[num + n];
				value6.p2.a = ((1U << n & num7) > 0U);
				replayToFill[num + n] = value6;
			}
		}
		b2 = 6;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num8 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int num9 = 0; num9 < 32; num9++)
			{
				InputPacketQuad value7 = replayToFill[num + num9];
				value7.p2.s = ((1U << num9 & num8) > 0U);
				replayToFill[num + num9] = value7;
			}
		}
		b2 = 7;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num10 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int num11 = 0; num11 < 32; num11++)
			{
				InputPacketQuad value8 = replayToFill[num + num11];
				value8.p2.d = ((1U << num11 & num10) > 0U);
				replayToFill[num + num11] = value8;
			}
		}
		uintConversionHelperArray[0] = data[index++];
		uintConversionHelperArray[1] = data[index++];
		uintConversionHelperArray[2] = data[index++];
		uintConversionHelperArray[3] = data[index++];
		uint num12 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		byte joystickAngle = current.p2.joystickAngle;
		for (int num13 = 0; num13 < 32; num13++)
		{
			uint num14 = 1U << num13;
			if ((num12 & num14) != 0U)
			{
				InputPacketQuad inputPacketQuad = replayToFill[num + num13];
				inputPacketQuad.p2.joystickAngle = data[index++];
				joystickAngle = inputPacketQuad.p2.joystickAngle;
				replayToFill[num + num13] = inputPacketQuad;
			}
			else
			{
				InputPacketQuad value9 = replayToFill[num + num13];
				value9.p2.joystickAngle = joystickAngle;
				replayToFill[num + num13] = value9;
			}
		}
		return index;
	}

	// Token: 0x060006E5 RID: 1765 RVA: 0x0004B2A0 File Offset: 0x000494A0
	private static int read32InputPacketsForPlayer3(List<InputPacketQuad> replayToFill, InputPacketQuad current, byte[] data, int index, ref byte[] uintConversionHelperArray)
	{
		byte b = data[index++];
		int num = replayToFill.Count - 32;
		byte b2 = 0;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num2 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int i = 0; i < 32; i++)
			{
				InputPacketQuad value = replayToFill[num + i];
				value.p3.jump = ((1U << i & num2) > 0U);
				replayToFill[num + i] = value;
			}
		}
		b2 = 1;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num3 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int j = 0; j < 32; j++)
			{
				InputPacketQuad value2 = replayToFill[num + j];
				value2.p3.ab1 = ((1U << j & num3) > 0U);
				replayToFill[num + j] = value2;
			}
		}
		b2 = 2;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num4 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int k = 0; k < 32; k++)
			{
				InputPacketQuad value3 = replayToFill[num + k];
				value3.p3.ab2 = ((1U << k & num4) > 0U);
				replayToFill[num + k] = value3;
			}
		}
		b2 = 3;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num5 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int l = 0; l < 32; l++)
			{
				InputPacketQuad value4 = replayToFill[num + l];
				value4.p3.ab3 = ((1U << l & num5) > 0U);
				replayToFill[num + l] = value4;
			}
		}
		b2 = 4;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num6 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int m = 0; m < 32; m++)
			{
				InputPacketQuad value5 = replayToFill[num + m];
				value5.p3.w = ((1U << m & num6) > 0U);
				replayToFill[num + m] = value5;
			}
		}
		b2 = 5;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num7 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int n = 0; n < 32; n++)
			{
				InputPacketQuad value6 = replayToFill[num + n];
				value6.p3.a = ((1U << n & num7) > 0U);
				replayToFill[num + n] = value6;
			}
		}
		b2 = 6;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num8 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int num9 = 0; num9 < 32; num9++)
			{
				InputPacketQuad value7 = replayToFill[num + num9];
				value7.p3.s = ((1U << num9 & num8) > 0U);
				replayToFill[num + num9] = value7;
			}
		}
		b2 = 7;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num10 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int num11 = 0; num11 < 32; num11++)
			{
				InputPacketQuad value8 = replayToFill[num + num11];
				value8.p3.d = ((1U << num11 & num10) > 0U);
				replayToFill[num + num11] = value8;
			}
		}
		uintConversionHelperArray[0] = data[index++];
		uintConversionHelperArray[1] = data[index++];
		uintConversionHelperArray[2] = data[index++];
		uintConversionHelperArray[3] = data[index++];
		uint num12 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		byte joystickAngle = current.p3.joystickAngle;
		for (int num13 = 0; num13 < 32; num13++)
		{
			uint num14 = 1U << num13;
			if ((num12 & num14) != 0U)
			{
				InputPacketQuad inputPacketQuad = replayToFill[num + num13];
				inputPacketQuad.p3.joystickAngle = data[index++];
				joystickAngle = inputPacketQuad.p3.joystickAngle;
				replayToFill[num + num13] = inputPacketQuad;
			}
			else
			{
				InputPacketQuad value9 = replayToFill[num + num13];
				value9.p3.joystickAngle = joystickAngle;
				replayToFill[num + num13] = value9;
			}
		}
		return index;
	}

	// Token: 0x060006E6 RID: 1766 RVA: 0x0004B810 File Offset: 0x00049A10
	private static int read32InputPacketsForPlayer4(List<InputPacketQuad> replayToFill, InputPacketQuad current, byte[] data, int index, ref byte[] uintConversionHelperArray)
	{
		byte b = data[index++];
		int num = replayToFill.Count - 32;
		byte b2 = 0;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num2 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int i = 0; i < 32; i++)
			{
				InputPacketQuad value = replayToFill[num + i];
				value.p4.jump = ((1U << i & num2) > 0U);
				replayToFill[num + i] = value;
			}
		}
		b2 = 1;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num3 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int j = 0; j < 32; j++)
			{
				InputPacketQuad value2 = replayToFill[num + j];
				value2.p4.ab1 = ((1U << j & num3) > 0U);
				replayToFill[num + j] = value2;
			}
		}
		b2 = 2;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num4 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int k = 0; k < 32; k++)
			{
				InputPacketQuad value3 = replayToFill[num + k];
				value3.p4.ab2 = ((1U << k & num4) > 0U);
				replayToFill[num + k] = value3;
			}
		}
		b2 = 3;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num5 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int l = 0; l < 32; l++)
			{
				InputPacketQuad value4 = replayToFill[num + l];
				value4.p4.ab3 = ((1U << l & num5) > 0U);
				replayToFill[num + l] = value4;
			}
		}
		b2 = 4;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num6 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int m = 0; m < 32; m++)
			{
				InputPacketQuad value5 = replayToFill[num + m];
				value5.p4.w = ((1U << m & num6) > 0U);
				replayToFill[num + m] = value5;
			}
		}
		b2 = 5;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num7 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int n = 0; n < 32; n++)
			{
				InputPacketQuad value6 = replayToFill[num + n];
				value6.p4.a = ((1U << n & num7) > 0U);
				replayToFill[num + n] = value6;
			}
		}
		b2 = 6;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num8 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int num9 = 0; num9 < 32; num9++)
			{
				InputPacketQuad value7 = replayToFill[num + num9];
				value7.p4.s = ((1U << num9 & num8) > 0U);
				replayToFill[num + num9] = value7;
			}
		}
		b2 = 7;
		if ((1 << (int)b2 & (int)b) != 0)
		{
			uintConversionHelperArray[0] = data[index++];
			uintConversionHelperArray[1] = data[index++];
			uintConversionHelperArray[2] = data[index++];
			uintConversionHelperArray[3] = data[index++];
			uint num10 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
			for (int num11 = 0; num11 < 32; num11++)
			{
				InputPacketQuad value8 = replayToFill[num + num11];
				value8.p4.d = ((1U << num11 & num10) > 0U);
				replayToFill[num + num11] = value8;
			}
		}
		uintConversionHelperArray[0] = data[index++];
		uintConversionHelperArray[1] = data[index++];
		uintConversionHelperArray[2] = data[index++];
		uintConversionHelperArray[3] = data[index++];
		uint num12 = BitConverter.ToUInt32(uintConversionHelperArray, 0);
		byte joystickAngle = current.p4.joystickAngle;
		for (int num13 = 0; num13 < 32; num13++)
		{
			uint num14 = 1U << num13;
			if ((num12 & num14) != 0U)
			{
				InputPacketQuad inputPacketQuad = replayToFill[num + num13];
				inputPacketQuad.p4.joystickAngle = data[index++];
				joystickAngle = inputPacketQuad.p4.joystickAngle;
				replayToFill[num + num13] = inputPacketQuad;
			}
			else
			{
				InputPacketQuad value9 = replayToFill[num + num13];
				value9.p4.joystickAngle = joystickAngle;
				replayToFill[num + num13] = value9;
			}
		}
		return index;
	}

	// Token: 0x060006E7 RID: 1767 RVA: 0x0004BD80 File Offset: 0x00049F80
	private static void serialize32InputPacketsForPlayer1(List<InputPacketQuad> replay, InputPacketQuad current, List<byte> compressedReplay, int replayIndex)
	{
		byte b = 0;
		for (int i = 0; i < 32; i++)
		{
			if (replay[i + replayIndex].p1.jump != current.p1.jump)
			{
				b |= 1;
			}
			if (replay[i + replayIndex].p1.ab1 != current.p1.ab1)
			{
				b |= 2;
			}
			if (replay[i + replayIndex].p1.ab2 != current.p1.ab2)
			{
				b |= 4;
			}
			if (replay[i + replayIndex].p1.ab3 != current.p1.ab3)
			{
				b |= 8;
			}
			if (replay[i + replayIndex].p1.w != current.p1.w)
			{
				b |= 16;
			}
			if (replay[i + replayIndex].p1.a != current.p1.a)
			{
				b |= 32;
			}
			if (replay[i + replayIndex].p1.s != current.p1.s)
			{
				b |= 64;
			}
			if (replay[i + replayIndex].p1.d != current.p1.d)
			{
				b |= 128;
			}
		}
		compressedReplay.Add(b);
		uint num = 1U;
		byte[] bytes;
		if (((uint)b & num) != 0U)
		{
			uint num2 = 0U;
			for (int j = 0; j < 32; j++)
			{
				uint num3 = 1U << j;
				if (replay[j + replayIndex].p1.jump)
				{
					num2 |= num3;
				}
			}
			bytes = BitConverter.GetBytes(num2);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 2U;
		if (((uint)b & num) != 0U)
		{
			uint num4 = 0U;
			for (int k = 0; k < 32; k++)
			{
				uint num5 = 1U << k;
				if (replay[k + replayIndex].p1.ab1)
				{
					num4 |= num5;
				}
			}
			bytes = BitConverter.GetBytes(num4);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 4U;
		if (((uint)b & num) != 0U)
		{
			uint num6 = 0U;
			for (int l = 0; l < 32; l++)
			{
				uint num7 = 1U << l;
				if (replay[l + replayIndex].p1.ab2)
				{
					num6 |= num7;
				}
			}
			bytes = BitConverter.GetBytes(num6);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 8U;
		if (((uint)b & num) != 0U)
		{
			uint num8 = 0U;
			for (int m = 0; m < 32; m++)
			{
				uint num9 = 1U << m;
				if (replay[m + replayIndex].p1.ab3)
				{
					num8 |= num9;
				}
			}
			bytes = BitConverter.GetBytes(num8);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 16U;
		if (((uint)b & num) != 0U)
		{
			uint num10 = 0U;
			for (int n = 0; n < 32; n++)
			{
				uint num11 = 1U << n;
				if (replay[n + replayIndex].p1.w)
				{
					num10 |= num11;
				}
			}
			bytes = BitConverter.GetBytes(num10);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 32U;
		if (((uint)b & num) != 0U)
		{
			uint num12 = 0U;
			for (int num13 = 0; num13 < 32; num13++)
			{
				uint num14 = 1U << num13;
				if (replay[num13 + replayIndex].p1.a)
				{
					num12 |= num14;
				}
			}
			bytes = BitConverter.GetBytes(num12);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 64U;
		if (((uint)b & num) != 0U)
		{
			uint num15 = 0U;
			for (int num16 = 0; num16 < 32; num16++)
			{
				uint num17 = 1U << num16;
				if (replay[num16 + replayIndex].p1.s)
				{
					num15 |= num17;
				}
			}
			bytes = BitConverter.GetBytes(num15);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 128U;
		if (((uint)b & num) != 0U)
		{
			uint num18 = 0U;
			for (int num19 = 0; num19 < 32; num19++)
			{
				uint num20 = 1U << num19;
				if (replay[num19 + replayIndex].p1.d)
				{
					num18 |= num20;
				}
			}
			bytes = BitConverter.GetBytes(num18);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		uint num21 = 0U;
		byte joystickAngle = current.p1.joystickAngle;
		for (int num22 = 0; num22 < 32; num22++)
		{
			if (replay[num22 + replayIndex].p1.joystickAngle != joystickAngle)
			{
				uint num23 = 1U << num22;
				num21 |= num23;
				joystickAngle = replay[num22 + replayIndex].p1.joystickAngle;
			}
		}
		bytes = BitConverter.GetBytes(num21);
		compressedReplay.Add(bytes[0]);
		compressedReplay.Add(bytes[1]);
		compressedReplay.Add(bytes[2]);
		compressedReplay.Add(bytes[3]);
		joystickAngle = current.p1.joystickAngle;
		for (int num24 = 0; num24 < 32; num24++)
		{
			if (replay[num24 + replayIndex].p1.joystickAngle != joystickAngle)
			{
				joystickAngle = replay[num24 + replayIndex].p1.joystickAngle;
				compressedReplay.Add(replay[num24 + replayIndex].p1.joystickAngle);
			}
		}
	}

	// Token: 0x060006E8 RID: 1768 RVA: 0x0004C340 File Offset: 0x0004A540
	private static void serialize32InputPacketsForPlayer2(List<InputPacketQuad> replay, InputPacketQuad current, List<byte> compressedReplay, int replayIndex)
	{
		byte b = 0;
		for (int i = 0; i < 32; i++)
		{
			if (replay[i + replayIndex].p2.jump != current.p2.jump)
			{
				b |= 1;
			}
			if (replay[i + replayIndex].p2.ab1 != current.p2.ab1)
			{
				b |= 2;
			}
			if (replay[i + replayIndex].p2.ab2 != current.p2.ab2)
			{
				b |= 4;
			}
			if (replay[i + replayIndex].p2.ab3 != current.p2.ab3)
			{
				b |= 8;
			}
			if (replay[i + replayIndex].p2.w != current.p2.w)
			{
				b |= 16;
			}
			if (replay[i + replayIndex].p2.a != current.p2.a)
			{
				b |= 32;
			}
			if (replay[i + replayIndex].p2.s != current.p2.s)
			{
				b |= 64;
			}
			if (replay[i + replayIndex].p2.d != current.p2.d)
			{
				b |= 128;
			}
		}
		compressedReplay.Add(b);
		uint num = 1U;
		byte[] bytes;
		if (((uint)b & num) != 0U)
		{
			uint num2 = 0U;
			for (int j = 0; j < 32; j++)
			{
				uint num3 = 1U << j;
				if (replay[j + replayIndex].p2.jump)
				{
					num2 |= num3;
				}
			}
			bytes = BitConverter.GetBytes(num2);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 2U;
		if (((uint)b & num) != 0U)
		{
			uint num4 = 0U;
			for (int k = 0; k < 32; k++)
			{
				uint num5 = 1U << k;
				if (replay[k + replayIndex].p2.ab1)
				{
					num4 |= num5;
				}
			}
			bytes = BitConverter.GetBytes(num4);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 4U;
		if (((uint)b & num) != 0U)
		{
			uint num6 = 0U;
			for (int l = 0; l < 32; l++)
			{
				uint num7 = 1U << l;
				if (replay[l + replayIndex].p2.ab2)
				{
					num6 |= num7;
				}
			}
			bytes = BitConverter.GetBytes(num6);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 8U;
		if (((uint)b & num) != 0U)
		{
			uint num8 = 0U;
			for (int m = 0; m < 32; m++)
			{
				uint num9 = 1U << m;
				if (replay[m + replayIndex].p2.ab3)
				{
					num8 |= num9;
				}
			}
			bytes = BitConverter.GetBytes(num8);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 16U;
		if (((uint)b & num) != 0U)
		{
			uint num10 = 0U;
			for (int n = 0; n < 32; n++)
			{
				uint num11 = 1U << n;
				if (replay[n + replayIndex].p2.w)
				{
					num10 |= num11;
				}
			}
			bytes = BitConverter.GetBytes(num10);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 32U;
		if (((uint)b & num) != 0U)
		{
			uint num12 = 0U;
			for (int num13 = 0; num13 < 32; num13++)
			{
				uint num14 = 1U << num13;
				if (replay[num13 + replayIndex].p2.a)
				{
					num12 |= num14;
				}
			}
			bytes = BitConverter.GetBytes(num12);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 64U;
		if (((uint)b & num) != 0U)
		{
			uint num15 = 0U;
			for (int num16 = 0; num16 < 32; num16++)
			{
				uint num17 = 1U << num16;
				if (replay[num16 + replayIndex].p2.s)
				{
					num15 |= num17;
				}
			}
			bytes = BitConverter.GetBytes(num15);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 128U;
		if (((uint)b & num) != 0U)
		{
			uint num18 = 0U;
			for (int num19 = 0; num19 < 32; num19++)
			{
				uint num20 = 1U << num19;
				if (replay[num19 + replayIndex].p2.d)
				{
					num18 |= num20;
				}
			}
			bytes = BitConverter.GetBytes(num18);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		uint num21 = 0U;
		byte joystickAngle = current.p2.joystickAngle;
		for (int num22 = 0; num22 < 32; num22++)
		{
			if (replay[num22 + replayIndex].p2.joystickAngle != joystickAngle)
			{
				uint num23 = 1U << num22;
				num21 |= num23;
				joystickAngle = replay[num22 + replayIndex].p2.joystickAngle;
			}
		}
		bytes = BitConverter.GetBytes(num21);
		compressedReplay.Add(bytes[0]);
		compressedReplay.Add(bytes[1]);
		compressedReplay.Add(bytes[2]);
		compressedReplay.Add(bytes[3]);
		joystickAngle = current.p2.joystickAngle;
		for (int num24 = 0; num24 < 32; num24++)
		{
			if (replay[num24 + replayIndex].p2.joystickAngle != joystickAngle)
			{
				joystickAngle = replay[num24 + replayIndex].p2.joystickAngle;
				compressedReplay.Add(replay[num24 + replayIndex].p2.joystickAngle);
			}
		}
	}

	// Token: 0x060006E9 RID: 1769 RVA: 0x0004C900 File Offset: 0x0004AB00
	private static void serialize32InputPacketsForPlayer3(List<InputPacketQuad> replay, InputPacketQuad current, List<byte> compressedReplay, int replayIndex)
	{
		byte b = 0;
		for (int i = 0; i < 32; i++)
		{
			if (replay[i + replayIndex].p3.jump != current.p3.jump)
			{
				b |= 1;
			}
			if (replay[i + replayIndex].p3.ab1 != current.p3.ab1)
			{
				b |= 2;
			}
			if (replay[i + replayIndex].p3.ab2 != current.p3.ab2)
			{
				b |= 4;
			}
			if (replay[i + replayIndex].p3.ab3 != current.p3.ab3)
			{
				b |= 8;
			}
			if (replay[i + replayIndex].p3.w != current.p3.w)
			{
				b |= 16;
			}
			if (replay[i + replayIndex].p3.a != current.p3.a)
			{
				b |= 32;
			}
			if (replay[i + replayIndex].p3.s != current.p3.s)
			{
				b |= 64;
			}
			if (replay[i + replayIndex].p3.d != current.p3.d)
			{
				b |= 128;
			}
		}
		compressedReplay.Add(b);
		uint num = 1U;
		byte[] bytes;
		if (((uint)b & num) != 0U)
		{
			uint num2 = 0U;
			for (int j = 0; j < 32; j++)
			{
				uint num3 = 1U << j;
				if (replay[j + replayIndex].p3.jump)
				{
					num2 |= num3;
				}
			}
			bytes = BitConverter.GetBytes(num2);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 2U;
		if (((uint)b & num) != 0U)
		{
			uint num4 = 0U;
			for (int k = 0; k < 32; k++)
			{
				uint num5 = 1U << k;
				if (replay[k + replayIndex].p3.ab1)
				{
					num4 |= num5;
				}
			}
			bytes = BitConverter.GetBytes(num4);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 4U;
		if (((uint)b & num) != 0U)
		{
			uint num6 = 0U;
			for (int l = 0; l < 32; l++)
			{
				uint num7 = 1U << l;
				if (replay[l + replayIndex].p3.ab2)
				{
					num6 |= num7;
				}
			}
			bytes = BitConverter.GetBytes(num6);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 8U;
		if (((uint)b & num) != 0U)
		{
			uint num8 = 0U;
			for (int m = 0; m < 32; m++)
			{
				uint num9 = 1U << m;
				if (replay[m + replayIndex].p3.ab3)
				{
					num8 |= num9;
				}
			}
			bytes = BitConverter.GetBytes(num8);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 16U;
		if (((uint)b & num) != 0U)
		{
			uint num10 = 0U;
			for (int n = 0; n < 32; n++)
			{
				uint num11 = 1U << n;
				if (replay[n + replayIndex].p3.w)
				{
					num10 |= num11;
				}
			}
			bytes = BitConverter.GetBytes(num10);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 32U;
		if (((uint)b & num) != 0U)
		{
			uint num12 = 0U;
			for (int num13 = 0; num13 < 32; num13++)
			{
				uint num14 = 1U << num13;
				if (replay[num13 + replayIndex].p3.a)
				{
					num12 |= num14;
				}
			}
			bytes = BitConverter.GetBytes(num12);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 64U;
		if (((uint)b & num) != 0U)
		{
			uint num15 = 0U;
			for (int num16 = 0; num16 < 32; num16++)
			{
				uint num17 = 1U << num16;
				if (replay[num16 + replayIndex].p3.s)
				{
					num15 |= num17;
				}
			}
			bytes = BitConverter.GetBytes(num15);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 128U;
		if (((uint)b & num) != 0U)
		{
			uint num18 = 0U;
			for (int num19 = 0; num19 < 32; num19++)
			{
				uint num20 = 1U << num19;
				if (replay[num19 + replayIndex].p3.d)
				{
					num18 |= num20;
				}
			}
			bytes = BitConverter.GetBytes(num18);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		uint num21 = 0U;
		byte joystickAngle = current.p3.joystickAngle;
		for (int num22 = 0; num22 < 32; num22++)
		{
			if (replay[num22 + replayIndex].p3.joystickAngle != joystickAngle)
			{
				uint num23 = 1U << num22;
				num21 |= num23;
				joystickAngle = replay[num22 + replayIndex].p3.joystickAngle;
			}
		}
		bytes = BitConverter.GetBytes(num21);
		compressedReplay.Add(bytes[0]);
		compressedReplay.Add(bytes[1]);
		compressedReplay.Add(bytes[2]);
		compressedReplay.Add(bytes[3]);
		joystickAngle = current.p3.joystickAngle;
		for (int num24 = 0; num24 < 32; num24++)
		{
			if (replay[num24 + replayIndex].p3.joystickAngle != joystickAngle)
			{
				joystickAngle = replay[num24 + replayIndex].p3.joystickAngle;
				compressedReplay.Add(replay[num24 + replayIndex].p3.joystickAngle);
			}
		}
	}

	// Token: 0x060006EA RID: 1770 RVA: 0x0004CEC0 File Offset: 0x0004B0C0
	private static void serialize32InputPacketsForPlayer4(List<InputPacketQuad> replay, InputPacketQuad current, List<byte> compressedReplay, int replayIndex)
	{
		byte b = 0;
		for (int i = 0; i < 32; i++)
		{
			if (replay[i + replayIndex].p4.jump != current.p4.jump)
			{
				b |= 1;
			}
			if (replay[i + replayIndex].p4.ab1 != current.p4.ab1)
			{
				b |= 2;
			}
			if (replay[i + replayIndex].p4.ab2 != current.p4.ab2)
			{
				b |= 4;
			}
			if (replay[i + replayIndex].p4.ab3 != current.p4.ab3)
			{
				b |= 8;
			}
			if (replay[i + replayIndex].p4.w != current.p4.w)
			{
				b |= 16;
			}
			if (replay[i + replayIndex].p4.a != current.p4.a)
			{
				b |= 32;
			}
			if (replay[i + replayIndex].p4.s != current.p4.s)
			{
				b |= 64;
			}
			if (replay[i + replayIndex].p4.d != current.p4.d)
			{
				b |= 128;
			}
		}
		compressedReplay.Add(b);
		uint num = 1U;
		byte[] bytes;
		if (((uint)b & num) != 0U)
		{
			uint num2 = 0U;
			for (int j = 0; j < 32; j++)
			{
				uint num3 = 1U << j;
				if (replay[j + replayIndex].p4.jump)
				{
					num2 |= num3;
				}
			}
			bytes = BitConverter.GetBytes(num2);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 2U;
		if (((uint)b & num) != 0U)
		{
			uint num4 = 0U;
			for (int k = 0; k < 32; k++)
			{
				uint num5 = 1U << k;
				if (replay[k + replayIndex].p4.ab1)
				{
					num4 |= num5;
				}
			}
			bytes = BitConverter.GetBytes(num4);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 4U;
		if (((uint)b & num) != 0U)
		{
			uint num6 = 0U;
			for (int l = 0; l < 32; l++)
			{
				uint num7 = 1U << l;
				if (replay[l + replayIndex].p4.ab2)
				{
					num6 |= num7;
				}
			}
			bytes = BitConverter.GetBytes(num6);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 8U;
		if (((uint)b & num) != 0U)
		{
			uint num8 = 0U;
			for (int m = 0; m < 32; m++)
			{
				uint num9 = 1U << m;
				if (replay[m + replayIndex].p4.ab3)
				{
					num8 |= num9;
				}
			}
			bytes = BitConverter.GetBytes(num8);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 16U;
		if (((uint)b & num) != 0U)
		{
			uint num10 = 0U;
			for (int n = 0; n < 32; n++)
			{
				uint num11 = 1U << n;
				if (replay[n + replayIndex].p4.w)
				{
					num10 |= num11;
				}
			}
			bytes = BitConverter.GetBytes(num10);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 32U;
		if (((uint)b & num) != 0U)
		{
			uint num12 = 0U;
			for (int num13 = 0; num13 < 32; num13++)
			{
				uint num14 = 1U << num13;
				if (replay[num13 + replayIndex].p4.a)
				{
					num12 |= num14;
				}
			}
			bytes = BitConverter.GetBytes(num12);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 64U;
		if (((uint)b & num) != 0U)
		{
			uint num15 = 0U;
			for (int num16 = 0; num16 < 32; num16++)
			{
				uint num17 = 1U << num16;
				if (replay[num16 + replayIndex].p4.s)
				{
					num15 |= num17;
				}
			}
			bytes = BitConverter.GetBytes(num15);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		num = 128U;
		if (((uint)b & num) != 0U)
		{
			uint num18 = 0U;
			for (int num19 = 0; num19 < 32; num19++)
			{
				uint num20 = 1U << num19;
				if (replay[num19 + replayIndex].p4.d)
				{
					num18 |= num20;
				}
			}
			bytes = BitConverter.GetBytes(num18);
			compressedReplay.Add(bytes[0]);
			compressedReplay.Add(bytes[1]);
			compressedReplay.Add(bytes[2]);
			compressedReplay.Add(bytes[3]);
		}
		uint num21 = 0U;
		byte joystickAngle = current.p4.joystickAngle;
		for (int num22 = 0; num22 < 32; num22++)
		{
			if (replay[num22 + replayIndex].p4.joystickAngle != joystickAngle)
			{
				uint num23 = 1U << num22;
				num21 |= num23;
				joystickAngle = replay[num22 + replayIndex].p4.joystickAngle;
			}
		}
		bytes = BitConverter.GetBytes(num21);
		compressedReplay.Add(bytes[0]);
		compressedReplay.Add(bytes[1]);
		compressedReplay.Add(bytes[2]);
		compressedReplay.Add(bytes[3]);
		joystickAngle = current.p4.joystickAngle;
		for (int num24 = 0; num24 < 32; num24++)
		{
			if (replay[num24 + replayIndex].p4.joystickAngle != joystickAngle)
			{
				joystickAngle = replay[num24 + replayIndex].p4.joystickAngle;
				compressedReplay.Add(replay[num24 + replayIndex].p4.joystickAngle);
			}
		}
	}

	// Token: 0x060006EB RID: 1771 RVA: 0x0004D480 File Offset: 0x0004B680
	public static byte[] SerializeReplay_compressed(List<InputPacketQuad> replay, byte[] startRequestEncoded)
	{
		List<byte> list = new List<byte>();
		int num = 32 - replay.Count % 32;
		uint seqNumber = replay[replay.Count - 1].p1.seqNumber;
		InputPacketQuad inputPacketQuad;
		for (int i = 0; i < num; i++)
		{
			inputPacketQuad = new InputPacketQuad
			{
				p1 = new InputPacket
				{
					seqNumber = seqNumber
				},
				p2 = new InputPacket
				{
					seqNumber = seqNumber
				},
				p3 = new InputPacket
				{
					seqNumber = seqNumber
				},
				p4 = new InputPacket
				{
					seqNumber = seqNumber
				}
			};
			replay.Add(inputPacketQuad);
		}
		inputPacketQuad = new InputPacketQuad
		{
			p1 = default(InputPacket),
			p2 = default(InputPacket),
			p3 = default(InputPacket),
			p4 = default(InputPacket)
		};
		InputPacketQuad current = inputPacketQuad;
		for (int j = 0; j < startRequestEncoded.Length; j++)
		{
			list.Add(startRequestEncoded[j]);
		}
		int k = 0;
		while (k < replay.Count)
		{
			NetworkTools.serialize32InputPacketsForPlayer1(replay, current, list, k);
			NetworkTools.serialize32InputPacketsForPlayer2(replay, current, list, k);
			NetworkTools.serialize32InputPacketsForPlayer3(replay, current, list, k);
			NetworkTools.serialize32InputPacketsForPlayer4(replay, current, list, k);
			k += 32;
			current = replay[k - 1];
		}
		return list.ToArray();
	}

	// Token: 0x060006EC RID: 1772 RVA: 0x0004D5E8 File Offset: 0x0004B7E8
	public static Queue<InputPacketQuad> ReadCompressedReplay(byte[] compressedReplay, out StartRequestPacket startRequest)
	{
		byte[] array = new byte[2];
		byte[] array2 = new byte[4];
		byte[] array3 = new byte[8];
		List<InputPacketQuad> list = new List<InputPacketQuad>();
		startRequest = NetworkTools.ReadStartRequest(compressedReplay, ref array2, ref array3, ref array);
		int i = 105;
		InputPacketQuad inputPacketQuad = default(InputPacketQuad);
		int num = 0;
		while (i < compressedReplay.Length)
		{
			for (int j = 0; j < 32; j++)
			{
				InputPacketQuad item = inputPacketQuad;
				list.Add(item);
			}
			i = NetworkTools.read32InputPacketsForPlayer1(list, inputPacketQuad, compressedReplay, i, ref array2);
			i = NetworkTools.read32InputPacketsForPlayer2(list, inputPacketQuad, compressedReplay, i, ref array2);
			i = NetworkTools.read32InputPacketsForPlayer3(list, inputPacketQuad, compressedReplay, i, ref array2);
			i = NetworkTools.read32InputPacketsForPlayer4(list, inputPacketQuad, compressedReplay, i, ref array2);
			num += 32;
			inputPacketQuad = list[num - 1];
		}
		for (int k = 0; k < list.Count; k++)
		{
			InputPacketQuad value = list[k];
			value.p1.seqNumber = (uint)(k + 1);
			value.p2.seqNumber = (uint)(k + 1);
			value.p3.seqNumber = (uint)(k + 1);
			value.p4.seqNumber = (uint)(k + 1);
			list[k] = value;
		}
		Queue<InputPacketQuad> queue = new Queue<InputPacketQuad>();
		for (int l = 0; l < list.Count; l++)
		{
			queue.Enqueue(list[l]);
		}
		return queue;
	}

	// Token: 0x060006ED RID: 1773 RVA: 0x0004D73C File Offset: 0x0004B93C
	private static void ReadInputPackets(InputPacketUpdate update, ref InputPacket[] inputPackets)
	{
		for (int i = 0; i < inputPackets.Length; i++)
		{
			uint num = 1U << i;
			InputPacket inputPacket = default(InputPacket);
			inputPacket.jump = ((update.jump & num) > 0U);
			inputPacket.ab1 = ((update.ab1 & num) > 0U);
			inputPacket.ab2 = ((update.ab2 & num) > 0U);
			inputPacket.ab3 = ((update.ab3 & num) > 0U);
			inputPacket.select = ((update.select & num) > 0U);
			inputPacket.start = ((update.start & num) > 0U);
			inputPacket.w = ((update.w & num) > 0U);
			inputPacket.a = ((update.a & num) > 0U);
			inputPacket.s = ((update.s & num) > 0U);
			inputPacket.d = ((update.d & num) > 0U);
			inputPacket.joystickAngle = update.joystickAngle[i];
			inputPacket.targetDelayBufferSize = update.targetDelayBufferSize;
			inputPackets[i] = inputPacket;
		}
	}

	// Token: 0x04000935 RID: 2357
	public const int ackByteSize = 6;

	// Token: 0x04000936 RID: 2358
	public const int inputPacketUpdateByteSizeWASD = 83;

	// Token: 0x04000937 RID: 2359
	public const int inputPacketUpdateByteSizeNoWASD = 67;

	// Token: 0x04000938 RID: 2360
	public const int checkSumSize = 14;

	// Token: 0x04000939 RID: 2361
	public const int startRequestPacketSize = 105;

	// Token: 0x0400093A RID: 2362
	public const int uiCommunicationPacketSize = 1;

	// Token: 0x0400093B RID: 2363
	public const int LobbyStateUpdateSize = 3;

	// Token: 0x0400093C RID: 2364
	public const int SimpleLobbyReadySize = 4;

	// Token: 0x0400093D RID: 2365
	public const int LobbyReadyPacketSize = 15;

	// Token: 0x0400093E RID: 2366
	public const int LobbyInitPacketSize = 2;
}
