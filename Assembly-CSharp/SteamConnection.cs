using System;
using System.Collections.Generic;
using Steamworks;
using Steamworks.Data;
using UnityEngine;

// Token: 0x02000132 RID: 306
public class SteamConnection : ConnectionManager
{
	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x000666D8 File Offset: 0x000648D8
	public float Ping
	{
		get
		{
			return this.ping;
		}
	}

	// Token: 0x06000AA7 RID: 2727 RVA: 0x000666E0 File Offset: 0x000648E0
	public override void OnConnected(ConnectionInfo info)
	{
		base.OnConnected(info);
		List<SteamConnection> connectedPlayers = SteamManager.instance.connectedPlayers;
		if (SteamManager.instance.currentLobby.IsOwnedBy(SteamClient.SteamId))
		{
			for (int i = 0; i < connectedPlayers.Count; i++)
			{
				if (connectedPlayers[i].Connected)
				{
					NetworkTools.EncodeLobbyInit(ref SteamConnection.lobbyInitBuffer, new LobbyInit
					{
						nrOfAbilites = (byte)Settings.Get().NumberOfAbilities,
						extraByte = 0
					});
					connectedPlayers[i].Connection.SendMessage(SteamConnection.lobbyInitBuffer, SendType.Reliable);
					connectedPlayers[i].haveSentInit_hostonly = true;
					return;
				}
			}
		}
	}

	// Token: 0x06000AA8 RID: 2728 RVA: 0x00066787 File Offset: 0x00064987
	public override void OnDisconnected(ConnectionInfo info)
	{
		base.OnDisconnected(info);
		this.Connected = false;
	}

	// Token: 0x06000AA9 RID: 2729 RVA: 0x00066798 File Offset: 0x00064998
	public void SendPing(float timestamp, byte[] ackPingBuffer)
	{
		int num = 100;
		if (this.PingTimes.Count > num)
		{
			int num2 = 0;
			foreach (KeyValuePair<uint, float> keyValuePair in this.PingTimes)
			{
				if (keyValuePair.Value > 5f)
				{
					this.toRemovePingTimes[num2] = keyValuePair.Key;
					num2++;
				}
			}
			int num3 = 0;
			while (num3 < num2 && num3 < this.toRemovePingTimes.Length)
			{
				this.PingTimes.Remove(this.toRemovePingTimes[num3]);
				num3++;
			}
		}
		this.PingTimes.Add(this.pingsSentToThisPlayer, timestamp);
		NetworkTools.EncodeAckForNetwork(ref ackPingBuffer, new Ack
		{
			playerId = 5,
			seqNumber = this.pingsSentToThisPlayer
		});
		this.Connection.SendMessage(ackPingBuffer, SendType.NoNagle);
		this.pingsSentToThisPlayer += 1U;
	}

	// Token: 0x06000AAA RID: 2730 RVA: 0x000668A0 File Offset: 0x00064AA0
	public void ReceiveAck(Ack ack, float timeOfArrival)
	{
		if (this.PingTimes.ContainsKey(ack.seqNumber))
		{
			float num = this.PingTimes[ack.seqNumber];
			this.ping = this.EstimatePing(timeOfArrival - num);
			this.PingTimes.Remove(ack.seqNumber);
		}
	}

	// Token: 0x06000AAB RID: 2731 RVA: 0x000668F3 File Offset: 0x00064AF3
	private float EstimatePing(float newLag)
	{
		return newLag;
	}

	// Token: 0x04000D63 RID: 3427
	public string steamName;

	// Token: 0x04000D64 RID: 3428
	public SteamId id;

	// Token: 0x04000D65 RID: 3429
	public ushort readySeqNum;

	// Token: 0x04000D66 RID: 3430
	public Texture2D avatar;

	// Token: 0x04000D67 RID: 3431
	public bool hasAvatar;

	// Token: 0x04000D68 RID: 3432
	public bool beingKicked;

	// Token: 0x04000D69 RID: 3433
	public bool lobby_isReady;

	// Token: 0x04000D6A RID: 3434
	public bool lobby_usesKeyboardAndMouse;

	// Token: 0x04000D6B RID: 3435
	public byte lobby_team;

	// Token: 0x04000D6C RID: 3436
	public int lobby_color;

	// Token: 0x04000D6D RID: 3437
	public byte lobby_ability1;

	// Token: 0x04000D6E RID: 3438
	public byte lobby_ability2;

	// Token: 0x04000D6F RID: 3439
	public byte lobby_ability3;

	// Token: 0x04000D70 RID: 3440
	public bool ownsFullGame;

	// Token: 0x04000D71 RID: 3441
	public uint pingsSentToThisPlayer;

	// Token: 0x04000D72 RID: 3442
	public uint acksReceivedFromThisPlayer;

	// Token: 0x04000D73 RID: 3443
	private float ping;

	// Token: 0x04000D74 RID: 3444
	private static byte[] lobbyInitBuffer = new byte[2];

	// Token: 0x04000D75 RID: 3445
	public bool haveSentInit_hostonly;

	// Token: 0x04000D76 RID: 3446
	private Dictionary<uint, float> PingTimes = new Dictionary<uint, float>();

	// Token: 0x04000D77 RID: 3447
	private uint[] toRemovePingTimes = new uint[256];
}
