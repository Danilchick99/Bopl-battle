using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Steamworks;
using Steamworks.Data;
using UnityEngine;

// Token: 0x02000134 RID: 308
public class SteamManager : MonoBehaviour
{
	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x0006694B File Offset: 0x00064B4B
	public static bool LocalPlayerIsLobbyOwner
	{
		get
		{
			return SteamClient.IsValid && SteamManager.instance.currentLobby.IsOwnedBy(SteamClient.SteamId);
		}
	}

	// Token: 0x06000AB1 RID: 2737 RVA: 0x0006696C File Offset: 0x00064B6C
	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(this);
		if (SteamManager.instance != null)
		{
			this.earlyDestroy = true;
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		SteamManager.instance = this;
		try
		{
			SteamClient.Init(this.appId, false);
			AchievementHandler.InitializeAchievements();
		}
		catch (Exception message)
		{
			Debug.LogError("could not log onto steam, either it is not started, it's servers are down, we can't find steam_api dlls or we don't have permission to open appid");
			Debug.LogError(message);
			ErrorHandlingTextDisconnect.SetMainMenuLogMessage("ERROR: could not connect to Steam");
			return;
		}
		bool flag = false;
		SteamMatchmaking.OnLobbyGameCreated += this.OnLobbyGameCreatedCallback;
		SteamMatchmaking.OnLobbyCreated += this.OnLobbyCreatedCallback;
		SteamMatchmaking.OnLobbyEntered += this.OnLobbyEnteredCallback;
		SteamMatchmaking.OnLobbyMemberJoined += this.OnLobbyMemberJoinedCallback;
		SteamMatchmaking.OnChatMessage += this.OnChatMessageCallback;
		SteamMatchmaking.OnLobbyMemberDisconnected += this.OnLobbyMemberDisconnectedCallback;
		SteamMatchmaking.OnLobbyMemberLeave += this.OnLobbyMemberLeaveCallback;
		SteamMatchmaking.OnLobbyDataChanged += this.OnLobbyDataChangedCallback;
		SteamFriends.OnGameLobbyJoinRequested += this.OnGameLobbyJoinRequestedCallback;
		MonoBehaviour.print(SteamClient.Name);
		bool flag2 = false;
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		string text = null;
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			if (commandLineArgs[i].Equals("+connect_lobby") && i + 1 < commandLineArgs.Length)
			{
				text = commandLineArgs[i + 1];
				break;
			}
		}
		string str = ".net Commandline arguments: ";
		string[] array = commandLineArgs;
		Debug.Log(str + ((array != null) ? array.ToString() : null));
		ulong num = 0UL;
		if (text != null && text != "" && ulong.TryParse(text, out num))
		{
			this.lobbyToJoinOnStartup = num;
			flag2 = true;
			this.joinLobbyOnStartup = true;
		}
		if (flag && !flag2)
		{
			flag2 = true;
		}
		if (!flag2)
		{
			this.createLobby();
		}
		this.socket = SteamNetworkingSockets.CreateRelaySocket<SteamSocket>(0);
	}

	// Token: 0x06000AB2 RID: 2738 RVA: 0x00066B34 File Offset: 0x00064D34
	private void Start()
	{
		if (this.joinLobbyOnStartup)
		{
			this.TryJoinLobby(this.lobbyToJoinOnStartup);
			this.joinLobbyOnStartup = false;
		}
	}

	// Token: 0x06000AB3 RID: 2739 RVA: 0x00066B54 File Offset: 0x00064D54
	private void TryJoinLobby(ulong id)
	{
		Lobby lobby = new Lobby(id);
		this.JoinLobby(lobby);
	}

	// Token: 0x06000AB4 RID: 2740 RVA: 0x00066B78 File Offset: 0x00064D78
	private void createLobby()
	{
		SteamManager.<createLobby>d__11 <createLobby>d__;
		<createLobby>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<createLobby>d__.<>4__this = this;
		<createLobby>d__.<>1__state = -1;
		<createLobby>d__.<>t__builder.Start<SteamManager.<createLobby>d__11>(ref <createLobby>d__);
	}

	// Token: 0x06000AB5 RID: 2741 RVA: 0x00066BB0 File Offset: 0x00064DB0
	private void OnGameLobbyJoinRequestedCallback(Lobby arg1, SteamId arg2)
	{
		using (IEnumerator<Friend> enumerator = arg1.Members.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.Id == SteamClient.SteamId)
				{
					MonoBehaviour.print("attempted to join a lobby you are already in");
					return;
				}
			}
		}
		this.JoinLobby(arg1);
		MonoBehaviour.print("OnGameLobbyJoinRequestedCallback");
	}

	// Token: 0x06000AB6 RID: 2742 RVA: 0x00066C2C File Offset: 0x00064E2C
	private void JoinLobby(Lobby lobby)
	{
		SteamManager.<JoinLobby>d__14 <JoinLobby>d__;
		<JoinLobby>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<JoinLobby>d__.<>4__this = this;
		<JoinLobby>d__.lobby = lobby;
		<JoinLobby>d__.<>1__state = -1;
		<JoinLobby>d__.<>t__builder.Start<SteamManager.<JoinLobby>d__14>(ref <JoinLobby>d__);
	}

	// Token: 0x06000AB7 RID: 2743 RVA: 0x00066C6C File Offset: 0x00064E6C
	private void OnLobbyMemberLeaveCallback(Lobby arg1, Friend arg2)
	{
		if (this.currentLobby.Id != arg1.Id)
		{
			return;
		}
		MonoBehaviour.print("LobbyMemberLeft : " + arg2.Name);
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			if (this.connectedPlayers[i].id == arg2.Id)
			{
				this.connectedPlayers[i].Close();
				this.connectedPlayers.RemoveAt(i);
				return;
			}
		}
	}

	// Token: 0x06000AB8 RID: 2744 RVA: 0x00066D05 File Offset: 0x00064F05
	private void OnLobbyDataChangedCallback(Lobby lobby)
	{
		if (this.currentLobby.Id != lobby.Id)
		{
			return;
		}
		SteamManager.UpdateLobbyPublicFlag(lobby);
	}

	// Token: 0x06000AB9 RID: 2745 RVA: 0x00066D2C File Offset: 0x00064F2C
	public void OnLobbyMemberDisconnectedCallback(Lobby arg1, Friend arg2)
	{
		if (this.currentLobby.Id != arg1.Id)
		{
			return;
		}
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			if (this.connectedPlayers[i].id == arg2.Id)
			{
				this.connectedPlayers[i].Close();
				this.connectedPlayers.RemoveAt(i);
				break;
			}
		}
		MonoBehaviour.print("OnLobbyMemberDisconnectedCallback");
	}

	// Token: 0x06000ABA RID: 2746 RVA: 0x00066DBC File Offset: 0x00064FBC
	private void OnChatMessageCallback(Lobby lobby, Friend sender, string msg)
	{
		if (this.currentLobby.Id != lobby.Id)
		{
			return;
		}
		MonoBehaviour.print("chat message callback: " + msg);
		if (this.currentLobby.IsOwnedBy(sender.Id) && SteamClient.Name == msg)
		{
			GameSessionHandler.LeaveGame(false, true);
		}
		if (msg.StartsWith("joinLobby:") && (GameSession.inMenus || !GameLobby.isOnlineGame))
		{
			string text = msg.Substring(10, msg.Length - 10);
			ulong id;
			if (ulong.TryParse(text, out id) && !SteamManager.isJoiningAlobbyAtm)
			{
				this.TryJoinLobby(id);
				return;
			}
			if (SteamManager.isJoiningAlobbyAtm)
			{
				MonoBehaviour.print("already joining a lobby, ignoring request to join lobby:" + text);
				return;
			}
			MonoBehaviour.print("Could not parse lobbyId:" + text);
		}
	}

	// Token: 0x06000ABB RID: 2747 RVA: 0x00066E8D File Offset: 0x0006508D
	private void OnLobbyMemberJoinedCallback(Lobby lobby, Friend friend)
	{
		if (this.currentLobby.Id != lobby.Id)
		{
			return;
		}
		MonoBehaviour.print("new player joined the lobby");
		this.AddMember(lobby, friend);
	}

	// Token: 0x06000ABC RID: 2748 RVA: 0x00066EC0 File Offset: 0x000650C0
	private void OnLobbyEnteredCallback(Lobby lobby)
	{
		if (this.currentLobby.Id != lobby.Id)
		{
			return;
		}
		CharacterSelectHandler_online.StopWaitingForLobbyReadyUpResponse();
		MonoBehaviour.print("entered a lobby");
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			this.connectedPlayers[i].Close();
		}
		this.connectedPlayers.Clear();
		foreach (Friend friend in lobby.Members)
		{
			if (friend.Id != SteamClient.SteamId)
			{
				this.AddMember(lobby, friend);
			}
		}
	}

	// Token: 0x06000ABD RID: 2749 RVA: 0x00066F88 File Offset: 0x00065188
	private void OnLobbyCreatedCallback(Result arg1, Lobby arg2)
	{
		MonoBehaviour.print("created a lobby");
	}

	// Token: 0x06000ABE RID: 2750 RVA: 0x00066F94 File Offset: 0x00065194
	private void OnLobbyGameCreatedCallback(Lobby arg1, uint arg2, ushort arg3, SteamId arg4)
	{
		MonoBehaviour.print("OnLobbyGameCreatedCallback");
	}

	// Token: 0x06000ABF RID: 2751 RVA: 0x00066FA0 File Offset: 0x000651A0
	private void AddMember(Lobby lobby, Friend newPlayer)
	{
		MonoBehaviour.print("creating new connection to " + newPlayer.Name);
		SteamConnection steamConnection = SteamNetworkingSockets.ConnectRelay<SteamConnection>(newPlayer.Id, 0);
		steamConnection.steamName = newPlayer.Name;
		steamConnection.id = newPlayer.Id;
		this.connectedPlayers.Add(steamConnection);
		this.LoadAvatar(steamConnection);
	}

	// Token: 0x06000AC0 RID: 2752 RVA: 0x00066FFC File Offset: 0x000651FC
	public void LoadAvatar(SteamConnection connection)
	{
		SteamManager.<LoadAvatar>d__24 <LoadAvatar>d__;
		<LoadAvatar>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<LoadAvatar>d__.connection = connection;
		<LoadAvatar>d__.<>1__state = -1;
		<LoadAvatar>d__.<>t__builder.Start<SteamManager.<LoadAvatar>d__24>(ref <LoadAvatar>d__);
	}

	// Token: 0x06000AC1 RID: 2753 RVA: 0x00067034 File Offset: 0x00065234
	public Task<bool> CreateFriendLobby()
	{
		SteamManager.<CreateFriendLobby>d__26 <CreateFriendLobby>d__;
		<CreateFriendLobby>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
		<CreateFriendLobby>d__.<>4__this = this;
		<CreateFriendLobby>d__.<>1__state = -1;
		<CreateFriendLobby>d__.<>t__builder.Start<SteamManager.<CreateFriendLobby>d__26>(ref <CreateFriendLobby>d__);
		return <CreateFriendLobby>d__.<>t__builder.Task;
	}

	// Token: 0x06000AC2 RID: 2754 RVA: 0x00067078 File Offset: 0x00065278
	public void KickPlayer(int connectedPlayerIndex)
	{
		SteamConnection steamConnection = this.connectedPlayers[connectedPlayerIndex];
		if (steamConnection.beingKicked)
		{
			return;
		}
		this.currentLobby.SendChatString(steamConnection.steamName);
		steamConnection.beingKicked = true;
	}

	// Token: 0x06000AC3 RID: 2755 RVA: 0x000670B4 File Offset: 0x000652B4
	public void LeaveLobby()
	{
		if (!SteamClient.IsValid)
		{
			return;
		}
		this.currentLobby.Leave();
		this.createLobby();
	}

	// Token: 0x06000AC4 RID: 2756 RVA: 0x000670D0 File Offset: 0x000652D0
	private void OnDisable()
	{
		if (this.earlyDestroy)
		{
			return;
		}
		if (!SteamClient.IsValid)
		{
			return;
		}
		this.currentLobby.Leave();
		SteamSocket steamSocket = this.socket;
		if (steamSocket != null)
		{
			steamSocket.Close();
		}
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			this.connectedPlayers[i].Close();
		}
		SteamClient.Shutdown();
	}

	// Token: 0x06000AC5 RID: 2757 RVA: 0x00067138 File Offset: 0x00065338
	private void InitNetworkClient()
	{
		int localPlayerId = 0;
		if (SteamManager.startParameters.p1_id == SteamClient.SteamId.Value)
		{
			localPlayerId = 1;
		}
		else if (SteamManager.startParameters.p2_id == SteamClient.SteamId.Value)
		{
			localPlayerId = 2;
		}
		else if (SteamManager.startParameters.p3_id == SteamClient.SteamId.Value)
		{
			localPlayerId = 3;
		}
		else if (SteamManager.startParameters.p4_id == SteamClient.SteamId.Value)
		{
			localPlayerId = 4;
		}
		List<Client> list = new List<Client>();
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			if (this.connectedPlayers[i].id.Value == SteamManager.startParameters.p1_id && SteamManager.startParameters.nrOfPlayers >= 1)
			{
				list.Add(new Client(1, this.connectedPlayers[i]));
			}
			else if (this.connectedPlayers[i].id.Value == SteamManager.startParameters.p2_id && SteamManager.startParameters.nrOfPlayers >= 2)
			{
				list.Add(new Client(2, this.connectedPlayers[i]));
			}
			else if (this.connectedPlayers[i].id.Value == SteamManager.startParameters.p3_id && SteamManager.startParameters.nrOfPlayers >= 3)
			{
				list.Add(new Client(3, this.connectedPlayers[i]));
			}
			else if (this.connectedPlayers[i].id.Value == SteamManager.startParameters.p4_id && SteamManager.startParameters.nrOfPlayers >= 4)
			{
				list.Add(new Client(4, this.connectedPlayers[i]));
			}
		}
		this.networkClient.Init(list, localPlayerId, SteamManager.startParameters.currentLevel, this.startFrameBuffer, this.checkForDesyncs);
		SteamManager.networkClientHandle = this.networkClient;
	}

	// Token: 0x06000AC6 RID: 2758 RVA: 0x00067328 File Offset: 0x00065528
	public void EncodeCurrentStartParameters_forReplay(ref byte[] result, StartRequestPacket p, bool isLocalGame = false)
	{
		if (!Host.recordReplay)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		bool flag5 = false;
		bool flag6 = false;
		bool flag7 = false;
		bool flag8 = false;
		if (isLocalGame)
		{
			List<Player> list = PlayerHandler.Get().PlayerList();
			for (int i = 0; i < list.Count; i++)
			{
				if (1 == list[i].Id)
				{
					flag = list[i].UsesKeyboardAndMouse;
					flag5 = true;
				}
				else if (2 == list[i].Id)
				{
					flag2 = list[i].UsesKeyboardAndMouse;
					flag6 = true;
				}
				else if (3 == list[i].Id)
				{
					flag3 = list[i].UsesKeyboardAndMouse;
					flag7 = true;
				}
				else if (4 == list[i].Id)
				{
					flag4 = list[i].UsesKeyboardAndMouse;
					flag8 = true;
				}
			}
		}
		else
		{
			for (int j = 0; j < this.connectedPlayers.Count; j++)
			{
				if (p.p1_id == this.connectedPlayers[j].id)
				{
					flag = this.connectedPlayers[j].lobby_usesKeyboardAndMouse;
					flag5 = true;
				}
				else if (p.p2_id == this.connectedPlayers[j].id)
				{
					flag2 = this.connectedPlayers[j].lobby_usesKeyboardAndMouse;
					flag6 = true;
				}
				else if (p.p3_id == this.connectedPlayers[j].id)
				{
					flag3 = this.connectedPlayers[j].lobby_usesKeyboardAndMouse;
					flag7 = true;
				}
				else if (p.p4_id == this.connectedPlayers[j].id)
				{
					flag4 = this.connectedPlayers[j].lobby_usesKeyboardAndMouse;
					flag8 = true;
				}
			}
			if (p.p1_id == SteamClient.SteamId)
			{
				flag = CharacterSelectHandler_online.localPlayerInit.usesKeyboardMouse;
				flag5 = true;
			}
			else if (p.p2_id == SteamClient.SteamId)
			{
				flag2 = CharacterSelectHandler_online.localPlayerInit.usesKeyboardMouse;
				flag6 = true;
			}
			else if (p.p3_id == SteamClient.SteamId)
			{
				flag3 = CharacterSelectHandler_online.localPlayerInit.usesKeyboardMouse;
				flag7 = true;
			}
			else if (p.p4_id == SteamClient.SteamId)
			{
				flag4 = CharacterSelectHandler_online.localPlayerInit.usesKeyboardMouse;
				flag8 = true;
			}
		}
		p.p1_id = (ulong)(flag ? 1L : 0L);
		p.p2_id = (ulong)(flag2 ? 1L : 0L);
		p.p3_id = (ulong)(flag3 ? 1L : 0L);
		p.p4_id = (ulong)(flag4 ? 1L : 0L);
		if (!flag5)
		{
			p.p1_ability1 = 0;
		}
		if (!flag6)
		{
			p.p2_ability2 = 0;
		}
		if (!flag7)
		{
			p.p3_ability2 = 0;
		}
		if (!flag8)
		{
			p.p4_ability2 = 0;
		}
		NetworkTools.EncodeStartRequest(ref this.replay_startRequestBuffer, p);
		this.networkClient.EncodedStartRequest = new byte[this.replay_startRequestBuffer.Length];
		this.replay_startRequestBuffer.CopyTo(result, 0);
	}

	// Token: 0x06000AC7 RID: 2759 RVA: 0x00067637 File Offset: 0x00065837
	public void StartHostedGame()
	{
		MonoBehaviour.print("starting game!");
		this.InitNetworkClient();
	}

	// Token: 0x06000AC8 RID: 2760 RVA: 0x0006764C File Offset: 0x0006584C
	public void HostNextLevel(Player hostPlayer, NamedSpriteList abilityIcons)
	{
		GameSession.CurrentLevel();
		SteamManager.startParameters.frameBufferSize = (byte)Host.CurrentDelayBufferSize;
		SteamManager.startParameters.seed = (uint)Environment.TickCount;
		SteamManager.startParameters.nrOfPlayers = (byte)(this.connectedPlayers.Count + 1);
		SteamManager.startParameters.currentLevel = GameSession.CurrentLevel();
		List<Player> list = PlayerHandler.Get().PlayerList();
		for (int i = 0; i < list.Count; i++)
		{
			if (hostPlayer.Id == list[i].Id)
			{
				switch (list[i].Id)
				{
				case 1:
					SteamManager.startParameters.p1_ability1 = (byte)abilityIcons.IndexOf(hostPlayer.Abilities[0].name);
					if (Settings.Get().NumberOfAbilities > 1)
					{
						SteamManager.startParameters.p1_ability2 = (byte)abilityIcons.IndexOf(hostPlayer.Abilities[1].name);
					}
					if (Settings.Get().NumberOfAbilities > 2)
					{
						SteamManager.startParameters.p1_ability3 = (byte)abilityIcons.IndexOf(hostPlayer.Abilities[2].name);
					}
					break;
				case 2:
					SteamManager.startParameters.p2_ability1 = (byte)abilityIcons.IndexOf(hostPlayer.Abilities[0].name);
					if (Settings.Get().NumberOfAbilities > 1)
					{
						SteamManager.startParameters.p2_ability2 = (byte)abilityIcons.IndexOf(hostPlayer.Abilities[1].name);
					}
					if (Settings.Get().NumberOfAbilities > 2)
					{
						SteamManager.startParameters.p2_ability3 = (byte)abilityIcons.IndexOf(hostPlayer.Abilities[2].name);
					}
					break;
				case 3:
					SteamManager.startParameters.p3_ability1 = (byte)abilityIcons.IndexOf(hostPlayer.Abilities[0].name);
					if (Settings.Get().NumberOfAbilities > 1)
					{
						SteamManager.startParameters.p3_ability2 = (byte)abilityIcons.IndexOf(hostPlayer.Abilities[1].name);
					}
					if (Settings.Get().NumberOfAbilities > 2)
					{
						SteamManager.startParameters.p3_ability3 = (byte)abilityIcons.IndexOf(hostPlayer.Abilities[2].name);
					}
					break;
				case 4:
					SteamManager.startParameters.p4_ability1 = (byte)abilityIcons.IndexOf(hostPlayer.Abilities[0].name);
					if (Settings.Get().NumberOfAbilities > 1)
					{
						SteamManager.startParameters.p4_ability2 = (byte)abilityIcons.IndexOf(hostPlayer.Abilities[1].name);
					}
					if (Settings.Get().NumberOfAbilities > 2)
					{
						SteamManager.startParameters.p4_ability3 = (byte)abilityIcons.IndexOf(hostPlayer.Abilities[2].name);
					}
					break;
				}
			}
			else
			{
				int j = 0;
				while (j < this.connectedPlayers.Count)
				{
					if (list[i].steamId == this.connectedPlayers[j].id)
					{
						switch (list[i].Id)
						{
						case 1:
							SteamManager.startParameters.p1_ability1 = this.connectedPlayers[j].lobby_ability1;
							SteamManager.startParameters.p1_ability2 = this.connectedPlayers[j].lobby_ability2;
							SteamManager.startParameters.p1_ability3 = this.connectedPlayers[j].lobby_ability3;
							goto IL_483;
						case 2:
							SteamManager.startParameters.p2_ability1 = this.connectedPlayers[j].lobby_ability1;
							SteamManager.startParameters.p2_ability2 = this.connectedPlayers[j].lobby_ability2;
							SteamManager.startParameters.p2_ability3 = this.connectedPlayers[j].lobby_ability3;
							goto IL_483;
						case 3:
							SteamManager.startParameters.p3_ability1 = this.connectedPlayers[j].lobby_ability1;
							SteamManager.startParameters.p3_ability2 = this.connectedPlayers[j].lobby_ability2;
							SteamManager.startParameters.p3_ability3 = this.connectedPlayers[j].lobby_ability3;
							goto IL_483;
						case 4:
							SteamManager.startParameters.p4_ability1 = this.connectedPlayers[j].lobby_ability1;
							SteamManager.startParameters.p4_ability2 = this.connectedPlayers[j].lobby_ability2;
							SteamManager.startParameters.p4_ability3 = this.connectedPlayers[j].lobby_ability3;
							goto IL_483;
						default:
							goto IL_483;
						}
					}
					else
					{
						j++;
					}
				}
			}
			IL_483:;
		}
		NetworkTools.EncodeStartRequest(ref this.startRequestBuffer, SteamManager.startParameters);
		SteamManager.instance.EncodeCurrentStartParameters_forReplay(ref SteamManager.instance.networkClient.EncodedStartRequest, SteamManager.startParameters, false);
		for (int k = 0; k < this.connectedPlayers.Count; k++)
		{
			this.connectedPlayers[k].Connection.SendMessage(this.startRequestBuffer, SendType.Reliable);
		}
	}

	// Token: 0x06000AC9 RID: 2761 RVA: 0x00067B54 File Offset: 0x00065D54
	public void HostGame(PlayerInit hostPlayer)
	{
		this.currentLobby.SetData("LFM", "0");
		this.currentLobby.SetFriendsOnly();
		this.currentLobby.SetJoinable(false);
		SteamManager.startParameters = default(StartRequestPacket);
		ushort num = this.nextStartGameSeq;
		this.nextStartGameSeq = num + 1;
		SteamManager.startParameters.seqNum = num;
		SteamManager.startParameters.nrOfPlayers = (byte)(this.connectedPlayers.Count + 1);
		SteamManager.startParameters.nrOfAbilites = (byte)Settings.Get().NumberOfAbilities;
		SteamManager.startParameters.currentLevel = GameSession.CurrentLevel();
		SteamManager.startParameters.seed = (uint)Environment.TickCount;
		SteamManager.startParameters.p1_id = SteamClient.SteamId;
		SteamManager.startParameters.p1_team = (byte)hostPlayer.team;
		SteamManager.startParameters.p1_color = (byte)hostPlayer.color;
		SteamManager.startParameters.p1_ability1 = (byte)hostPlayer.ability0;
		SteamManager.startParameters.p1_ability2 = (byte)hostPlayer.ability1;
		SteamManager.startParameters.p1_ability3 = (byte)hostPlayer.ability2;
		if (this.connectedPlayers.Count > 0)
		{
			SteamManager.startParameters.p2_id = this.connectedPlayers[0].id;
			SteamManager.startParameters.p2_team = this.connectedPlayers[0].lobby_team;
			SteamManager.startParameters.p2_color = (byte)this.connectedPlayers[0].lobby_color;
			SteamManager.startParameters.p2_ability1 = this.connectedPlayers[0].lobby_ability1;
			SteamManager.startParameters.p2_ability2 = this.connectedPlayers[0].lobby_ability2;
			SteamManager.startParameters.p2_ability3 = this.connectedPlayers[0].lobby_ability3;
		}
		if (this.connectedPlayers.Count > 1)
		{
			SteamManager.startParameters.p3_id = this.connectedPlayers[1].id;
			SteamManager.startParameters.p3_team = this.connectedPlayers[1].lobby_team;
			SteamManager.startParameters.p3_color = (byte)this.connectedPlayers[1].lobby_color;
			SteamManager.startParameters.p3_ability1 = this.connectedPlayers[1].lobby_ability1;
			SteamManager.startParameters.p3_ability2 = this.connectedPlayers[1].lobby_ability2;
			SteamManager.startParameters.p3_ability3 = this.connectedPlayers[1].lobby_ability3;
		}
		if (this.connectedPlayers.Count > 2)
		{
			SteamManager.startParameters.p4_id = this.connectedPlayers[2].id;
			SteamManager.startParameters.p4_team = this.connectedPlayers[2].lobby_team;
			SteamManager.startParameters.p4_color = (byte)this.connectedPlayers[2].lobby_color;
			SteamManager.startParameters.p4_ability1 = this.connectedPlayers[2].lobby_ability1;
			SteamManager.startParameters.p4_ability2 = this.connectedPlayers[2].lobby_ability2;
			SteamManager.startParameters.p4_ability3 = this.connectedPlayers[2].lobby_ability3;
		}
		byte b = SteamManager.instance.dlc.HasDLC() ? 1 : 0;
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			if (this.connectedPlayers[i].ownsFullGame)
			{
				b = (byte)((int)b | 1 << i + 1);
			}
		}
		SteamManager.startParameters.isDemoMask = b;
		NetworkTools.EncodeStartRequest(ref this.startRequestBuffer, SteamManager.startParameters);
		SteamManager.instance.EncodeCurrentStartParameters_forReplay(ref SteamManager.instance.networkClient.EncodedStartRequest, SteamManager.startParameters, false);
		for (int j = 0; j < this.connectedPlayers.Count; j++)
		{
			this.connectedPlayers[j].Connection.SendMessage(this.startRequestBuffer, SendType.Reliable);
		}
	}

	// Token: 0x06000ACA RID: 2762 RVA: 0x00067F50 File Offset: 0x00066150
	public void BroadcastLobbyStateUpdate(LobbyStateUpdate update)
	{
		NetworkTools.EncodeLobbyStateUpdate(ref this.lobbyStateUpdateBuffer, update.color, update.team, update.isReady);
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			if (this.connectedPlayers[i].Connected)
			{
				this.connectedPlayers[i].Connection.SendMessage(this.lobbyStateUpdateBuffer, SendType.Reliable);
			}
		}
	}

	// Token: 0x06000ACB RID: 2763 RVA: 0x00067FC4 File Offset: 0x000661C4
	public void BroadcastAbilityChoiceUpdate(int ability1, int ability2, int ability3)
	{
		NetworkTools.EncodeSimpleLobbyReady(ref this.simpleLobbyStateUpdateBuffer, ability1, ability2, ability3);
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			if (this.connectedPlayers[i].Connected)
			{
				this.connectedPlayers[i].Connection.SendMessage(this.simpleLobbyStateUpdateBuffer, SendType.Reliable);
			}
		}
	}

	// Token: 0x06000ACC RID: 2764 RVA: 0x00068028 File Offset: 0x00066228
	public void BroadcastLocalPlayerIsLobbyReady()
	{
		List<Player> list = PlayerHandler.Get().PlayerList();
		Player player = null;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].IsLocalPlayer)
			{
				player = list[i];
			}
		}
		if (player == null)
		{
			return;
		}
		int ability = 0;
		int ability2 = 0;
		int ability3 = 0;
		if (player.Abilities.Count > 0)
		{
			ability = this.abilityIcons.IndexOf(player.Abilities[0].name);
		}
		if (player.Abilities.Count > 1)
		{
			ability2 = this.abilityIcons.IndexOf(player.Abilities[1].name);
		}
		if (player.Abilities.Count > 2)
		{
			ability3 = this.abilityIcons.IndexOf(player.Abilities[2].name);
		}
		this.BroadcastAbilityChoiceUpdate(ability, ability2, ability3);
	}

	// Token: 0x06000ACD RID: 2765 RVA: 0x00068108 File Offset: 0x00066308
	public void BroadcastNoLongerReady()
	{
		NetworkTools.EncodeUICom(ref this.uiCommunicationBuffer, UIPacketType.noLongerReady);
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			this.connectedPlayers[i].Connection.SendMessage(this.uiCommunicationBuffer, SendType.Reliable);
		}
	}

	// Token: 0x06000ACE RID: 2766 RVA: 0x00068158 File Offset: 0x00066358
	public void SendStartSuggest()
	{
		NetworkTools.EncodeUICom(ref this.uiCommunicationBuffer, UIPacketType.suggestStartGame);
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			if (this.currentLobby.IsOwnedBy(this.connectedPlayers[i].id))
			{
				this.connectedPlayers[i].Connection.SendMessage(this.uiCommunicationBuffer, SendType.Reliable);
				return;
			}
		}
	}

	// Token: 0x06000ACF RID: 2767 RVA: 0x000681C4 File Offset: 0x000663C4
	public void SendReturnToAbilitySelectSuggest()
	{
		NetworkTools.EncodeUICom(ref this.uiCommunicationBuffer, UIPacketType.suggestBackToAbility);
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			if (this.currentLobby.IsOwnedBy(this.connectedPlayers[i].id))
			{
				this.connectedPlayers[i].Connection.SendMessage(this.uiCommunicationBuffer, SendType.Reliable);
				return;
			}
		}
	}

	// Token: 0x06000AD0 RID: 2768 RVA: 0x00068230 File Offset: 0x00066430
	public void BroadcastBacktoAbilityCommand()
	{
		NetworkTools.EncodeUICom(ref this.uiCommunicationBuffer, UIPacketType.backToAbilitySelect);
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			this.connectedPlayers[i].Connection.SendMessage(this.uiCommunicationBuffer, SendType.Reliable);
		}
	}

	// Token: 0x06000AD1 RID: 2769 RVA: 0x00068280 File Offset: 0x00066480
	public void BroadcastBacktoAbilityCommand_instant()
	{
		NetworkTools.EncodeUICom(ref this.uiCommunicationBuffer, UIPacketType.InstantBackToAbilitySelect);
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			this.connectedPlayers[i].Connection.SendMessage(this.uiCommunicationBuffer, SendType.Reliable);
		}
	}

	// Token: 0x06000AD2 RID: 2770 RVA: 0x000682D0 File Offset: 0x000664D0
	public void BroadcastCloseCurrentGame()
	{
		NetworkTools.EncodeUICom(ref this.uiCommunicationBuffer, UIPacketType.ForceCloseCurrentGame);
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			this.connectedPlayers[i].Connection.SendMessage(this.uiCommunicationBuffer, SendType.Reliable);
		}
	}

	// Token: 0x06000AD3 RID: 2771 RVA: 0x00068320 File Offset: 0x00066520
	public void SendLobbyReadyReject(NetIdentity identity)
	{
		NetworkTools.EncodeUICom(ref this.uiCommunicationBuffer, UIPacketType.reject_readyUp);
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			if (this.connectedPlayers[i].id == identity.SteamId)
			{
				this.connectedPlayers[i].Connection.SendMessage(this.uiCommunicationBuffer, SendType.Reliable);
				return;
			}
		}
	}

	// Token: 0x06000AD4 RID: 2772 RVA: 0x00068394 File Offset: 0x00066594
	public void BroadcastLobbyReadyPacket(LobbyReadyPacket packet)
	{
		NetworkTools.EncodeLobbyReadyPacket(ref this.lobbyReadyBuffer, (int)packet.color, (int)packet.team, (int)packet.ability1, (int)packet.ability2, (int)packet.ability3, packet.usesKeyboardAndMouse, packet.ownsFullGame > 0, packet.steamId);
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			this.connectedPlayers[i].Connection.SendMessage(this.lobbyReadyBuffer, SendType.Reliable);
		}
	}

	// Token: 0x06000AD5 RID: 2773 RVA: 0x00068414 File Offset: 0x00066614
	public void BroadcastLobbyInitPacket()
	{
		if (this.connectedPlayers == null || this.connectedPlayers.Count == 0)
		{
			return;
		}
		NetworkTools.EncodeLobbyInit(ref this.lobbyInitBuffer, new LobbyInit
		{
			nrOfAbilites = (byte)Settings.Get().NumberOfAbilities,
			extraByte = 0
		});
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			this.connectedPlayers[i].Connection.SendMessage(this.lobbyInitBuffer, SendType.Reliable);
			this.connectedPlayers[i].haveSentInit_hostonly = true;
		}
	}

	// Token: 0x06000AD6 RID: 2774 RVA: 0x000684AC File Offset: 0x000666AC
	public bool SendLobbyReadyRequest(LobbyReadyPacket packet)
	{
		NetworkTools.EncodeLobbyReadyPacket(ref this.lobbyReadyBuffer, (int)packet.color, (int)packet.team, (int)packet.ability1, (int)packet.ability2, (int)packet.ability3, packet.usesKeyboardAndMouse, packet.ownsFullGame > 0, packet.steamId);
		SteamConnection steamConnection = null;
		for (int i = 0; i < this.connectedPlayers.Count; i++)
		{
			if (this.currentLobby.IsOwnedBy(this.connectedPlayers[i].id))
			{
				steamConnection = this.connectedPlayers[i];
				break;
			}
		}
		if (steamConnection != null)
		{
			steamConnection.Connection.SendMessage(this.lobbyReadyBuffer, SendType.Reliable);
			return true;
		}
		return false;
	}

	// Token: 0x06000AD7 RID: 2775 RVA: 0x00068555 File Offset: 0x00066755
	private void OnLevelWasLoaded(int level)
	{
		this.networkClient = UnityEngine.Object.FindObjectOfType<Host>();
	}

	// Token: 0x06000AD8 RID: 2776 RVA: 0x00068564 File Offset: 0x00066764
	private void Update()
	{
		if (this.socket != null)
		{
			this.socket.Receive(2048);
		}
		SteamClient.RunCallbacks();
		if (this.connectedPlayers.Count == 0 && GameLobby.isOnlineGame && GameLobby.nrOfAbilities != Settings.Get().TrueNumberOfAbilities)
		{
			GameLobby.nrOfAbilities = Settings.Get().TrueNumberOfAbilities;
		}
		if (SteamManager.LocalPlayerIsLobbyOwner)
		{
			for (int i = 0; i < this.connectedPlayers.Count; i++)
			{
				if (this.connectedPlayers[i].Connected && !this.connectedPlayers[i].haveSentInit_hostonly)
				{
					NetworkTools.EncodeLobbyInit(ref this.lobbyInitBuffer, new LobbyInit
					{
						nrOfAbilites = (byte)Settings.Get().NumberOfAbilities,
						extraByte = 0
					});
					this.connectedPlayers[i].Connection.SendMessage(this.lobbyInitBuffer, SendType.Reliable);
					this.connectedPlayers[i].haveSentInit_hostonly = true;
					break;
				}
			}
		}
		for (int j = 0; j < this.recentlyJoinedLobbies.Count; j++)
		{
			if (this.recentlyJoinedLobbies[j].timeStamp < 0f)
			{
				bool flag = false;
				foreach (Friend friend in this.currentLobby.Members)
				{
					SteamId id = friend.Id;
					if (id.AccountId == (uint)this.recentlyJoinedLobbies[j].accId)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					SteamManager.LobbyOwnerRecord value = this.recentlyJoinedLobbies[j];
					value.timeStamp = Time.realtimeSinceStartup;
					this.recentlyJoinedLobbies[j] = value;
				}
			}
		}
		bool flag2 = SteamManager.currentlyInMatchmaking;
		if (SteamManager.currentlyLookingForPlayers && !SteamManager.currentlyInMatchmaking)
		{
			SteamManager.currentlyInMatchmaking = true;
			this.timeSinceMatchmakingStarted = 0.0;
			if (this.currentLobby.Owner.IsMe && !CharacterSelectHandler_online.hasMods)
			{
				this.StartMatchmaking(false);
				Debug.Log("doing a narrow search..");
			}
		}
		else if (!SteamManager.currentlyLookingForPlayers && SteamManager.currentlyInMatchmaking)
		{
			if (this.currentLobby.Owner.IsMe)
			{
				this.StopMatchmaking();
			}
			SteamManager.currentlyInMatchmaking = false;
		}
		if (SteamManager.currentlyInMatchmaking)
		{
			this.timeSinceMatchmakingStarted += (double)Time.deltaTime;
			if (this.timeSinceMatchmakingStarted > 30.0 && this.currentLobby.Owner.IsMe && !CharacterSelectHandler_online.hasMods)
			{
				this.StartMatchmaking(true);
				Debug.Log("doing an expanded search..");
				this.timeSinceMatchmakingStarted = 0.0;
			}
		}
	}

	// Token: 0x06000AD9 RID: 2777 RVA: 0x00068830 File Offset: 0x00066A30
	private void StopMatchmaking()
	{
		MonoBehaviour.print("Stopped Matchmaking..");
		this.currentLobby.SetFriendsOnly();
		if (GameLobby.isOnlineGame && !GameSession.inMenus)
		{
			this.currentLobby.SetJoinable(false);
			return;
		}
		this.currentLobby.SetJoinable(true);
	}

	// Token: 0x06000ADA RID: 2778 RVA: 0x0006887C File Offset: 0x00066A7C
	public void UpdateRecentLobbiesList()
	{
		float num = 59f;
		for (int i = this.recentlyJoinedLobbies.Count - 1; i >= 0; i--)
		{
			if (this.recentlyJoinedLobbies[i].timeStamp > 0f && Time.realtimeSinceStartup - this.recentlyJoinedLobbies[i].timeStamp > num)
			{
				this.recentlyJoinedLobbies.RemoveAt(i);
			}
		}
	}

	// Token: 0x06000ADB RID: 2779 RVA: 0x000688E8 File Offset: 0x00066AE8
	public void RegisterAllInLobbyAsRecentlyPlayed(Lobby lobby)
	{
		foreach (Friend friend in lobby.Members)
		{
			if (!friend.IsMe)
			{
				SteamId id = friend.Id;
				this.RegisterAsRecentlyPlayedWith(id.AccountId);
			}
		}
	}

	// Token: 0x06000ADC RID: 2780 RVA: 0x0006894C File Offset: 0x00066B4C
	public void RegisterAsRecentlyPlayedWith(uint u_accId)
	{
		for (int i = 0; i < this.recentlyJoinedLobbies.Count; i++)
		{
			if (this.recentlyJoinedLobbies[i].accId == (int)u_accId)
			{
				SteamManager.LobbyOwnerRecord value = this.recentlyJoinedLobbies[i];
				value.timeStamp = -1f;
				this.recentlyJoinedLobbies[i] = value;
				return;
			}
		}
		this.recentlyJoinedLobbies.Add(new SteamManager.LobbyOwnerRecord
		{
			accId = (int)u_accId,
			timeStamp = -1f
		});
	}

	// Token: 0x06000ADD RID: 2781 RVA: 0x000689D4 File Offset: 0x00066BD4
	public bool JoinedThisLobbyRecently(int accId)
	{
		for (int i = 0; i < this.recentlyJoinedLobbies.Count; i++)
		{
			if (this.recentlyJoinedLobbies[i].accId == accId)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000ADE RID: 2782 RVA: 0x00068A10 File Offset: 0x00066C10
	private Task<bool> FindAndJoinLobby(LobbyQuery query, bool widenSearch)
	{
		SteamManager.<FindAndJoinLobby>d__74 <FindAndJoinLobby>d__;
		<FindAndJoinLobby>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
		<FindAndJoinLobby>d__.<>4__this = this;
		<FindAndJoinLobby>d__.query = query;
		<FindAndJoinLobby>d__.widenSearch = widenSearch;
		<FindAndJoinLobby>d__.<>1__state = -1;
		<FindAndJoinLobby>d__.<>t__builder.Start<SteamManager.<FindAndJoinLobby>d__74>(ref <FindAndJoinLobby>d__);
		return <FindAndJoinLobby>d__.<>t__builder.Task;
	}

	// Token: 0x06000ADF RID: 2783 RVA: 0x00068A64 File Offset: 0x00066C64
	private Task<bool> FindAndMergeToYourLobby(LobbyQuery query, bool widenSearch)
	{
		SteamManager.<FindAndMergeToYourLobby>d__75 <FindAndMergeToYourLobby>d__;
		<FindAndMergeToYourLobby>d__.<>t__builder = AsyncTaskMethodBuilder<bool>.Create();
		<FindAndMergeToYourLobby>d__.<>4__this = this;
		<FindAndMergeToYourLobby>d__.query = query;
		<FindAndMergeToYourLobby>d__.widenSearch = widenSearch;
		<FindAndMergeToYourLobby>d__.<>1__state = -1;
		<FindAndMergeToYourLobby>d__.<>t__builder.Start<SteamManager.<FindAndMergeToYourLobby>d__75>(ref <FindAndMergeToYourLobby>d__);
		return <FindAndMergeToYourLobby>d__.<>t__builder.Task;
	}

	// Token: 0x06000AE0 RID: 2784 RVA: 0x00068AB7 File Offset: 0x00066CB7
	private void pauseMatchmaking()
	{
		this.timeSinceMatchmakingStarted = 22.0;
	}

	// Token: 0x06000AE1 RID: 2785 RVA: 0x00068AC8 File Offset: 0x00066CC8
	private void StartMatchmaking(bool widenSearch)
	{
		SteamManager.<StartMatchmaking>d__77 <StartMatchmaking>d__;
		<StartMatchmaking>d__.<>t__builder = AsyncVoidMethodBuilder.Create();
		<StartMatchmaking>d__.<>4__this = this;
		<StartMatchmaking>d__.widenSearch = widenSearch;
		<StartMatchmaking>d__.<>1__state = -1;
		<StartMatchmaking>d__.<>t__builder.Start<SteamManager.<StartMatchmaking>d__77>(ref <StartMatchmaking>d__);
	}

	// Token: 0x06000AE2 RID: 2786 RVA: 0x00068B08 File Offset: 0x00066D08
	public static void UpdateLobbyPublicFlag(Lobby lobby)
	{
		CharacterSelectHandler_online.CheckForMods();
		if (lobby.GetData("LFM") == "1")
		{
			if (CharacterSelectHandler_online.hasMods)
			{
				SteamManager.instance.LeaveLobby();
				ErrorHandlingTextDisconnect.SetMainMenuLogMessage("That wasn't a bug. Please disable your mods before using matchmaking");
			}
			SteamManager.currentlyLookingForPlayers = true;
			return;
		}
		SteamManager.currentlyLookingForPlayers = false;
	}

	// Token: 0x06000AE3 RID: 2787 RVA: 0x00068B5C File Offset: 0x00066D5C
	private static void ChangePlayerAbilites(Player player, byte ability1, byte ability2, byte ability3, int nrOfAbilities, NamedSpriteList abilityIcons)
	{
		player.Abilities.Clear();
		player.AbilityIcons.Clear();
		if (nrOfAbilities > 0)
		{
			player.Abilities.Add(abilityIcons.sprites[(int)ability1].associatedGameObject);
			player.AbilityIcons.Add(abilityIcons.sprites[(int)ability1].sprite);
		}
		if (nrOfAbilities > 1)
		{
			player.Abilities.Add(abilityIcons.sprites[(int)ability2].associatedGameObject);
			player.AbilityIcons.Add(abilityIcons.sprites[(int)ability2].sprite);
		}
		if (nrOfAbilities > 2)
		{
			player.Abilities.Add(abilityIcons.sprites[(int)ability3].associatedGameObject);
			player.AbilityIcons.Add(abilityIcons.sprites[(int)ability3].sprite);
		}
	}

	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x00068C3C File Offset: 0x00066E3C
	public NamedSpriteList abilityIcons
	{
		get
		{
			if (!this.dlc.HasDLC())
			{
				return this.abilityIconsDemo;
			}
			return this.abilityIconsFull;
		}
	}

	// Token: 0x06000AE5 RID: 2789 RVA: 0x00068C58 File Offset: 0x00066E58
	public static void ForceBacktoAbilitySelect_instant()
	{
		if (GameSession.inMenus)
		{
			return;
		}
		SteamManager.networkClientHandle.ClearClients();
		SteamManager.networkClientHandle.DeInit();
		if (!GameSessionHandler.HasGameEnded())
		{
			SteamManager steamManager = SteamManager.instance;
			if (steamManager != null)
			{
				Host host = steamManager.networkClient;
				if (host != null)
				{
					host.SaveReplay();
				}
			}
		}
		Updater.PreLevelLoad();
		CharacterStatsList.ForceBackToAbilitySelectImmediately();
	}

	// Token: 0x06000AE6 RID: 2790 RVA: 0x00068CB0 File Offset: 0x00066EB0
	public static void ForceBacktoAbilitySelect()
	{
		if (GameSession.inMenus)
		{
			return;
		}
		SteamManager.networkClientHandle.DeInit();
		if (!GameSessionHandler.HasGameEnded())
		{
			SteamManager steamManager = SteamManager.instance;
			if (steamManager != null)
			{
				Host host = steamManager.networkClient;
				if (host != null)
				{
					host.SaveReplay();
				}
			}
		}
		Updater.PreLevelLoad();
		if (!GameSessionHandler.GameIsPaused)
		{
			CharacterStatsList.ForceBackToAbilitySelectTransitionFade();
			return;
		}
		CharacterStatsList.ForceBackToAbilitySelect();
	}

	// Token: 0x06000AE7 RID: 2791 RVA: 0x00068D08 File Offset: 0x00066F08
	public static void ForceLoadNextLevel()
	{
		SteamManager.networkClientHandle.DeInit();
		StartRequestPacket startRequestPacket = SteamManager.startParameters;
		List<Player> list = PlayerHandler.Get().PlayerList();
		if (startRequestPacket.nrOfPlayers <= 1)
		{
			GameSessionHandler.LeaveGame(true, false);
			return;
		}
		for (int i = list.Count - 1; i >= 0; i--)
		{
			if (!list[i].IsLocalPlayer)
			{
				bool flag = false;
				for (int j = 0; j < SteamManager.instance.connectedPlayers.Count; j++)
				{
					if (SteamManager.instance.connectedPlayers[j].id == list[i].steamId)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					list.RemoveAt(i);
					Debug.Log("dropping player because they were disconnected");
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			switch (list[k].Id)
			{
			case 1:
				SteamManager.ChangePlayerAbilites(list[k], startRequestPacket.p1_ability1, startRequestPacket.p1_ability2, startRequestPacket.p1_ability3, (int)startRequestPacket.nrOfAbilites, SteamManager.instance.abilityIcons);
				break;
			case 2:
				SteamManager.ChangePlayerAbilites(list[k], startRequestPacket.p2_ability1, startRequestPacket.p2_ability2, startRequestPacket.p2_ability3, (int)startRequestPacket.nrOfAbilites, SteamManager.instance.abilityIcons);
				break;
			case 3:
				SteamManager.ChangePlayerAbilites(list[k], startRequestPacket.p3_ability1, startRequestPacket.p3_ability2, startRequestPacket.p3_ability3, (int)startRequestPacket.nrOfAbilites, SteamManager.instance.abilityIcons);
				break;
			case 4:
				SteamManager.ChangePlayerAbilites(list[k], startRequestPacket.p4_ability1, startRequestPacket.p4_ability2, startRequestPacket.p4_ability3, (int)startRequestPacket.nrOfAbilites, SteamManager.instance.abilityIcons);
				break;
			}
		}
		GameSession.SetCurrentLevel(startRequestPacket.currentLevel);
		if (!GameSessionHandler.GameIsPaused)
		{
			CharacterStatsList.ForceNextLevelImmediately();
			return;
		}
		CharacterStatsList.ForceNextLevelLoad();
	}

	// Token: 0x04000D79 RID: 3449
	public DLC dlc = new DLC();

	// Token: 0x04000D7A RID: 3450
	private uint appId = 1686940U;

	// Token: 0x04000D7B RID: 3451
	private SteamSocket socket;

	// Token: 0x04000D7C RID: 3452
	private bool earlyDestroy;

	// Token: 0x04000D7D RID: 3453
	private ulong lobbyToJoinOnStartup;

	// Token: 0x04000D7E RID: 3454
	private bool joinLobbyOnStartup;

	// Token: 0x04000D7F RID: 3455
	private static bool isJoiningAlobbyAtm;

	// Token: 0x04000D80 RID: 3456
	[HideInInspector]
	public Lobby currentLobby;

	// Token: 0x04000D81 RID: 3457
	public Host networkClient;

	// Token: 0x04000D82 RID: 3458
	public List<SteamConnection> connectedPlayers = new List<SteamConnection>();

	// Token: 0x04000D83 RID: 3459
	public static Host networkClientHandle;

	// Token: 0x04000D84 RID: 3460
	public int startFrameBuffer = 8;

	// Token: 0x04000D85 RID: 3461
	public bool checkForDesyncs;

	// Token: 0x04000D86 RID: 3462
	private float timeSinceLastStartRequest = 100000f;

	// Token: 0x04000D87 RID: 3463
	private byte[] replay_startRequestBuffer = new byte[105];

	// Token: 0x04000D88 RID: 3464
	private byte[] startRequestBuffer = new byte[105];

	// Token: 0x04000D89 RID: 3465
	private byte[] lobbyStateUpdateBuffer = new byte[3];

	// Token: 0x04000D8A RID: 3466
	private byte[] simpleLobbyStateUpdateBuffer = new byte[4];

	// Token: 0x04000D8B RID: 3467
	private byte[] lobbyReadyBuffer = new byte[15];

	// Token: 0x04000D8C RID: 3468
	private byte[] lobbyInitBuffer = new byte[2];

	// Token: 0x04000D8D RID: 3469
	private ushort nextStartGameSeq = 1;

	// Token: 0x04000D8E RID: 3470
	public static StartRequestPacket startParameters;

	// Token: 0x04000D8F RID: 3471
	public static SteamManager instance;

	// Token: 0x04000D90 RID: 3472
	private byte[] uiCommunicationBuffer = new byte[1];

	// Token: 0x04000D91 RID: 3473
	private const float timeBeforeReAutoReJoin = 30f;

	// Token: 0x04000D92 RID: 3474
	private List<SteamManager.LobbyOwnerRecord> recentlyJoinedLobbies = new List<SteamManager.LobbyOwnerRecord>();

	// Token: 0x04000D93 RID: 3475
	private double timeSinceMatchmakingStarted;

	// Token: 0x04000D94 RID: 3476
	private static bool currentlyInMatchmaking;

	// Token: 0x04000D95 RID: 3477
	public static bool currentlyLookingForPlayers;

	// Token: 0x04000D96 RID: 3478
	[SerializeField]
	private NamedSpriteList abilityIconsFull;

	// Token: 0x04000D97 RID: 3479
	[SerializeField]
	private NamedSpriteList abilityIconsDemo;

	// Token: 0x020001A7 RID: 423
	public struct LobbyOwnerRecord
	{
		// Token: 0x06000D51 RID: 3409 RVA: 0x000793CA File Offset: 0x000775CA
		public LobbyOwnerRecord(int accId, float timeStamp)
		{
			this.accId = accId;
			this.timeStamp = timeStamp;
		}

		// Token: 0x04001060 RID: 4192
		public int accId;

		// Token: 0x04001061 RID: 4193
		public float timeStamp;
	}
}
