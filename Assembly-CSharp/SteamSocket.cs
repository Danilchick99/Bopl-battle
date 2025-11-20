using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Steamworks;
using Steamworks.Data;
using UnityEngine;

// Token: 0x02000131 RID: 305
public class SteamSocket : SocketManager
{
	// Token: 0x06000AA1 RID: 2721 RVA: 0x00065F4C File Offset: 0x0006414C
	public override void OnConnecting(Connection connection, ConnectionInfo data)
	{
		base.OnConnecting(connection, data);
		Debug.Log("SocketManager OnConnecting");
	}

	// Token: 0x06000AA2 RID: 2722 RVA: 0x00065F60 File Offset: 0x00064160
	public override void OnConnected(Connection connection, ConnectionInfo data)
	{
		base.OnConnected(connection, data);
		Debug.Log("New player connected");
	}

	// Token: 0x06000AA3 RID: 2723 RVA: 0x00065F74 File Offset: 0x00064174
	public override void OnDisconnected(Connection connection, ConnectionInfo data)
	{
		base.OnDisconnected(connection, data);
		Debug.Log("Player disconnected");
	}

	// Token: 0x06000AA4 RID: 2724 RVA: 0x00065F88 File Offset: 0x00064188
	public override void OnMessage(Connection connection, NetIdentity identity, IntPtr data, int size, long messageNum, long recvTime, int channel)
	{
		Marshal.Copy(data, this.messageBuffer, 0, size);
		if (!identity.SteamId.IsValid)
		{
			Debug.Log("got message from invalid steamId");
			return;
		}
		SteamId steamId = identity.SteamId;
		Friend friend = new Friend(steamId);
		if (!friend.IsIn(SteamManager.instance.currentLobby.Id))
		{
			Debug.Log("Ignored a msg from " + identity.SteamId.ToString());
			return;
		}
		if (size == 105)
		{
			if (SteamManager.instance.currentLobby.IsOwnedBy(identity.SteamId))
			{
				SteamManager.startParameters = NetworkTools.ReadStartRequest(this.messageBuffer, ref this.uintConversionArray, ref this.ulongConversionArray, ref this.ushortConversionArray);
				SteamManager.instance.EncodeCurrentStartParameters_forReplay(ref SteamManager.instance.networkClient.EncodedStartRequest, SteamManager.startParameters, false);
				if (GameSession.inMenus)
				{
					CharacterSelectHandler_online.ForceStartGame(null);
					return;
				}
				SteamManager.ForceLoadNextLevel();
				return;
			}
		}
		else if (size == 1)
		{
			switch (NetworkTools.ReadUICom(this.messageBuffer).PacketTypeAsEnum)
			{
			case UIPacketType.ack:
				break;
			case UIPacketType.suggestStartGame:
				if (SteamManager.LocalPlayerIsLobbyOwner)
				{
					if (GameSession.inMenus)
					{
						CharacterSelectHandler_online.TryStartGame(false);
						return;
					}
					List<Player> list = PlayerHandler.Get().PlayerList();
					int hostPlayerId = 0;
					for (int i = 0; i < list.Count; i++)
					{
						if (SteamManager.instance.currentLobby.IsOwnedBy(list[i].steamId))
						{
							hostPlayerId = list[i].Id;
						}
					}
					CharacterStatsList.OnNextLevelWasSuggested(hostPlayerId, SteamManager.instance.abilityIcons);
					return;
				}
				break;
			case UIPacketType.reject_readyUp:
				CharacterSelectHandler_online.OnReadyUpReject();
				return;
			case UIPacketType.noLongerReady:
			{
				List<SteamConnection> connectedPlayers = SteamManager.instance.connectedPlayers;
				for (int j = 0; j < connectedPlayers.Count; j++)
				{
					if (connectedPlayers[j].id.Value == identity.SteamId)
					{
						connectedPlayers[j].lobby_isReady = false;
						return;
					}
				}
				return;
			}
			case UIPacketType.backToAbilitySelect:
				if (SteamManager.instance.currentLobby.IsOwnedBy(identity.SteamId))
				{
					SteamManager.ForceBacktoAbilitySelect();
					return;
				}
				break;
			case UIPacketType.suggestBackToAbility:
				if (SteamManager.LocalPlayerIsLobbyOwner)
				{
					CharacterStatsList.SuggestBacktoAbilitySelect();
					return;
				}
				break;
			case UIPacketType.InstantBackToAbilitySelect:
				if (GameLobby.isOnlineGame && !GameSession.inMenus)
				{
					SteamManager.ForceBacktoAbilitySelect_instant();
					return;
				}
				break;
			case UIPacketType.ForceCloseCurrentGame:
				if (GameLobby.isOnlineGame && !GameSession.inMenus)
				{
					GameSessionHandler.LeaveGame(true, false);
					return;
				}
				break;
			default:
				return;
			}
		}
		else
		{
			if (size == 3)
			{
				List<SteamConnection> connectedPlayers2 = SteamManager.instance.connectedPlayers;
				for (int k = 0; k < connectedPlayers2.Count; k++)
				{
					if (connectedPlayers2[k].id == identity.SteamId)
					{
						LobbyStateUpdate lobbyStateUpdate = NetworkTools.ReadLobbyStateUpdate(this.messageBuffer);
						connectedPlayers2[k].lobby_color = (int)lobbyStateUpdate.color;
						connectedPlayers2[k].lobby_team = lobbyStateUpdate.team;
						connectedPlayers2[k].lobby_isReady = (lobbyStateUpdate.isReady > 0);
						return;
					}
				}
				return;
			}
			if (size == 4)
			{
				List<SteamConnection> connectedPlayers3 = SteamManager.instance.connectedPlayers;
				for (int l = 0; l < connectedPlayers3.Count; l++)
				{
					if (connectedPlayers3[l].id == identity.SteamId)
					{
						SimpleLobbyReady simpleLobbyReady = NetworkTools.ReadSimpleLobbyReady(this.messageBuffer);
						connectedPlayers3[l].lobby_ability1 = simpleLobbyReady.ability1;
						connectedPlayers3[l].lobby_ability2 = simpleLobbyReady.ability2;
						connectedPlayers3[l].lobby_ability3 = simpleLobbyReady.ability3;
						connectedPlayers3[l].lobby_isReady = true;
						return;
					}
				}
				return;
			}
			if (size == 15)
			{
				LobbyReadyPacket lobbyReadyPacket = NetworkTools.ReadLobbyReadyPacket(this.messageBuffer, ref this.ulongConversionArray);
				if (SteamManager.instance.currentLobby.IsOwnedBy(SteamClient.SteamId))
				{
					if (CharacterSelectHandler_online.IsColorTaken((int)lobbyReadyPacket.color, true))
					{
						SteamManager.instance.SendLobbyReadyReject(identity);
						return;
					}
					SteamManager.instance.BroadcastLobbyReadyPacket(lobbyReadyPacket);
				}
				bool flag = identity.SteamId == SteamManager.instance.currentLobby.Owner.Id;
				bool flag2 = identity.SteamId.Value == lobbyReadyPacket.steamId;
				if (!flag && !flag2)
				{
					return;
				}
				List<SteamConnection> connectedPlayers4 = SteamManager.instance.connectedPlayers;
				for (int m = 0; m < connectedPlayers4.Count; m++)
				{
					if (connectedPlayers4[m].id.Value == lobbyReadyPacket.steamId)
					{
						connectedPlayers4[m].lobby_isReady = true;
						connectedPlayers4[m].lobby_color = (int)lobbyReadyPacket.color;
						connectedPlayers4[m].lobby_team = lobbyReadyPacket.team;
						connectedPlayers4[m].lobby_ability1 = lobbyReadyPacket.ability1;
						connectedPlayers4[m].lobby_ability2 = lobbyReadyPacket.ability2;
						connectedPlayers4[m].lobby_ability3 = lobbyReadyPacket.ability3;
						connectedPlayers4[m].ownsFullGame = (lobbyReadyPacket.ownsFullGame > 0);
						connectedPlayers4[m].lobby_usesKeyboardAndMouse = (lobbyReadyPacket.usesKeyboardAndMouse > 0);
						return;
					}
				}
				CharacterSelectHandler_online.OnReadyUpAccept(lobbyReadyPacket);
				return;
			}
			else
			{
				if (size == 2)
				{
					ref LobbyInit ptr = NetworkTools.ReadLobbyInit(this.messageBuffer);
					CharacterSelectHandler_online.OnLobbyInit();
					GameLobby.nrOfAbilities = (int)ptr.nrOfAbilites;
					return;
				}
				if (size == 6 && this.messageBuffer[0] > 4)
				{
					Ack ack = NetworkTools.ReadAck(this.messageBuffer, ref this.uintConversionArray);
					if (ack.PacketTypeAsEnum == UIPingType.ack)
					{
						List<SteamConnection> connectedPlayers5 = SteamManager.instance.connectedPlayers;
						for (int n = 0; n < connectedPlayers5.Count; n++)
						{
							if (connectedPlayers5[n].id.Value == identity.SteamId)
							{
								connectedPlayers5[n].ReceiveAck(ack, Time.timeSinceLevelLoad);
								return;
							}
						}
					}
					else if (ack.PacketTypeAsEnum == UIPingType.ping)
					{
						List<SteamConnection> connectedPlayers6 = SteamManager.instance.connectedPlayers;
						for (int num = 0; num < connectedPlayers6.Count; num++)
						{
							if (connectedPlayers6[num].id.Value == identity.SteamId)
							{
								NetworkTools.EncodeAckForNetwork(ref this.lobbyPingAckBuffer, new Ack
								{
									playerId = 6,
									seqNumber = ack.seqNumber
								});
								connectedPlayers6[num].Connection.SendMessage(this.lobbyPingAckBuffer, SendType.NoNagle);
								return;
							}
						}
					}
				}
				if (SteamManager.networkClientHandle != null && SteamManager.networkClientHandle.hasBeenInitialized)
				{
					SteamManager.networkClientHandle.ReadPacket(this.messageBuffer, size);
				}
			}
		}
	}

	// Token: 0x04000D5B RID: 3419
	private byte[] messageBuffer = new byte[2048];

	// Token: 0x04000D5C RID: 3420
	private byte[] ulongConversionArray = new byte[8];

	// Token: 0x04000D5D RID: 3421
	private byte[] uintConversionArray = new byte[4];

	// Token: 0x04000D5E RID: 3422
	private byte[] ushortConversionArray = new byte[2];

	// Token: 0x04000D5F RID: 3423
	private byte[] lobbyPingAckBuffer = new byte[6];

	// Token: 0x04000D60 RID: 3424
	private byte[] lobbyInitBuffer = new byte[2];

	// Token: 0x04000D61 RID: 3425
	private byte[] startRequestBuffer = new byte[105];

	// Token: 0x04000D62 RID: 3426
	private byte[] uiCommunicationBuffer = new byte[1];
}
