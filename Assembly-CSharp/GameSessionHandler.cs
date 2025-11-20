using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Token: 0x020000A2 RID: 162
public class GameSessionHandler : MonoUpdatable
{
	// Token: 0x06000606 RID: 1542 RVA: 0x00042580 File Offset: 0x00040780
	public static void LeaveGame(bool abandonLobbyEntirely, bool sendOthersBackToAbilitySelect = false)
	{
		SteamManager instance = SteamManager.instance;
		if (instance != null)
		{
			Host networkClient = instance.networkClient;
			if (networkClient != null)
			{
				networkClient.SaveReplay();
			}
		}
		if (!abandonLobbyEntirely && SteamManager.LocalPlayerIsLobbyOwner)
		{
			SteamManager.instance.currentLobby.SetData("LFM", "0");
		}
		if (abandonLobbyEntirely)
		{
			SteamManager.instance.BroadcastCloseCurrentGame();
		}
		else if (sendOthersBackToAbilitySelect)
		{
			SteamManager.instance.BroadcastBacktoAbilityCommand_instant();
		}
		if (GameLobby.isOnlineGame && SteamManager.LocalPlayerIsLobbyOwner)
		{
			SteamManager.instance.currentLobby.SetJoinable(true);
		}
		SteamManager.instance.LeaveLobby();
		Host networkClientHandle = SteamManager.networkClientHandle;
		if (networkClientHandle != null)
		{
			networkClientHandle.ClearClients();
		}
		Host networkClientHandle2 = SteamManager.networkClientHandle;
		if (networkClientHandle2 != null)
		{
			networkClientHandle2.DeInit();
		}
		AudioManager.Get().Play("return");
		if (SceneManager.GetActiveScene().buildIndex < 6)
		{
			return;
		}
		if (GameSessionHandler.selfRef != null)
		{
			GameSessionHandler.selfRef.gameOver = false;
			GameSessionHandler.selfRef.transitionFade.gameObject.SetActive(true);
			CircleBG.TimeSpentInMenus = 0f;
			GameObject gameObject = GameSessionHandler.selfRef.winnerTriangle;
			if (gameObject != null)
			{
				gameObject.SetActive(false);
			}
			GameObject gameObject2 = GameSessionHandler.selfRef.winnerTriangleCanvas;
			if (gameObject2 != null)
			{
				gameObject2.SetActive(false);
			}
			for (int i = 0; i < PlayerHandler.Get().PlayerList().Count; i++)
			{
				PlayerHandler.Get().PlayerList()[i].Position = Vec2.zero;
				PlayerHandler.Get().PlayerList()[i].Scale = Fix.One;
			}
			if (GameSessionHandler.selfRef.SceneLoad != null)
			{
				GameSessionHandler.selfRef.SceneLoad.allowSceneActivation = false;
			}
		}
		InputUpdater.PauseAllRumble();
		if (GameLobby.isOnlineGame)
		{
			PlayerHandler.Get().PlayerList().Clear();
		}
		Updater.PreLevelLoad();
		SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
		Updater.PostLevelLoad();
	}

	// Token: 0x06000607 RID: 1543 RVA: 0x00042754 File Offset: 0x00040954
	private void Awake()
	{
		Shader.SetGlobalFloat("_Timestop01", 1f);
		Constants.leveltype = this.levelType;
		Updater.RegisterUpdatable(this);
		GameSessionHandler.SuddenDeathInProgress = false;
		this.grounds = this.Level.transform.root.GetComponentsInChildren<StickyRoundedRectangle>();
		this.startPositions = new Vec2[this.grounds.Length];
		this.targetPositions = new Vec2[this.grounds.Length];
		this.startRotations = new Fix[this.grounds.Length];
		this.randomDelay = new Fix[this.grounds.Length];
		GameSessionHandler.playerSpawns_readonly = this.teamSpawns;
		for (int i = 0; i < this.grounds.Length; i++)
		{
			if (!(this.grounds[i] == null) && !this.grounds[i].IsDestroyed)
			{
				FixTransform component = this.grounds[i].GetComponent<FixTransform>();
				this.targetPositions[i] = component.serializedPosition;
				this.startRotations[i] = component.serializedRotation;
				this.startPositions[i] = this.targetPositions[i] + Vec2.NormalizedSafe(this.targetPositions[i] + Vec2.up * (Fix)20f) * this.levelAnimationRadius;
				component.position = this.startPositions[i];
				component.rotation = this.startRotations[i];
			}
		}
	}

