using System;
using System.Collections.Generic;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x02000103 RID: 259
public class CharacterSelectHandler_online : MonoBehaviour
{
	// Token: 0x06000952 RID: 2386 RVA: 0x0005CDF5 File Offset: 0x0005AFF5
	public void HoverStartButton()
	{
		this.isHoveringStart = true;
		this.timeSinceHoverStart = 0f;
	}

	// Token: 0x06000953 RID: 2387 RVA: 0x0005CE09 File Offset: 0x0005B009
	public void DeHoverStartButton()
	{
		this.isHoveringStart = false;
		this.timeSinceHoverStart = Mathf.Min(this.timeSinceHoverStart, 1f / this.fadeSpeed);
	}

	// Token: 0x06000954 RID: 2388 RVA: 0x0005CE2F File Offset: 0x0005B02F
	public void ClickStartButton()
	{
		CharacterSelectHandler_online.TryStartGame(true);
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x0005CE37 File Offset: 0x0005B037
	public void HoverFindButton()
	{
		this.isHoveringFind = true;
		this.timeSinceHoverFind = 0f;
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x0005CE4B File Offset: 0x0005B04B
	public void DeHoverFindButton()
	{
		this.isHoveringFind = false;
		this.timeSinceHoverFind = Mathf.Min(this.timeSinceHoverFind, 1f / this.fadeSpeed);
	}

	// Token: 0x06000957 RID: 2391 RVA: 0x0005CE71 File Offset: 0x0005B071
	public void ClickFindButton()
	{
		if (this.CanClickFindPlayers())
		{
			CharacterSelectHandler_online.TryFindPlayers();
		}
	}

	// Token: 0x06000958 RID: 2392 RVA: 0x0005CE80 File Offset: 0x0005B080
	private bool CanClickFindPlayers()
	{
		return SteamClient.IsValid && SteamClient.IsLoggedOn && SteamManager.instance.currentLobby.Id != 0UL && SteamManager.instance.currentLobby.Owner.IsMe && !CharacterSelectHandler_online.hasMods;
	}

	// Token: 0x06000959 RID: 2393 RVA: 0x0005CED4 File Offset: 0x0005B0D4
	public static void TryFindPlayers()
	{
		if (!SteamManager.currentlyLookingForPlayers)
		{
			SteamManager.instance.currentLobby.SetData("LFM", "1");
			MonoBehaviour.print("finding players..");
		}
		else
		{
			SteamManager.instance.currentLobby.SetData("LFM", "0");
			MonoBehaviour.print("stopped looking for players");
		}
		if (CharacterSelectHandler_online.selfRef != null)
		{
			CharacterSelectHandler_online.selfRef.findPlayersText.enabled = !SteamManager.currentlyLookingForPlayers;
			CharacterSelectHandler_online.selfRef.findPlayersStopText.enabled = SteamManager.currentlyLookingForPlayers;
		}
	}

	// Token: 0x0600095A RID: 2394 RVA: 0x0005CF6C File Offset: 0x0005B16C
	public static void TryStartGame(bool errorSoundIfFail = true)
	{
		if (!CharacterSelectHandler_online.startButtonAvailable || !CharacterSelectHandler_online.allReadyForMoreThanOneFrame || CharacterSelectHandler_online.selfRef.isStartingAGame)
		{
			if (errorSoundIfFail)
			{
				bool flag = CharacterSelectHandler_online.startButtonAvailable;
			}
			return;
		}
		if (SteamManager.instance.currentLobby.IsOwnedBy(SteamClient.SteamId))
		{
			CharacterSelectHandler_online.selfRef.isStartingAGame = true;
			SteamManager.instance.HostGame(CharacterSelectHandler_online.selfRef.characterSelectBox.playerInit);
			CharacterSelectHandler_online.ForceStartGame(null);
			return;
		}
		SteamManager.instance.SendStartSuggest();
	}

	// Token: 0x0600095B RID: 2395 RVA: 0x0005CFE8 File Offset: 0x0005B1E8
	private static Player InitPlayer(int id, byte color, byte team, byte ability1, byte ability2, byte ability3, int nrOfAbilities, PlayerColors playerColors)
	{
		NamedSpriteList abilityIcons = SteamManager.instance.abilityIcons;
		Player player = new Player();
		player.Id = id;
		player.Color = playerColors.playerColors[(int)color].playerMaterial;
		player.Team = (int)team;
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
		player.IsLocalPlayer = false;
		return player;
	}

	// Token: 0x0600095C RID: 2396 RVA: 0x0005D0F0 File Offset: 0x0005B2F0
	public static void ForceStartGame(PlayerColors pcs = null)
	{
		if (pcs == null)
		{
			pcs = CharacterSelectHandler_online.selfRef.playerColors;
		}
		StartRequestPacket startParameters = SteamManager.startParameters;
		Updater.ReInit();
		List<Player> list = new List<Player>();
		Updater.InitSeed(startParameters.seed);
		int num = 0;
		if (startParameters.p1_ability1 != 0 && (int)startParameters.nrOfPlayers > num)
		{
			list.Add(CharacterSelectHandler_online.InitPlayer(1, startParameters.p1_color, startParameters.p1_team, startParameters.p1_ability1, startParameters.p1_ability2, startParameters.p1_ability3, (int)startParameters.nrOfAbilites, pcs));
			num++;
		}
		if (startParameters.p2_ability1 != 0 && (int)startParameters.nrOfPlayers > num)
		{
			list.Add(CharacterSelectHandler_online.InitPlayer(2, startParameters.p2_color, startParameters.p2_team, startParameters.p2_ability1, startParameters.p2_ability2, startParameters.p2_ability3, (int)startParameters.nrOfAbilites, pcs));
			num++;
		}
		if (startParameters.p3_ability1 != 0 && (int)startParameters.nrOfPlayers > num)
		{
			list.Add(CharacterSelectHandler_online.InitPlayer(3, startParameters.p3_color, startParameters.p3_team, startParameters.p3_ability1, startParameters.p3_ability2, startParameters.p3_ability3, (int)startParameters.nrOfAbilites, pcs));
			num++;
		}
		if (startParameters.p4_ability1 != 0 && (int)startParameters.nrOfPlayers > num)
		{
			list.Add(CharacterSelectHandler_online.InitPlayer(4, startParameters.p4_color, startParameters.p4_team, startParameters.p4_ability1, startParameters.p4_ability2, startParameters.p4_ability3, (int)startParameters.nrOfAbilites, pcs));
			num++;
		}
		Player player = null;
		if (GameLobby.isPlayingAReplay)
		{
			player = list[0];
		}
		else if (startParameters.p1_id == SteamClient.SteamId)
		{
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].Id == 1)
				{
					player = list[i];
					break;
				}
			}
		}
		else if (startParameters.p2_id == SteamClient.SteamId)
		{
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j].Id == 2)
				{
					player = list[j];
					break;
				}
			}
		}
		else if (startParameters.p3_id == SteamClient.SteamId)
		{
			for (int k = 0; k < list.Count; k++)
			{
				if (list[k].Id == 3)
				{
					player = list[k];
					break;
				}
			}
		}
		else if (startParameters.p4_id == SteamClient.SteamId)
		{
			for (int l = 0; l < list.Count; l++)
			{
				if (list[l].Id == 4)
				{
					player = list[l];
					break;
				}
			}
		}
		for (int m = 0; m < list.Count; m++)
		{
			switch (list[m].Id)
			{
			case 1:
				list[m].steamId = startParameters.p1_id;
				break;
			case 2:
				list[m].steamId = startParameters.p2_id;
				break;
			case 3:
				list[m].steamId = startParameters.p3_id;
				break;
			case 4:
				list[m].steamId = startParameters.p4_id;
				break;
			}
		}
		player.IsLocalPlayer = true;
		player.inputDevice = CharacterSelectHandler_online.localPlayerInit.inputDevice;
		player.UsesKeyboardAndMouse = CharacterSelectHandler_online.localPlayerInit.usesKeyboardMouse;
		player.CustomKeyBinding = CharacterSelectHandler_online.localPlayerInit.keybindOverride;
		CharacterSelectHandler_online.startButtonAvailable = false;
		PlayerHandler.Get().SetPlayerList(list);
		SteamManager.instance.StartHostedGame();
		AudioManager audioManager = AudioManager.Get();
		if (audioManager != null)
		{
			audioManager.Play("startGame");
		}
		GameSession.Init();
		if (GameLobby.isPlayingAReplay)
		{
			SceneManager.LoadScene((int)(startParameters.currentLevel + 6));
		}
		else
		{
			SceneManager.LoadScene("Level1");
		}
		if (!WinnerTriangleCanvas.HasBeenSpawned)
		{
			SceneManager.LoadScene("winnerTriangle", LoadSceneMode.Additive);
		}
	}

	// Token: 0x0600095D RID: 2397 RVA: 0x0005D4C4 File Offset: 0x0005B6C4
	public static void OnReadyUpReject()
	{
		MonoBehaviour.print("received ready up reject!");
		CharacterSelectHandler_online characterSelectHandler_online = CharacterSelectHandler_online.selfRef;
		bool flag;
		if (characterSelectHandler_online == null)
		{
			flag = false;
		}
		else
		{
			CharacterSelectBox characterSelectBox = characterSelectHandler_online.characterSelectBox;
			CharSelectMenu? charSelectMenu = (characterSelectBox != null) ? new CharSelectMenu?(characterSelectBox.menuState) : null;
			CharSelectMenu charSelectMenu2 = CharSelectMenu.ready;
			flag = (charSelectMenu.GetValueOrDefault() == charSelectMenu2 & charSelectMenu != null);
		}
		if (!flag)
		{
			CharacterSelectHandler_online characterSelectHandler_online2 = CharacterSelectHandler_online.selfRef;
			bool flag2;
			if (characterSelectHandler_online2 == null)
			{
				flag2 = false;
			}
			else
			{
				CharacterSelectBox characterSelectBox2 = characterSelectHandler_online2.characterSelectBox;
				CharSelectMenu? charSelectMenu = (characterSelectBox2 != null) ? new CharSelectMenu?(characterSelectBox2.menuState) : null;
				CharSelectMenu charSelectMenu2 = CharSelectMenu.trueReady;
				flag2 = (charSelectMenu.GetValueOrDefault() == charSelectMenu2 & charSelectMenu != null);
			}
			if (!flag2)
			{
				goto IL_A7;
			}
		}
		CharacterSelectHandler_online characterSelectHandler_online3 = CharacterSelectHandler_online.selfRef;
		if (characterSelectHandler_online3 != null)
		{
			CharacterSelectBox characterSelectBox3 = characterSelectHandler_online3.characterSelectBox;
			if (characterSelectBox3 != null)
			{
				characterSelectBox3.OnEnterSelect();
			}
		}
		IL_A7:
		CharacterSelectHandler_online.awaitingReadyResponse = false;
	}

	// Token: 0x0600095E RID: 2398 RVA: 0x0005D580 File Offset: 0x0005B780
	public static void OnLobbyInit()
	{
		CharacterSelectHandler_online characterSelectHandler_online = CharacterSelectHandler_online.selfRef;
		bool flag;
		if (characterSelectHandler_online == null)
		{
			flag = false;
		}
		else
		{
			CharacterSelectBox characterSelectBox = characterSelectHandler_online.characterSelectBox;
			CharSelectMenu? charSelectMenu = (characterSelectBox != null) ? new CharSelectMenu?(characterSelectBox.menuState) : null;
			CharSelectMenu charSelectMenu2 = CharSelectMenu.ready;
			flag = (charSelectMenu.GetValueOrDefault() == charSelectMenu2 & charSelectMenu != null);
		}
		if (!flag)
		{
			CharacterSelectHandler_online characterSelectHandler_online2 = CharacterSelectHandler_online.selfRef;
			bool flag2;
			if (characterSelectHandler_online2 == null)
			{
				flag2 = false;
			}
			else
			{
				CharacterSelectBox characterSelectBox2 = characterSelectHandler_online2.characterSelectBox;
				CharSelectMenu? charSelectMenu = (characterSelectBox2 != null) ? new CharSelectMenu?(characterSelectBox2.menuState) : null;
				CharSelectMenu charSelectMenu2 = CharSelectMenu.trueReady;
				flag2 = (charSelectMenu.GetValueOrDefault() == charSelectMenu2 & charSelectMenu != null);
			}
			if (!flag2)
			{
				goto IL_9D;
			}
		}
		CharacterSelectHandler_online characterSelectHandler_online3 = CharacterSelectHandler_online.selfRef;
		if (characterSelectHandler_online3 != null)
		{
			CharacterSelectBox characterSelectBox3 = characterSelectHandler_online3.characterSelectBox;
			if (characterSelectBox3 != null)
			{
				characterSelectBox3.OnEnterSelect();
			}
		}
		IL_9D:
		CharacterSelectHandler_online.awaitingReadyResponse = false;
	}

	// Token: 0x0600095F RID: 2399 RVA: 0x0005D630 File Offset: 0x0005B830
	public static void OnReadyUpAccept(LobbyReadyPacket lrp)
	{
		if (lrp.steamId != SteamClient.SteamId)
		{
			return;
		}
		CharacterSelectHandler_online.awaitingReadyResponse = false;
		CharacterSelectHandler_online.selfRef.characterSelectBox.menuState = CharSelectMenu.trueReady;
		CharacterSelectHandler_online.localPlayerInit = CharacterSelectHandler_online.selfRef.characterSelectBox.playerInit;
		MonoBehaviour.print("received a readyup accept packet");
	}

	// Token: 0x06000960 RID: 2400 RVA: 0x0005D684 File Offset: 0x0005B884
	public static void CancelLocalReady()
	{
		SteamManager.instance.BroadcastNoLongerReady();
		if (CharacterSelectHandler_online.selfRef != null && CharacterSelectHandler_online.selfRef.characterSelectBox.currentGamePad != null)
		{
			CharacterSelectHandler_online.selfRef.DeHoverStartButton();
			CharacterSelectHandler_online.selfRef.DeHoverFindButton();
		}
	}

	// Token: 0x06000961 RID: 2401 RVA: 0x0005D6C4 File Offset: 0x0005B8C4
	public static bool IsLocalPlayerReady()
	{
		CharacterSelectHandler_online characterSelectHandler_online = CharacterSelectHandler_online.selfRef;
		if (characterSelectHandler_online == null)
		{
			return false;
		}
		CharacterSelectBox characterSelectBox = characterSelectHandler_online.characterSelectBox;
		CharSelectMenu? charSelectMenu = (characterSelectBox != null) ? new CharSelectMenu?(characterSelectBox.menuState) : null;
		CharSelectMenu charSelectMenu2 = CharSelectMenu.trueReady;
		return charSelectMenu.GetValueOrDefault() == charSelectMenu2 & charSelectMenu != null;
	}

	// Token: 0x06000962 RID: 2402 RVA: 0x0005D710 File Offset: 0x0005B910
	public static bool IsColorTaken(int playerColor, bool includeLocalChoice = false)
	{
		List<SteamConnection> connectedPlayers = SteamManager.instance.connectedPlayers;
		for (int i = 0; i < connectedPlayers.Count; i++)
		{
			if (connectedPlayers[i].lobby_isReady && connectedPlayers[i].lobby_color == playerColor)
			{
				return true;
			}
		}
		return includeLocalChoice && (CharacterSelectHandler_online.selfRef != null && CharacterSelectHandler_online.selfRef.characterSelectBox != null && CharacterSelectHandler_online.selfRef.characterSelectBox.menuState == CharSelectMenu.trueReady) && CharacterSelectHandler_online.selfRef.characterSelectBox.playerInit.color == playerColor;
	}

	// Token: 0x06000963 RID: 2403 RVA: 0x0005D7A7 File Offset: 0x0005B9A7
	public static void StopWaitingForLobbyReadyUpResponse()
	{
		CharacterSelectHandler_online.awaitingReadyResponse = false;
	}

	// Token: 0x06000964 RID: 2404 RVA: 0x0005D7B0 File Offset: 0x0005B9B0
	private void Awake()
	{
		Application.targetFrameRate = 300;
		GameLobby.isOnlineGame = true;
		CharacterSelectHandler_online.startButtonAvailable = false;
		CharacterSelectHandler_online.selfRef = this;
		for (int i = 0; i < CharacterSelectBox.occupiedRectangles.Length; i++)
		{
			CharacterSelectBox.occupiedRectangles[i] = false;
		}
		for (int j = 0; j < CharacterSelectBox.deviceIds.Length; j++)
		{
			CharacterSelectBox.deviceIds[j] = 0;
		}
		this.characterSelectBox.UseskeyboardMouse = false;
		this.characterSelectBox.currentGamePad = null;
		CharacterSelectBox.keyboardMouseIsOccupied = false;
		for (int k = 0; k < this.loadingCircles.Length; k++)
		{
			this.loadingCircles[k].enabled = false;
		}
		if (CharacterSelectHandler_online.selfRef != null)
		{
			CharacterSelectHandler_online.selfRef.findPlayersText.enabled = !SteamManager.currentlyLookingForPlayers;
			CharacterSelectHandler_online.selfRef.findPlayersStopText.enabled = SteamManager.currentlyLookingForPlayers;
		}
	}

	// Token: 0x06000965 RID: 2405 RVA: 0x0005D884 File Offset: 0x0005BA84
	public static void CheckForMods()
	{
		GameObject gameObject = GameObject.Find("BepInEx_Manager");
		if (!(gameObject != null))
		{
			CharacterSelectHandler_online.hasMods = false;
			return;
		}
		if (gameObject.GetComponents(typeof(Component)).Length > CharacterSelectHandler_online.clientSideMods_you_can_increment_this_to_enable_matchmaking_for_your_mods__please_dont_use_it_to_cheat_thats_really_cringe_especially_if_its_desyncing_others___you_didnt_even_win_on_your_opponents_screen___I_cannot_imagine_a_sadder_existence + 1)
		{
			CharacterSelectHandler_online.hasMods = true;
			return;
		}
		CharacterSelectHandler_online.hasMods = false;
	}

	// Token: 0x06000966 RID: 2406 RVA: 0x0005D8D4 File Offset: 0x0005BAD4
	private void Start()
	{
		CharacterSelectHandler_online.CheckForMods();
		GameLobby.isOnlineGame = true;
		this.isStartingAGame = false;
		if (SteamManager.instance.currentLobby.IsOwnedBy(SteamClient.SteamId))
		{
			this.characterSelectBox.selectables[1].Select(0);
		}
		else
		{
			for (byte b = 1; b < 4; b += 1)
			{
				bool flag = false;
				for (int i = 0; i < SteamManager.instance.connectedPlayers.Count; i++)
				{
					SteamConnection steamConnection = SteamManager.instance.connectedPlayers[i];
					flag |= (steamConnection.lobby_team == b);
				}
				if (!flag)
				{
					this.characterSelectBox.selectables[1].Select((int)b);
					break;
				}
			}
		}
		this.LoadPreviousChoices();
		AudioManager audioManager = AudioManager.Get();
		if (audioManager != null)
		{
			audioManager.OnEnteredMenus();
		}
		Updater.PreLevelLoad();
		GameSession.inMenus = true;
		if (GameLobby.isOnlineGame && SteamManager.LocalPlayerIsLobbyOwner)
		{
			SteamManager.instance.currentLobby.SetJoinable(true);
		}
		this.startButton.AnimateIn();
		this.findPlayersButton.AnimateIn();
	}

	// Token: 0x06000967 RID: 2407 RVA: 0x0005D9DC File Offset: 0x0005BBDC
	private void LoadPreviousChoices()
	{
		List<Player> list = PlayerHandler.Get().PlayerList();
		if (list.Count == 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			Player player = list[i];
			if (player.IsLocalPlayer)
			{
				this.characterSelectBox.SetToPlayerChoices(player);
				return;
			}
		}
	}

	// Token: 0x06000968 RID: 2408 RVA: 0x0005DA2B File Offset: 0x0005BC2B
	public static void SetTeamColor(int colorId)
	{
		if (CharacterSelectHandler_online.selfRef != null)
		{
			TeamSelector component = CharacterSelectHandler_online.selfRef.characterSelectBox.selectables[1].GetComponent<TeamSelector>();
			if (component == null)
			{
				return;
			}
			component.Select(colorId);
		}
	}

	// Token: 0x06000969 RID: 2409 RVA: 0x0005DA60 File Offset: 0x0005BC60
	private void Update()
	{
		List<SteamConnection> connectedPlayers = SteamManager.instance.connectedPlayers;
		for (int i = 0; i < connectedPlayers.Count; i++)
		{
			bool flag = false;
			if (connectedPlayers[i].Connected)
			{
				for (int j = 0; j < this.networkPlayerBoxes.Length; j++)
				{
					if (connectedPlayers[i] == this.networkPlayerBoxes[j].connectedPlayer && this.networkPlayerBoxes[j].connectedPlayer.Connected)
					{
						flag = true;
					}
				}
			}
			else
			{
				flag = true;
			}
			if (!flag)
			{
				for (int k = 0; k < this.networkPlayerBoxes.Length; k++)
				{
					if (!this.networkPlayerBoxes[k].isVisible)
					{
						this.networkPlayerBoxes[k].Init(connectedPlayers[i]);
						break;
					}
				}
			}
		}
		this.timeSinceLastBroadcast += Time.deltaTime;
		if (this.characterSelectBox.menuState == CharSelectMenu.select && this.timeSinceLastBroadcast > 1f / this.maxBroadcastsPerSecond)
		{
			SteamManager.instance.BroadcastLobbyStateUpdate(new LobbyStateUpdate
			{
				color = (byte)this.characterSelectBox.playerInit.color,
				team = (byte)this.characterSelectBox.playerInit.team,
				isReady = 0
			});
			this.timeSinceLastBroadcast = 0f;
		}
		else if (this.characterSelectBox.menuState == CharSelectMenu.trueReady && this.timeSinceLastBroadcast > 2f / this.maxBroadcastsPerSecond)
		{
			SteamManager.instance.BroadcastLobbyStateUpdate(new LobbyStateUpdate
			{
				color = (byte)this.characterSelectBox.playerInit.color,
				team = (byte)this.characterSelectBox.playerInit.team,
				isReady = 1
			});
			this.timeSinceLastBroadcast = 0f;
		}
		if (this.characterSelectBox.menuState == CharSelectMenu.ready && !CharacterSelectHandler_online.awaitingReadyResponse)
		{
			PlayerInit playerInit = this.characterSelectBox.playerInit;
			LobbyReadyPacket packet = new LobbyReadyPacket
			{
				ability1 = (byte)playerInit.ability0,
				ability2 = (byte)playerInit.ability1,
				ability3 = (byte)playerInit.ability2,
				color = (byte)playerInit.color,
				team = (byte)playerInit.team,
				usesKeyboardAndMouse = (this.characterSelectBox.UseskeyboardMouse ? 1 : 0),
				ownsFullGame = (SteamManager.instance.dlc.HasDLC() ? 1 : 0),
				steamId = SteamClient.SteamId
			};
			if (SteamManager.instance.currentLobby.IsOwnedBy(SteamClient.SteamId))
			{
				CharacterSelectHandler_online.localPlayerInit = CharacterSelectHandler_online.selfRef.characterSelectBox.playerInit;
				SteamManager.instance.BroadcastLobbyReadyPacket(packet);
				CharacterSelectHandler_online.selfRef.characterSelectBox.menuState = CharSelectMenu.trueReady;
				CharacterSelectHandler_online.awaitingReadyResponse = false;
			}
			else
			{
				SteamManager.instance.SendLobbyReadyRequest(packet);
				CharacterSelectHandler_online.awaitingReadyResponse = true;
			}
		}
		if (!SteamManager.currentlyLookingForPlayers || this.goingBackOperation != null)
		{
			for (int l = 0; l < this.loadingCircles.Length; l++)
			{
				this.loadingCircles[l].enabled = false;
			}
		}
		else
		{
			for (int m = 0; m < this.loadingCircles.Length; m++)
			{
				this.loadingCircles[m].enabled = !this.networkPlayerBoxes[m].isVisible;
				if (this.loadingCircles[m].enabled)
				{
					this.loadingCircles[m].rectTransform.eulerAngles += new Vector3(0f, 0f, this.loadingCircleRotationSpeed * 200f * Time.deltaTime);
				}
			}
		}
		if (CharacterSelectHandler_online.selfRef != null)
		{
			CharacterSelectHandler_online.selfRef.findPlayersText.enabled = !SteamManager.currentlyLookingForPlayers;
			CharacterSelectHandler_online.selfRef.findPlayersStopText.enabled = SteamManager.currentlyLookingForPlayers;
		}
		if (this.goingBackOperation != null)
		{
			this.timeSinceBacking += Time.deltaTime;
			if (this.timeSinceBacking >= this.BackDelay)
			{
				this.goingBackOperation.allowSceneActivation = true;
				return;
			}
			float animateOutSpeed = this.AnimateOutSpeed;
			float deltaTime = Time.deltaTime;
			if (this.timeSinceBacking > this.animateOutDelays[0])
			{
				RectTransform component = this.characterSelectBox.GetComponent<RectTransform>();
				component.anchoredPosition += (component.anchoredPosition - this.center).normalized * this.AnimateOutSpeed * this.timeSinceBacking;
			}
			return;
		}
		else
		{
			Keyboard current = Keyboard.current;
			bool flag2 = false;
			foreach (Gamepad gamepad in Gamepad.all)
			{
				bool flag3 = true;
				for (int n = 0; n < CharacterSelectBox.deviceIds.Length; n++)
				{
					flag3 &= (CharacterSelectBox.deviceIds[n] != gamepad.deviceId);
				}
				if (flag3 && gamepad.selectButton.wasPressedThisFrame)
				{
					flag2 = true;
				}
			}
			if (this.characterSelectBox.currentGamePad != null && (this.characterSelectBox.menuState == CharSelectMenu.ready || this.characterSelectBox.menuState == CharSelectMenu.trueReady) && (this.prevMenuState == CharSelectMenu.ready || this.prevMenuState == CharSelectMenu.trueReady))
			{
				Gamepad currentGamePad = this.characterSelectBox.currentGamePad;
				if (!this.isHoveringFind && !this.isHoveringStart)
				{
					this.HoverFindButton();
					this.selectedStartButton = false;
				}
				if (currentGamePad.startButton.wasPressedThisFrame || currentGamePad.aButton.wasPressedThisFrame)
				{
					if (this.selectedStartButton)
					{
						this.ClickStartButton();
					}
					else
					{
						this.ClickFindButton();
					}
				}
				if (currentGamePad.leftStick.right.wasPressedThisFrame || currentGamePad.dpad.right.wasPressedThisFrame || currentGamePad.leftStick.left.wasPressedThisFrame || currentGamePad.dpad.left.wasPressedThisFrame)
				{
					this.selectedStartButton = !this.selectedStartButton;
					if (this.selectedStartButton)
					{
						this.HoverStartButton();
						this.DeHoverFindButton();
					}
					else
					{
						this.HoverFindButton();
						this.DeHoverStartButton();
					}
				}
			}
			bool flag4 = !CharacterSelectBox.keyboardMouseIsOccupied && (current.escapeKey.wasPressedThisFrame || current.backspaceKey.wasPressedThisFrame);
			if (flag2 || flag4)
			{
				PlayerHandler.Get().SetPlayerList(new List<Player>());
				this.goingBackOperation = SceneManager.LoadSceneAsync("MainMenu");
				AudioManager audioManager = AudioManager.Get();
				if (audioManager != null)
				{
					audioManager.Play("return");
				}
				AudioManager audioManager2 = AudioManager.Get();
				if (audioManager2 != null)
				{
					audioManager2.Play("menuWhoosh2");
				}
				this.goingBackOperation.allowSceneActivation = false;
				this.startButton.AnimateOut();
				this.findPlayersButton.AnimateOut();
				for (int num = 0; num < this.networkPlayerBoxes.Length; num++)
				{
					if (this.networkPlayerBoxes[num].isVisible)
					{
						this.networkPlayerBoxes[num].AnimateOut();
					}
				}
				this.characterSelectBox.enabled = false;
				return;
			}
			bool flag5 = CharacterSelectHandler_online.startButtonAvailable;
			bool flag6 = false;
			bool flag7 = true;
			bool flag8 = false;
			if (this.characterSelectBox.menuState == CharSelectMenu.trueReady)
			{
				flag8 = true;
			}
			else if (this.characterSelectBox.menuState == CharSelectMenu.select || this.characterSelectBox.menuState == CharSelectMenu.abilityGrid)
			{
				flag7 = false;
			}
			for (int num2 = 0; num2 < connectedPlayers.Count; num2++)
			{
				SteamConnection steamConnection = connectedPlayers[num2];
				if (steamConnection.lobby_isReady)
				{
					flag8 = true;
				}
				else
				{
					flag7 = false;
				}
				for (int num3 = 0; num3 < connectedPlayers.Count; num3++)
				{
					SteamConnection steamConnection2 = connectedPlayers[num3];
					if (num2 != num3 && steamConnection.lobby_isReady && steamConnection2.lobby_isReady && steamConnection.lobby_team != steamConnection2.lobby_team)
					{
						flag6 = true;
					}
				}
				if (steamConnection.lobby_isReady && this.characterSelectBox.menuState == CharSelectMenu.trueReady && (int)steamConnection.lobby_team != this.characterSelectBox.playerInit.team)
				{
					flag6 = true;
				}
			}
			bool flag9 = this.characterSelectBox.menuState == CharSelectMenu.ready || this.characterSelectBox.menuState == CharSelectMenu.trueReady;
			if (flag7 && flag8 && flag6 && flag9)
			{
				if (!CharacterSelectHandler_online.startButtonAvailable)
				{
					CharacterSelectHandler_online.startButtonAvailable = true;
				}
			}
			else
			{
				if (CharacterSelectHandler_online.startButtonAvailable)
				{
					CharacterSelectHandler_online.startButtonAvailable = false;
				}
				CharacterSelectHandler_online.allReadyForMoreThanOneFrame = false;
			}
			if (CharacterSelectHandler_online.startButtonAvailable && flag5)
			{
				CharacterSelectHandler_online.allReadyForMoreThanOneFrame = true;
			}
			float t = this.timeSinceHoverStart * this.fadeSpeed;
			if (this.isHoveringStart)
			{
				this.timeSinceHoverStart += Time.deltaTime;
			}
			else
			{
				this.timeSinceHoverStart -= Time.deltaTime;
			}
			if (CharacterSelectHandler_online.startButtonAvailable)
			{
				this.startText.color = Color.Lerp(this.darkBlue, Color.white, t);
				this.startBorder.color = Color.Lerp(this.blue, this.orange, t);
			}
			else
			{
				this.startText.color = Color.Lerp(this.disabledDarkBlue, this.disabledWhite, t);
				this.startBorder.color = Color.Lerp(this.disabledBlue, this.disabledOrange, t);
			}
			float t2 = this.timeSinceHoverFind * this.fadeSpeed;
			if (this.isHoveringFind)
			{
				this.timeSinceHoverFind += Time.deltaTime;
			}
			else
			{
				this.timeSinceHoverFind -= Time.deltaTime;
			}
			if (this.CanClickFindPlayers())
			{
				this.findPlayersText.color = Color.Lerp(this.darkBlue, Color.white, t2);
				this.findPlayersStopText.color = Color.Lerp(this.darkBlue, Color.white, t2);
				this.findPlayersBorder.color = Color.Lerp(this.blue, this.orange, t2);
			}
			else
			{
				this.findPlayersText.color = Color.Lerp(this.disabledDarkBlue, this.disabledWhite, t2);
				this.findPlayersStopText.color = Color.Lerp(this.disabledDarkBlue, Color.white, t2);
				this.findPlayersBorder.color = Color.Lerp(this.disabledBlue, this.disabledOrange, t2);
			}
			this.prevMenuState = this.characterSelectBox.menuState;
			return;
		}
	}

	// Token: 0x04000BBD RID: 3005
	public CharacterSelectBox characterSelectBox;

	// Token: 0x04000BBE RID: 3006
	public CSBox_online[] networkPlayerBoxes;

	// Token: 0x04000BBF RID: 3007
	public Image[] loadingCircles;

	// Token: 0x04000BC0 RID: 3008
	public TextMeshProUGUI startText;

	// Token: 0x04000BC1 RID: 3009
	public Image startBorder;

	// Token: 0x04000BC2 RID: 3010
	public AnimateInOutUI startButton;

	// Token: 0x04000BC3 RID: 3011
	public AnimateInOutUI findPlayersButton;

	// Token: 0x04000BC4 RID: 3012
	public TextMeshProUGUI findPlayersText;

	// Token: 0x04000BC5 RID: 3013
	public TextMeshProUGUI findPlayersStopText;

	// Token: 0x04000BC6 RID: 3014
	public Image findPlayersBorder;

	// Token: 0x04000BC7 RID: 3015
	public Color blue;

	// Token: 0x04000BC8 RID: 3016
	public Color darkBlue;

	// Token: 0x04000BC9 RID: 3017
	public Color orange;

	// Token: 0x04000BCA RID: 3018
	public Color disabledBlue;

	// Token: 0x04000BCB RID: 3019
	public Color disabledDarkBlue;

	// Token: 0x04000BCC RID: 3020
	public Color disabledOrange;

	// Token: 0x04000BCD RID: 3021
	public Color disabledWhite;

	// Token: 0x04000BCE RID: 3022
	public PlayerColors playerColors;

	// Token: 0x04000BCF RID: 3023
	public static PlayerInit localPlayerInit;

	// Token: 0x04000BD0 RID: 3024
	public static bool startButtonAvailable;

	// Token: 0x04000BD1 RID: 3025
	private bool isStartingAGame;

	// Token: 0x04000BD2 RID: 3026
	private static CharacterSelectHandler_online selfRef;

	// Token: 0x04000BD3 RID: 3027
	private static bool awaitingReadyResponse;

	// Token: 0x04000BD4 RID: 3028
	public static bool hasMods;

	// Token: 0x04000BD5 RID: 3029
	public static int clientSideMods_you_can_increment_this_to_enable_matchmaking_for_your_mods__please_dont_use_it_to_cheat_thats_really_cringe_especially_if_its_desyncing_others___you_didnt_even_win_on_your_opponents_screen___I_cannot_imagine_a_sadder_existence;

	// Token: 0x04000BD6 RID: 3030
	private static bool allReadyForMoreThanOneFrame;

	// Token: 0x04000BD7 RID: 3031
	public float AnimateOutSpeed = 1f;

	// Token: 0x04000BD8 RID: 3032
	public float BackDelay = 0.4f;

	// Token: 0x04000BD9 RID: 3033
	public Vector2 center;

	// Token: 0x04000BDA RID: 3034
	private AsyncOperation goingBackOperation;

	// Token: 0x04000BDB RID: 3035
	private float timeSinceBacking;

	// Token: 0x04000BDC RID: 3036
	private RectTransform rectTransform;

	// Token: 0x04000BDD RID: 3037
	[SerializeField]
	private float[] animateOutDelays;

	// Token: 0x04000BDE RID: 3038
	public float maxBroadcastsPerSecond = 10f;

	// Token: 0x04000BDF RID: 3039
	private float timeSinceLastBroadcast = 100000f;

	// Token: 0x04000BE0 RID: 3040
	private bool selectedStartButton = true;

	// Token: 0x04000BE1 RID: 3041
	private CharSelectMenu prevMenuState;

	// Token: 0x04000BE2 RID: 3042
	public float loadingCircleRotationSpeed;

	// Token: 0x04000BE3 RID: 3043
	public float fadeSpeed = 10f;

	// Token: 0x04000BE4 RID: 3044
	private float timeSinceHoverStart;

	// Token: 0x04000BE5 RID: 3045
	private bool isHoveringStart;

	// Token: 0x04000BE6 RID: 3046
	private float timeSinceHoverFind;

	// Token: 0x04000BE7 RID: 3047
	private bool isHoveringFind;
}
