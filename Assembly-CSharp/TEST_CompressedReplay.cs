using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200016E RID: 366
public class TEST_CompressedReplay : MonoBehaviour
{
	// Token: 0x06000C79 RID: 3193 RVA: 0x00074ED8 File Offset: 0x000730D8
	private void Start()
	{
		List<InputPacketQuad> list = new List<InputPacketQuad>();
		InputPacketQuad inputPacketQuad = default(InputPacketQuad);
		inputPacketQuad.p1.seqNumber = 1U;
		list.Add(inputPacketQuad);
		inputPacketQuad = default(InputPacketQuad);
		inputPacketQuad.p1.seqNumber = 2U;
		inputPacketQuad.p1.jump = true;
		list.Add(inputPacketQuad);
		inputPacketQuad = default(InputPacketQuad);
		inputPacketQuad.p1.seqNumber = 3U;
		inputPacketQuad.p1.jump = false;
		inputPacketQuad.p1.joystickAngle = 12;
		list.Add(inputPacketQuad);
		inputPacketQuad = default(InputPacketQuad);
		inputPacketQuad.p1.seqNumber = 4U;
		inputPacketQuad.p1.ab1 = true;
		inputPacketQuad.p1.ab2 = true;
		inputPacketQuad.p1.ab3 = true;
		inputPacketQuad.p1.w = true;
		inputPacketQuad.p1.a = true;
		inputPacketQuad.p1.s = true;
		inputPacketQuad.p1.d = true;
		inputPacketQuad.p1.joystickAngle = 12;
		inputPacketQuad.p1.jump = false;
		list.Add(inputPacketQuad);
		inputPacketQuad = default(InputPacketQuad);
		inputPacketQuad.p1.seqNumber = 4U;
		inputPacketQuad.p1.ab1 = true;
		inputPacketQuad.p1.ab2 = true;
		inputPacketQuad.p1.ab3 = true;
		inputPacketQuad.p1.w = true;
		inputPacketQuad.p1.a = true;
		inputPacketQuad.p1.s = true;
		inputPacketQuad.p1.d = true;
		inputPacketQuad.p1.joystickAngle = 12;
		inputPacketQuad.p1.jump = false;
		list.Add(inputPacketQuad);
		for (uint num = 0U; num < 32U; num += 1U)
		{
			inputPacketQuad = default(InputPacketQuad);
			inputPacketQuad.p1.seqNumber = 5U + num;
			list.Add(inputPacketQuad);
		}
		inputPacketQuad = list[32];
		inputPacketQuad.p1.jump = true;
		inputPacketQuad.p1.d = true;
		inputPacketQuad.p1.joystickAngle = 2;
		list[32] = inputPacketQuad;
		inputPacketQuad = list[33];
		inputPacketQuad.p1.jump = false;
		inputPacketQuad.p1.d = true;
		inputPacketQuad.p1.a = true;
		list[33] = inputPacketQuad;
		InputPacketQuad inputPacketQuad2 = default(InputPacketQuad);
		inputPacketQuad2.p2.seqNumber = 1U;
		list.Add(inputPacketQuad2);
		inputPacketQuad2 = default(InputPacketQuad);
		inputPacketQuad2.p2.seqNumber = 2U;
		inputPacketQuad2.p2.jump = true;
		list.Add(inputPacketQuad2);
		inputPacketQuad2 = default(InputPacketQuad);
		inputPacketQuad2.p2.seqNumber = 3U;
		inputPacketQuad2.p2.jump = false;
		inputPacketQuad2.p2.joystickAngle = 12;
		list.Add(inputPacketQuad2);
		inputPacketQuad2 = default(InputPacketQuad);
		inputPacketQuad2.p2.seqNumber = 3U;
		inputPacketQuad2.p2.jump = false;
		inputPacketQuad2.p2.joystickAngle = 12;
		list.Add(inputPacketQuad2);
		inputPacketQuad2 = default(InputPacketQuad);
		inputPacketQuad2.p2.seqNumber = 3U;
		inputPacketQuad2.p2.jump = false;
		inputPacketQuad2.p2.joystickAngle = 12;
		list.Add(inputPacketQuad2);
		inputPacketQuad2 = default(InputPacketQuad);
		inputPacketQuad2.p2.seqNumber = 0U;
		inputPacketQuad2.p2.jump = true;
		inputPacketQuad2.p2.joystickAngle = 0;
		list.Add(inputPacketQuad2);
		inputPacketQuad2 = default(InputPacketQuad);
		inputPacketQuad2.p2.seqNumber = 0U;
		inputPacketQuad2.p2.jump = true;
		inputPacketQuad2.p2.joystickAngle = 0;
		list.Add(inputPacketQuad2);
		for (uint num2 = 0U; num2 < 32U; num2 += 1U)
		{
			inputPacketQuad2 = default(InputPacketQuad);
			inputPacketQuad2.p2.seqNumber = 5U + num2;
			list.Add(inputPacketQuad2);
		}
		inputPacketQuad2 = list[32];
		inputPacketQuad2.p2.jump = false;
		inputPacketQuad2.p2.d = true;
		inputPacketQuad2.p2.a = true;
		list[32] = inputPacketQuad2;
		inputPacketQuad2 = list[33];
		inputPacketQuad2.p2.jump = true;
		inputPacketQuad2.p2.d = true;
		inputPacketQuad2.p2.a = true;
		inputPacketQuad2.p2.joystickAngle = 2;
		list[33] = inputPacketQuad2;
		StartRequestPacket p = new StartRequestPacket
		{
			currentLevel = 1,
			seqNum = 0,
			nrOfPlayers = 1,
			p1_id = 12UL
		};
		byte[] startRequestEncoded = new byte[105];
		NetworkTools.EncodeStartRequest(ref startRequestEncoded, p);
		byte[] compressedReplay = NetworkTools.SerializeReplay_compressed(list, startRequestEncoded);
		MonoBehaviour.print("TEST: compressed a test replay of size: " + list.Count.ToString());
		StartRequestPacket startRequestPacket;
		List<InputPacketQuad> list2 = new List<InputPacketQuad>(NetworkTools.ReadCompressedReplay(compressedReplay, out startRequestPacket));
		MonoBehaviour.print("TEST: deCompressed a test replay of size" + list2.Count.ToString());
		for (int i = 0; i < list.Count; i++)
		{
		}
	}
}