	// Token: 0x06000608 RID: 1544 RVA: 0x000428E0 File Offset: 0x00040AE0
	public override void Init()
	{
		GameSessionHandler.selfRef = this;
		for (int i = 0; i < this.grounds.Length; i++)
		{
			if (!(this.grounds[i] == null) && !this.grounds[i].IsDestroyed)
			{
				this.grounds[i].GetComponent<BoplBody>().GetComponent<DPhysicsRoundedRect>().enabled = false;
				FixTransform component = this.grounds[i].GetComponent<FixTransform>();
				AnimateVelocity component2 = this.grounds[i].ThisGameObject().GetComponent<AnimateVelocity>();
				component2.Initialize(this.startPositions[i], this.startRotations[i]);
				component2.enabled = false;
				component.rotation = this.startRotations[i];
				component.position = this.startPositions[i];
				this.randomDelay[i] = Updater.RandomFix(Fix.Zero, Fix.One) * this.MaxRandomDelay;
			}
		}
		PlayerHandler.Get().ResetForNextStage();
		this.gameInProgress = false;
		for (int j = 0; j < PlayerHandler.Get().PlayerList().Count; j++)
		{
			PlayerHandler.Get().PlayerList()[j].isProtectedFromTimeStop = false;
		}
		GameTime.PlayerTimeScale = Fix.One;
		GameSessionHandler.GameIsPaused = false;
		AchievementHandler.OnStartedAGame();
		this.StartSpawnPlayersRoutine();
		this.StartAnimateInLevelRoutine();
	}

	// Token: 0x06000609 RID: 1545 RVA: 0x00042A37 File Offset: 0x00040C37
	public static bool HasGameEnded()
	{
		return !(GameSessionHandler.selfRef == null) && !GameSessionHandler.selfRef.gameInProgress;
	}

	// Token: 0x0600060A RID: 1546 RVA: 0x00042A55 File Offset: 0x00040C55
	public static void EndGameImmediately()
	{
		if (GameSessionHandler.selfRef != null && GameSessionHandler.selfRef.gameInProgress)
		{
			GameSessionHandler gameSessionHandler = GameSessionHandler.selfRef;
			if (gameSessionHandler == null)
			{
				return;
			}
			gameSessionHandler.DeclareGameUndecided(PlayerHandler.Get().PlayerList());
		}
	}

	// Token: 0x0600060B RID: 1547 RVA: 0x00042A8C File Offset: 0x00040C8C
	private int[] DifferentTeams()
	{
		int num = PlayerHandler.Get().NumberOfTeams();
		List<Player> list = PlayerHandler.Get().PlayerList();
		int[] array = new int[num];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = -1;
		}
		int num2 = 0;
		for (int j = 0; j < list.Count; j++)
		{
			bool flag = false;
			for (int k = 0; k < array.Length; k++)
			{
				flag |= (list[j].Team == array[k]);
			}
			if (!flag)
			{
				array[num2] = list[j].Team;
				num2++;
			}
		}
		Array.Sort<int>(array);
		return array;
	}

	// Token: 0x0600060C RID: 1548 RVA: 0x00042B2C File Offset: 0x00040D2C
	private void SpawnPlayers()
	{
		this.gameInProgress = true;
		List<Player> list = PlayerHandler.Get().PlayerList();
		this.slimeControllers = new SlimeController[list.Count];
		int[] array = new int[4];
		int[] array2 = this.DifferentTeams();
		List<InputUpdater> list2 = new List<InputUpdater>();
		for (int i = 0; i < list.Count; i++)
		{
			int num = Array.IndexOf<int>(array2, list[i].Team);
			list[i].playersAndClonesStillAlive = 1;
			Vec2 pos;
			if (array[num] == 0)
			{
				pos = this.teamSpawns[num];
			}
			else if (array[list[i].Team] == 1)
			{
				pos = this.teamSpawns[num] - new Vec2(this.teammateSpawnSpacing, this.teammateSpawnSpacing * (Fix)0.5);
			}
			else
			{
				pos = this.teamSpawns[num] + new Vec2(this.teammateSpawnSpacing, -this.teammateSpawnSpacing * (Fix)0.5);
			}
			array[num]++;
			this.slimeControllers[i] = FixTransform.InstantiateFixed<SlimeController>(this.PlayerPrefab, pos);
			this.slimeControllers[i].playerNumber = list[i].Id;
			this.slimeControllers[i].transform.SetParent(this.playerSpawnsRoot.transform);
			this.slimeControllers[i].GetPlayerSprite().sprite = null;
			this.slimeControllers[i].GetPlayerSprite().material = list[i].Color;
			List<AbilityMonoBehaviour> list3 = new List<AbilityMonoBehaviour>();
			list[i].CurrentAbilities = new List<GameObject>();
			bool flag = false;
			bool flag2 = true;
			for (int j = 0; j < list[i].Abilities.Count; j++)
			{
				if (list[i].Abilities[j].GetComponent<RandomAbility>() == null)
				{
					flag2 = false;
				}
			}
			for (int k = 0; k < list[i].Abilities.Count; k++)
			{
				RandomAbility component = list[i].Abilities[k].GetComponent<RandomAbility>();
				if (component != null)
				{
					NamedSprite randomAbilityPrefab = RandomAbility.GetRandomAbilityPrefab(component.abilityIcons, component.abilityIcons_demo);
					flag |= randomAbilityPrefab.isOffensiveAbility;
					if (flag2 && !flag && k == list[i].Abilities.Count - 1)
					{
						randomAbilityPrefab = RandomAbility.GetRandomAbilityPrefab(component.abilityIcons, component.abilityIcons_demo);
					}
					list[i].AbilityIcons[k] = randomAbilityPrefab.sprite;
					GameObject gameObject = FixTransform.InstantiateFixed(randomAbilityPrefab.associatedGameObject, Vec2.zero);
					gameObject.SetActive(false);
					list[i].CurrentAbilities.Add(gameObject);
					list3.Add(gameObject.GetComponent<AbilityMonoBehaviour>());
				}
				else
				{
					GameObject gameObject2 = FixTransform.InstantiateFixed(list[i].Abilities[k], Vec2.zero);
					gameObject2.SetActive(false);
					list[i].CurrentAbilities.Add(gameObject2);
					list3.Add(gameObject2.GetComponent<AbilityMonoBehaviour>());
				}
			}
			this.slimeControllers[i].abilities = list3;
			AbilityReadyIndicator[] array3 = new AbilityReadyIndicator[3];
			for (int l = 0; l < 3; l++)
			{
				array3[l] = UnityEngine.Object.Instantiate<GameObject>(this.AbilityReadyIndicators[l], this.playerSpawnsRoot.transform).GetComponent<AbilityReadyIndicator>();
				array3[l].Init();
				array3[l].SetColor(this.teamColors.teamColors[list[i].Team].fill);
				array3[l].GetComponent<FollowTransform>().Leader = this.slimeControllers[i].transform;
				array3[l].gameObject.SetActive(false);
				if (l < list[i].AbilityIcons.Count)
				{
					array3[l].SetSprite(list[i].AbilityIcons[l], true);
				}
			}
			this.slimeControllers[i].AbilityReadyIndicators = array3;
			this.gameOver = false;
			if (list[i].IsLocalPlayer)
			{
				InputUpdater inputUpdater = UnityEngine.Object.Instantiate<InputUpdater>(this.InputUpdaterPrefab);
				PlayerInput component2 = inputUpdater.GetComponent<PlayerInput>();
				inputUpdater.Claim(list[i].Id);
				inputUpdater.Init(list[i].Id);
				component2.neverAutoSwitchControlSchemes = true;
				component2.ActivateInput();
				list2.Add(inputUpdater);
			}
		}
	}

	// Token: 0x0600060D RID: 1549 RVA: 0x00042FF4 File Offset: 0x000411F4
	private void StartSpawnPlayersRoutine()
	{
		List<Player> list = PlayerHandler.Get().PlayerList();
		for (int i = 0; i < list.Count; i++)
		{
			list[i].WonThisRound = false;
			list[i].KillsAtStartOfRound = list[i].Kills;
			list[i].CauseOfDeath = CauseOfDeath.NotDeadYet;
		}
		AudioManager audioManager = AudioManager.Get();
		if (audioManager != null)
		{
			audioManager.Play("go");
		}
		AudioManager audioManager2 = AudioManager.Get();
		if (audioManager2 != null)
		{
			audioManager2.OnMatchStarted();
		}
		GameSession.inMenus = false;
		this.playerInitRoutine.Delay(this.timeBeforeTwo);
		this.playerInitRoutine.Function(new Action(this.SpawnPlayers));
		this.playerInitRoutine.Delay(this.timeBeforeGO);
		this.playerInitRoutine.Function(new Action(this.prepareWinnerTriangle));
	}

	// Token: 0x0600060E RID: 1550 RVA: 0x000430CC File Offset: 0x000412CC
	private void prepareWinnerTriangle()
	{
		if (!this.winnerTriangle)
		{
			this.winnerTriangleCanvas = WinnerTriangleCanvas.instance.gameObject;
			this.winnerTriangle = WinnerTriangleCanvas.instance.charStatsList.transform.parent.gameObject;
			this.winnerTriangleCanvas.SetActive(false);
		}
	}

	// Token: 0x1700006E RID: 110
	// (get) Token: 0x0600060F RID: 1551 RVA: 0x00043121 File Offset: 0x00041321
	// (set) Token: 0x06000610 RID: 1552 RVA: 0x00043128 File Offset: 0x00041328
	public static bool SuddenDeathInProgress { get; private set; }

	// Token: 0x06000611 RID: 1553 RVA: 0x00043130 File Offset: 0x00041330
	public static void LoadNextLevelScene()
	{
		if (GameLobby.isPlayingAReplay)
		{
			Host.goToNextReplay = true;
			return;
		}
		Updater.PreLevelLoad();
		InputUpdater.PauseAllRumble();
		List<Player> list = PlayerHandler.Get().PlayerList();
		for (int i = 0; i < list.Count; i++)
		{
			list[i].Position = Vec2.zero;
			list[i].stillAliveThisRound = true;
			list[i].ignoreAllInputs = false;
			list[i].timesHitByBlinkgunThisRound = 0;
			list[i].InSparkShot = false;
			list[i].isInvisible = false;
			list[i].playersEatenCountThisRound = 0;
			list[i].RumbleState = Rumble.None;
			list[i].timeSpentInvisible = Fix.Zero;
			list[i].Scale = Fix.One;
			list[i].RespawnPositions.Clear();
		}
		if (GameLobby.isOnlineGame)
		{
			Updater.InitSeed(SteamManager.startParameters.seed);
		}
		BlackHole.OnNewLevel();
		Rope.ropeNumber = 0U;
		SceneManager.LoadScene((int)(6 + GameSession.CurrentLevel()), LoadSceneMode.Single);
		if (GameLobby.isOnlineGame)
		{
			SteamManager instance = SteamManager.instance;
			if (instance != null)
			{
				instance.networkClient.ReInit();
			}
		}
		Updater.PostLevelLoad();
	}

	// Token: 0x06000612 RID: 1554 RVA: 0x00043268 File Offset: 0x00041468
	public static void InstantlyLoadAbilitySelectScene()
	{
		GameSessionHandler.selfRef.gameOver = false;
		AudioManager.Get().Play("return");
		InputUpdater.PauseAllRumble();
		GameSession.inMenus = true;
		CircleBG.TimeSpentInMenus = 0f;
		GameSessionHandler.selfRef.SceneLoad = null;
		if (SteamManager.instance.currentLobby.Owner.IsMe)
		{
			SteamManager.instance.currentLobby.SetJoinable(true);
		}
		if (GameLobby.isOnlineGame)
		{
			SceneManager.LoadScene("ChSelect_online");
			return;
		}
		SceneManager.LoadScene("CharacterSelect");
	}

	// Token: 0x06000613 RID: 1555 RVA: 0x000432F8 File Offset: 0x000414F8
	public static void LoadAbilitySelectScene()
	{
		GameSessionHandler.selfRef.gameOver = false;
		AudioManager.Get().Play("return");
		GameSessionHandler.selfRef.transitionFade.gameObject.SetActive(true);
		if (GameLobby.isOnlineGame)
		{
			GameSessionHandler.selfRef.SceneLoad = SceneManager.LoadSceneAsync("ChSelect_online", LoadSceneMode.Single);
		}
		else
		{
			GameSessionHandler.selfRef.SceneLoad = SceneManager.LoadSceneAsync("CharacterSelect", LoadSceneMode.Single);
		}
		InputUpdater.PauseAllRumble();
		CircleBG.TimeSpentInMenus = 0f;
		GameSessionHandler.selfRef.SceneLoad.allowSceneActivation = false;
	}

	// Token: 0x06000614 RID: 1556 RVA: 0x00043388 File Offset: 0x00041588
	private void Update()
	{
		if (this.SceneLoad != null)
		{
			if (this.transitionFade.IsDone && !this.SceneLoad.allowSceneActivation)
			{
				GameObject gameObject = this.winnerTriangle;
				if (gameObject != null)
				{
					gameObject.SetActive(false);
				}
				GameObject gameObject2 = this.winnerTriangleCanvas;
				if (gameObject2 != null)
				{
					gameObject2.SetActive(false);
				}
				Updater.PreLevelLoad();
				this.SceneLoad.allowSceneActivation = true;
				Updater.PostLevelLoad();
				for (int i = 0; i < PlayerHandler.Get().PlayerList().Count; i++)
				{
					PlayerHandler.Get().PlayerList()[i].Position = Vec2.zero;
					PlayerHandler.Get().PlayerList()[i].Scale = Fix.One;
				}
			}
			return;
		}
	}

	// Token: 0x06000615 RID: 1557 RVA: 0x0004344C File Offset: 0x0004164C
	public override void UpdateSim(Fix SimDeltaTime)
	{
		this.levelAnimationRoutine.Update(SimDeltaTime);
		this.playerInitRoutine.Update(SimDeltaTime);
		if (this.gameOver)
		{
			this.timeSinceGameOver += SimDeltaTime;
		}
		else
		{
			this.timeSinceGameOver = Fix.Zero;
		}
		List<Player> list = PlayerHandler.Get().PlayerList();
		if (!GameSessionHandler.SuddenDeathInProgress && this.gameInProgress && Updater.SimTimeSinceLevelLoaded > this.TimeBeforeSuddenDeath)
		{
			this.ActivateSuddenDeath(true);
		}
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].IsAlive)
			{
				num++;
			}
		}
		if (this.gameInProgress)
		{
			int num2 = PlayerHandler.Get().TeamsLeft();
			if (PlayerHandler.Get().NumberOfPlayers() == 1 && num == 0)
			{
				this.gameInProgress = false;
				this.WinGame(PlayerHandler.Get().PlayerList()[0].Team);
				return;
			}
			if (PlayerHandler.Get().NumberOfPlayers() > 1 && num2 == 1)
			{
				this.gameInProgress = false;
				for (int j = 0; j < list.Count; j++)
				{
					if (list[j].IsAlive)
					{
						this.WinGame(list[j].Team);
						return;
					}
				}
				return;
			}
			if (PlayerHandler.Get().NumberOfPlayers() > 1 && num2 == 0)
			{
				this.gameInProgress = false;
				this.DeclareGameUndecided(list);
			}
		}
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x000435A8 File Offset: 0x000417A8
	private void DeclareGameUndecided(List<Player> playerList)
	{
		AudioManager audioManager = AudioManager.Get();
		if (audioManager != null)
		{
			audioManager.OnMatchEnded(true);
		}
		this.gameInProgress = false;
		AchievementHandler.OnRoundEnded();
		this.ActivateSuddenDeath(false);
		long num = 0L;
		for (int i = 0; i < playerList.Count; i++)
		{
			if (num < playerList[i].TimestampWhenKilled)
			{
				num = playerList[i].TimestampWhenKilled;
			}
		}
		for (int j = 0; j < playerList.Count; j++)
		{
			if (num == playerList[j].TimestampWhenKilled)
			{
				playerList[j].IsMostRecentWinner = true;
			}
			else
			{
				playerList[j].IsMostRecentWinner = false;
			}
		}
		for (int k = 0; k < playerList.Count; k++)
		{
			if (playerList[k].IsMostRecentWinner)
			{
				for (int l = 0; l < playerList.Count; l++)
				{
					if (playerList[k].Team == playerList[l].Team)
					{
						playerList[l].IsMostRecentWinner = true;
					}
				}
			}
		}
		bool flag = true;
		for (int m = 0; m < playerList.Count; m++)
		{
			if (!playerList[m].IsMostRecentWinner)
			{
				flag = false;
			}
		}
		if (flag && PlayerHandler.Get().NumberOfPlayers() == 4)
		{
			AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.HaveAGameEndInA4personDraw);
		}
		for (int n = 0; n < playerList.Count; n++)
		{
			if (playerList[n].IsMostRecentWinner)
			{
				playerList[n].WinAGame();
			}
		}
		AchievementHandler.CheckAchievementsOnWinRound();
		this.prepareNextlevel();
		if (!this.winnerTriangle)
		{
			this.winnerTriangleCanvas = WinnerTriangleCanvas.instance.gameObject;
			this.winnerTriangle = WinnerTriangleCanvas.instance.charStatsList.transform.parent.gameObject;
		}
		this.playerInitRoutine.Delay(this.DelayBeforeNextLevelInput - (Fix)2L);
		this.playerInitRoutine.Function(new Action(this.ActivateWinnerTriangle));
	}

	// Token: 0x06000617 RID: 1559 RVA: 0x00043793 File Offset: 0x00041993
	private void ActivateSuddenDeath(bool activate)
	{
		GameSessionHandler.SuddenDeathInProgress = activate;
		if (activate)
		{
			AudioManager audioManager = AudioManager.Get();
			if (audioManager != null)
			{
				audioManager.suddenDeathMusicShift();
			}
			GameSessionHandler.SuddenDeathTimeStamp = Updater.SimTimeSinceLevelLoaded;
		}
	}

	// Token: 0x06000618 RID: 1560 RVA: 0x000437B8 File Offset: 0x000419B8
	private void prepareNextlevel()
	{
		this.gameInProgress = false;
		this.gameOver = true;
		if (!GameLobby.isOnlineGame || SteamManager.LocalPlayerIsLobbyOwner)
		{
			GameSession.RandomBagLevel();
		}
	}

	// Token: 0x06000619 RID: 1561 RVA: 0x000437DC File Offset: 0x000419DC
	private void ActivateWinnerTriangle()
	{
		for (int i = 0; i < PlayerHandler.Get().PlayerList().Count; i++)
		{
			PlayerHandler.Get().PlayerList()[i].isProtectedFromTimeStop = false;
		}
		GameTime.PlayerTimeScale = Fix.Zero;
		GameSessionHandler.GameIsPaused = true;
		this.levelAnimationRoutine.Function(new Action(this.AnimateOutLevel));
		this.winnerTriangle.SetActive(false);
		this.winnerTriangleCanvas.SetActive(false);
		this.winnerTriangle.SetActive(true);
		this.winnerTriangleCanvas.SetActive(true);
	}

	// Token: 0x0600061A RID: 1562 RVA: 0x00043870 File Offset: 0x00041A70
	public void DisableWinnerTriangleIfActive()
	{
		this.winnerTriangle.SetActive(false);
		this.winnerTriangleCanvas.SetActive(false);
	}

	// Token: 0x0600061B RID: 1563 RVA: 0x0004388C File Offset: 0x00041A8C
	private void WinGame(int team)
	{
		AudioManager audioManager = AudioManager.Get();
		if (audioManager != null)
		{
			audioManager.OnMatchEnded(false);
		}
		this.ActivateSuddenDeath(false);
		for (int i = 0; i < PlayerHandler.Get().PlayerList().Count; i++)
		{
			PlayerHandler.Get().PlayerList()[i].IsMostRecentWinner = false;
		}
		for (int j = 0; j < PlayerHandler.Get().PlayerList().Count; j++)
		{
			Player player = PlayerHandler.Get().PlayerList()[j];
			if (player.Team == team)
			{
				player.WinAGame();
			}
		}
		AchievementHandler.CheckAchievementsOnWinRound();
		AchievementHandler.OnRoundEnded();
		this.prepareNextlevel();
		if (!this.winnerTriangle)
		{
			this.winnerTriangleCanvas = WinnerTriangleCanvas.instance.gameObject;
			this.winnerTriangle = WinnerTriangleCanvas.instance.charStatsList.transform.parent.gameObject;
		}
		this.playerInitRoutine.Delay(this.DelayBeforeNextLevelInput - (Fix)2L);
		this.playerInitRoutine.Function(new Action(this.ActivateWinnerTriangle));
	}

	// Token: 0x0600061C RID: 1564 RVA: 0x0004399C File Offset: 0x00041B9C
	private Fix animateIn(Fix start, Fix end, Fix value)
	{
		Fix y = this.AnimateInOut.Evaluate(value);
		return end * y + start * (Fix.One - y);
	}

	// Token: 0x0600061D RID: 1565 RVA: 0x000439D4 File Offset: 0x00041BD4
	private Fix animateOut(Fix start, Fix end, Fix value)
	{
		Fix y = this.AnimateOut.Evaluate(value);
		return end * y + start * (Fix.One - y);
	}

	// Token: 0x0600061E RID: 1566 RVA: 0x00043A0C File Offset: 0x00041C0C
	private bool AnimateInLoop(Fix dTime)
	{
		bool flag = true;
		this._t += dTime / this.LevelAnimationTime;
		for (int i = 0; i < this.grounds.Length; i++)
		{
			if (this.grounds[i] == null || this.grounds[i].IsDestroyed)
			{
				this._playedArrivalSound[i] = true;
			}
			else
			{
				FixTransform component = this.grounds[i].GetComponent<FixTransform>();
				if (this._t < Fix.One + this.randomDelay[i])
				{
					flag = false;
				}
				if (this._t > this.blockAnimateInDelay_constantDelayFactor + this.randomDelay[i] && !this._playedArrivalSound[i])
				{
					AudioManager audioManager = AudioManager.Get();
					if (audioManager != null)
					{
						audioManager.PlayPrefixWithInterrupts("easeInBlock");
					}
					this._playedArrivalSound[i] = true;
				}
				component.position = new Vec2
				{
					x = this.animateIn(this.startPositions[i].x, this.targetPositions[i].x, this._t - this.randomDelay[i]),
					y = this.animateIn(this.startPositions[i].y, this.targetPositions[i].y, this._t - this.randomDelay[i])
				};
			}
		}
		return !flag;
	}

	// Token: 0x0600061F RID: 1567 RVA: 0x00043B9C File Offset: 0x00041D9C
	private bool AnimateOutLoop(Fix dTime)
	{
		bool flag = true;
		this._t += dTime / this.LevelAnimationTime;
		for (int i = 0; i < this.grounds.Length; i++)
		{
			if (!(this.grounds[i] == null) && !this.grounds[i].IsDestroyed)
			{
				FixTransform component = this.grounds[i].GetComponent<FixTransform>();
				if (this._t < Fix.One + this.randomDelay[i])
				{
					flag = false;
				}
				if (this._t > this.blockAnimateOutDelay_constantDelayFactor + this.randomDelay[i] && !this._playedArrivalSound[i])
				{
					AudioManager audioManager = AudioManager.Get();
					if (audioManager != null)
					{
						audioManager.PlayPrefixWithInterrupts("easeInBlock");
					}
					this._playedArrivalSound[i] = true;
				}
				component.position = new Vec2
				{
					x = this.animateOut(this.targetPositions[i].x, this.startPositions[i].x, this._t - this.randomDelay[i]),
					y = this.animateOut(this.targetPositions[i].y, this.startPositions[i].y, this._t - this.randomDelay[i])
				};
			}
		}
		return !flag;
	}

	// Token: 0x06000620 RID: 1568 RVA: 0x00043D24 File Offset: 0x00041F24
	private void StartAnimateInLevelRoutine()
	{
		this.levelAnimationRoutine.Delay((Fix)0.1f);
		this._playedArrivalSound = new bool[this.grounds.Length];
		this._t = this.startProgressOfAnimateInGrounds;
		this.levelAnimationRoutine.WhileLoop(new Func<Fix, bool>(this.AnimateInLoop));
		this.levelAnimationRoutine.Function(delegate
		{
			for (int i = 0; i < this.grounds.Length; i++)
			{
				if (!(this.grounds[i] == null) && !this.grounds[i].IsDestroyed)
				{
					AnimateVelocity component = this.grounds[i].ThisGameObject().GetComponent<AnimateVelocity>();
					bool homeIsMovable = component.HomeIsMovable;
					component.HomeIsMovable = true;
					component.HomePosition = this.targetPositions[i];
					component.HomeIsMovable = homeIsMovable;
					component.enabled = true;
					this.grounds[i].GetComponent<DPhysicsRoundedRect>().enabled = true;
					this.grounds[i].UpdateBounds();
				}
			}
		});
	}

	// Token: 0x06000621 RID: 1569 RVA: 0x00043D94 File Offset: 0x00041F94
	private void AnimateOutLevel()
	{
		UnityEngine.Object.FindObjectOfType<PlayerAverageCamera>().enabled = false;
		for (int i = 0; i < this.grounds.Length; i++)
		{
			if (!(this.grounds[i] == null) && !this.grounds[i].IsDestroyed)
			{
				AnimateVelocity component = this.grounds[i].ThisGameObject().GetComponent<AnimateVelocity>();
				if (component != null)
				{
					component.enabled = false;
				}
			}
		}
		for (int j = 0; j < this.startPositions.Length; j++)
		{
			if (!(this.grounds[j] == null) && !this.grounds[j].IsDestroyed)
			{
				this.targetPositions[j] = this.grounds[j].GetComponent<FixTransform>().position;
			}
		}
		for (int k = 0; k < this._playedArrivalSound.Length; k++)
		{
			this._playedArrivalSound[k] = false;
		}
		this._t = this.startProgressOfAnimateInGrounds;
		this.levelAnimationRoutine.WhileLoop(new Func<Fix, bool>(this.AnimateOutLoop));
	}

	// Token: 0x06000622 RID: 1570 RVA: 0x00043E90 File Offset: 0x00042090
	private void OnDrawGizmos()
	{
		Vec2 vec = new Vec2(this.teammateSpawnSpacing, this.teammateSpawnSpacing * (Fix)0.5);
		this.DrawCross(this.teamSpawns[0] - vec, Color.blue);
		this.DrawCross(this.teamSpawns[1] - vec, Color.red);
		this.DrawCross(this.teamSpawns[2] - vec, Color.green);
		this.DrawCross(this.teamSpawns[3] - vec, Color.magenta);
		vec.y = -vec.y;
		this.DrawCross(this.teamSpawns[0] + vec, Color.blue);
		this.DrawCross(this.teamSpawns[1] + vec, Color.red);
		this.DrawCross(this.teamSpawns[2] + vec, Color.green);
		this.DrawCross(this.teamSpawns[3] + vec, Color.magenta);
		this.DrawCross(this.teamSpawns[0], Color.blue);
		this.DrawCross(this.teamSpawns[1], Color.red);
		this.DrawCross(this.teamSpawns[2], Color.green);
		this.DrawCross(this.teamSpawns[3], Color.magenta);
	}

	// Token: 0x06000623 RID: 1571 RVA: 0x0004401C File Offset: 0x0004221C
	private void DrawCross(Vec2 fpos, Color col)
	{
		float num = 1f;
		Vector2 vector = (Vector2)fpos;
		Vector2 v = new Vector2(vector.x - num, vector.y);
		Vector2 v2 = new Vector2(vector.x + num, vector.y);
		Debug.DrawLine(v, v2, col);
		Vector2 v3 = new Vector2(vector.x, vector.y - num);
		v2 = new Vector2(vector.x, vector.y + num);
		Debug.DrawLine(v3, v2, col);
	}

	// Token: 0x040007B9 RID: 1977
	public TeamColors teamColors;

	// Token: 0x040007BA RID: 1978
	public SlimeController PlayerPrefab;

	// Token: 0x040007BB RID: 1979
	public InputUpdater InputUpdaterPrefab;

	// Token: 0x040007BC RID: 1980
	private SlimeController[] slimeControllers;

	// Token: 0x040007BD RID: 1981
	public Vec2[] teamSpawns = new Vec2[4];

	// Token: 0x040007BE RID: 1982
	public Fix teammateSpawnSpacing = Fix.One;

	// Token: 0x040007BF RID: 1983
	public List<GameObject> AbilityReadyIndicators;

	// Token: 0x040007C0 RID: 1984
	public GameObject playerSpawnsRoot;

	// Token: 0x040007C1 RID: 1985
	private StickyRoundedRectangle[] grounds;

	// Token: 0x040007C2 RID: 1986
	private Vec2[] targetPositions;

	// Token: 0x040007C3 RID: 1987
	private Vec2[] startPositions;

	// Token: 0x040007C4 RID: 1988
	public LevelType levelType;

	// Token: 0x040007C5 RID: 1989
	private Fix[] randomDelay;

	// Token: 0x040007C6 RID: 1990
	private Fix[] startRotations;

	// Token: 0x040007C7 RID: 1991
	public Fix levelAnimationRadius;

	// Token: 0x040007C8 RID: 1992
	public Fix MaxRandomDelay;

	// Token: 0x040007C9 RID: 1993
	public GameObject Level;

	// Token: 0x040007CA RID: 1994
	public static Vec2[] playerSpawns_readonly;

	// Token: 0x040007CB RID: 1995
	private static GameSessionHandler selfRef;

	// Token: 0x040007CC RID: 1996
	private RoutineQueue playerInitRoutine = new RoutineQueue();

	// Token: 0x040007CD RID: 1997
	private RoutineQueue levelAnimationRoutine = new RoutineQueue();

	// Token: 0x040007CE RID: 1998
	public Fix timeBeforeGO = (Fix)2.5f;

	// Token: 0x040007CF RID: 1999
	public Fix timeBeforeTwo = (Fix)1f;

	// Token: 0x040007D0 RID: 2000
	public string musicTrack;

	// Token: 0x040007D1 RID: 2001
	private GameObject winnerTriangle;

	// Token: 0x040007D2 RID: 2002
	private GameObject winnerTriangleCanvas;

	// Token: 0x040007D3 RID: 2003
	private Fix timeSinceGameOver;

	// Token: 0x040007D4 RID: 2004
	public Fix DelayBeforeNextLevelInput = (Fix)4L;

	// Token: 0x040007D6 RID: 2006
	public static bool GameIsPaused;

	// Token: 0x040007D7 RID: 2007
	public Fix TimeBeforeSuddenDeath = (Fix)120f;

	// Token: 0x040007D8 RID: 2008
	public static Fix SuddenDeathTimeStamp;

	// Token: 0x040007D9 RID: 2009
	private bool gameOver;

	// Token: 0x040007DA RID: 2010
	private bool gameInProgress;

	// Token: 0x040007DB RID: 2011
	private AsyncOperation SceneLoad;

	// Token: 0x040007DC RID: 2012
	public AlphaFade transitionFade;

	// Token: 0x040007DD RID: 2013
	public AnimationCurveFixed AnimateInOut;

	// Token: 0x040007DE RID: 2014
	public AnimationCurveFixed AnimateOut;

	// Token: 0x040007DF RID: 2015
	public Fix LevelAnimationTime;

	// Token: 0x040007E0 RID: 2016
	private bool[] _playedArrivalSound;

	// Token: 0x040007E1 RID: 2017
	private Fix _t;

	// Token: 0x040007E2 RID: 2018
	public Fix blockAnimateInDelay_constantDelayFactor = Fix.Zero;

	// Token: 0x040007E3 RID: 2019
	public Fix blockAnimateOutDelay_constantDelayFactor = (Fix)0.3f;

	// Token: 0x040007E4 RID: 2020
	public Fix startProgressOfAnimateInGrounds = (Fix)0.5f;
}
