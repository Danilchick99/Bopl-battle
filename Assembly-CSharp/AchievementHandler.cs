using System;
using System.Collections.Generic;
using BoplFixedMath;
using Steamworks;
using Steamworks.Data;
using UnityEngine;

// Token: 0x0200002C RID: 44
public class AchievementHandler : MonoBehaviour
{
	// Token: 0x0600013F RID: 319 RVA: 0x0000E300 File Offset: 0x0000C500
	public static void InitializeAchievements()
	{
		if (AchievementHandler.isInitialized)
		{
			return;
		}
		AchievementHandler.isInitialized = true;
		foreach (Achievement achievement in SteamUserStats.Achievements)
		{
			for (int i = 0; i < AchievementHandler.achievementNames.Length; i++)
			{
				if (AchievementHandler.achievementNames[i].Equals(achievement.Identifier))
				{
					AchievementHandler.isAchieved[i] = achievement.State;
					AchievementHandler.achievements[i] = achievement;
				}
			}
		}
	}

	// Token: 0x06000140 RID: 320 RVA: 0x0000E394 File Offset: 0x0000C594
	public static void TryAwardAchievement(AchievementHandler.AchievementEnum achievement)
	{
		if (!AchievementHandler.isAchieved[(int)achievement] && SteamManager.instance.dlc.HasDLC() && !GameLobby.isPlayingAReplay)
		{
			AchievementHandler.achievements[(int)achievement].Trigger(true);
			AchievementHandler.isAchieved[(int)achievement] = true;
		}
	}

	// Token: 0x06000141 RID: 321 RVA: 0x0000E3D1 File Offset: 0x0000C5D1
	public static bool IsAchieved(AchievementHandler.AchievementEnum achievement)
	{
		return AchievementHandler.isAchieved[(int)achievement];
	}

	// Token: 0x06000142 RID: 322 RVA: 0x0000E3DA File Offset: 0x0000C5DA
	private void Awake()
	{
		AchievementHandler.instance = this;
	}

	// Token: 0x06000143 RID: 323 RVA: 0x0000E3E4 File Offset: 0x0000C5E4
	private void Start()
	{
		if (this.isTestStage)
		{
			AchievementHandler.InitializeAchievements();
		}
		this.timeSinceTimeStopEnded = 10000000f;
		if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.WinAGameWithoutDoingAnything))
		{
			PlayerHandler playerHandler = PlayerHandler.Get();
			this.inputProfiles = new Player.InputProfile[playerHandler.PlayerList().Count];
			this.playerIsAfk = new bool[playerHandler.PlayerList().Count];
			for (int i = 0; i < playerHandler.PlayerList().Count; i++)
			{
				this.inputProfiles[i] = new Player.InputProfile();
				this.inputProfiles[i].UsesMouse = playerHandler.PlayerList()[i].GetRawInputProfile().UsesMouse;
				this.playerIsAfk[i] = true;
			}
		}
	}

	// Token: 0x06000144 RID: 324 RVA: 0x0000E498 File Offset: 0x0000C698
	private void onStartedAGame()
	{
		PlayerHandler playerHandler = PlayerHandler.Get();
		List<Player> list = playerHandler.PlayerList();
		if (playerHandler.NumberOfTeams() <= 1)
		{
			return;
		}
		if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.PlayAGameWhereEveryoneOnlyPickedBlinkGuns))
		{
			bool flag = true;
			for (int i = 0; i < list.Count; i++)
			{
				List<Sprite> list2 = list[i].AbilityIcons;
				if (list2.Count != 3)
				{
					flag = false;
				}
				for (int j = 0; j < list2.Count; j++)
				{
					if (list2[j] == null || !(this.abilityIcons.sprites[this.abilityIcons.IndexOf(list2[j])].name == "Blink gun"))
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.PlayAGameWhereEveryoneOnlyPickedBlinkGuns);
			}
		}
		if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.PlayAGameWhereEveryPlayerSelectedOnlyRANDOM))
		{
			bool flag2 = true;
			for (int k = 0; k < list.Count; k++)
			{
				List<Sprite> list3 = list[k].AbilityIcons;
				List<GameObject> abilities = list[k].Abilities;
				if (list3.Count != 3)
				{
					flag2 = false;
				}
				for (int l = 0; l < list3.Count; l++)
				{
					if (list3[l] == null || !(this.abilityIcons.sprites[this.abilityIcons.IndexOf(list3[l])].name == "Random"))
					{
						flag2 = false;
						break;
					}
				}
			}
			if (flag2)
			{
				AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.PlayAGameWhereEveryPlayerSelectedOnlyRANDOM);
			}
		}
	}

	// Token: 0x06000145 RID: 325 RVA: 0x0000E618 File Offset: 0x0000C818
	private int numberOfPlayersInTeam(int team)
	{
		List<Player> list = PlayerHandler.Get().PlayerList();
		int num = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Team == team)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06000146 RID: 326 RVA: 0x0000E658 File Offset: 0x0000C858
	private void OnWinRound()
	{
		PlayerHandler playerHandler = PlayerHandler.Get();
		List<Player> list = playerHandler.PlayerList();
		int num = playerHandler.NumberOfTeams();
		Player player = null;
		if (num == 1)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < list.Count; i++)
		{
			Player player2 = list[i];
			if (player2.WonThisRound && player2.IsLocalPlayer)
			{
				flag = true;
				player = player2;
			}
		}
		bool flag2 = false;
		int num2 = -1;
		for (int j = 0; j < list.Count; j++)
		{
			Player player3 = list[j];
			if (player3.WonThisRound)
			{
				if (num2 != player3.Team && num2 != -1)
				{
					flag2 = true;
				}
				num2 = player3.Team;
			}
		}
		if (!flag)
		{
			return;
		}
		if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.Reach100Wins))
		{
			for (int k = 0; k < list.Count; k++)
			{
				if (list[k].WonThisRound && list[k].IsLocalPlayer && list[k].GamesWon >= 100)
				{
					AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.Reach100Wins);
				}
			}
		}
		if (flag2)
		{
			return;
		}
		if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.WinA1v3) && num == 2 && playerHandler.NumberOfPlayers() == 4 && this.numberOfPlayersInTeam(player.Team) == 1)
		{
			AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.WinA1v3);
		}
		if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.WinAGameWithoutDoingAnything))
		{
			for (int l = 0; l < this.playerIsAfk.Length; l++)
			{
				Player player4 = list[l];
				if (this.playerIsAfk[l] && player4.WonThisRound && this.numberOfPlayersInTeam(player4.Team) == 1)
				{
					AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.WinAGameWithoutDoingAnything);
					break;
				}
			}
		}
		if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.WinAGameWith3Dashes))
		{
			List<Player> list2 = playerHandler.PlayerList();
			bool flag3 = true;
			for (int m = 0; m < list2.Count; m++)
			{
				if (list2[m].WonThisRound)
				{
					List<Sprite> list3 = list2[m].AbilityIcons;
					if (list3.Count != 3)
					{
						flag3 = false;
					}
					for (int n = 0; n < list3.Count; n++)
					{
						if (list3[n] == null || !(this.abilityIcons.sprites[this.abilityIcons.IndexOf(list3[n])].name == "Dash"))
						{
							flag3 = false;
							break;
						}
					}
					if (flag3)
					{
						AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.WinAGameWith3Dashes);
						break;
					}
				}
			}
		}
		if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.WinAGameAgainstAPlayerWith3Dashes))
		{
			List<Player> list4 = playerHandler.PlayerList();
			for (int num3 = 0; num3 < list4.Count; num3++)
			{
				if (!list4[num3].IsAlive)
				{
					List<Sprite> list5 = list4[num3].AbilityIcons;
					bool flag4 = list5.Count == 3;
					for (int num4 = 0; num4 < list5.Count; num4++)
					{
						if (list5[num4] == null || !(this.abilityIcons.sprites[this.abilityIcons.IndexOf(list5[num4])].name == "Dash"))
						{
							flag4 = false;
						}
					}
					if (flag4)
					{
						AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.WinAGameAgainstAPlayerWith3Dashes);
					}
				}
			}
		}
		if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.WinAGameWithNoOffensiveAbilities))
		{
			List<Player> list6 = playerHandler.PlayerList();
			bool flag5 = true;
			int num5 = 0;
			for (int num6 = 0; num6 < list6.Count; num6++)
			{
				if (list6[num6].IsAlive)
				{
					num5++;
				}
			}
			for (int num7 = 0; num7 < list6.Count; num7++)
			{
				if (list6[num7].WonThisRound && num5 == 1)
				{
					List<Sprite> list7 = list6[num7].AbilityIcons;
					for (int num8 = 0; num8 < list7.Count; num8++)
					{
						if (list7[num8] == null || this.abilityIcons.sprites[this.abilityIcons.IndexOf(list7[num8])].isOffensiveAbility)
						{
							flag5 = false;
							break;
						}
					}
					if (flag5)
					{
						AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.WinAGameWithNoOffensiveAbilities);
						return;
					}
				}
			}
		}
	}

	// Token: 0x06000147 RID: 327 RVA: 0x0000EA63 File Offset: 0x0000CC63
	public static void CheckAchievementsOnWinRound()
	{
		AchievementHandler.instance.OnWinRound();
	}

	// Token: 0x06000148 RID: 328 RVA: 0x0000EA6F File Offset: 0x0000CC6F
	public static void OnRoundEnded()
	{
		SteamManager steamManager = SteamManager.instance;
		if (steamManager == null)
		{
			return;
		}
		Host networkClient = steamManager.networkClient;
		if (networkClient == null)
		{
			return;
		}
		networkClient.SaveReplay();
	}

	// Token: 0x06000149 RID: 329 RVA: 0x0000EA8A File Offset: 0x0000CC8A
	public static void OnStartedAGame()
	{
		AchievementHandler.instance.onStartedAGame();
	}

	// Token: 0x0600014A RID: 330 RVA: 0x0000EA96 File Offset: 0x0000CC96
	public static void RegisterSmokeExplosion(int playerId)
	{
		AchievementHandler.instance.smokeExplosions++;
		AchievementHandler.instance.timeSinceLastSmokeExplosion = 0f;
		AchievementHandler.instance.lastSmokeExplosionCasterPlayerId = playerId;
	}

	// Token: 0x0600014B RID: 331 RVA: 0x0000EAC4 File Offset: 0x0000CCC4
	private void Update()
	{
		if (GameSessionHandler.HasGameEnded())
		{
			return;
		}
		List<Player> list = PlayerHandler.Get().PlayerList();
		if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.WinAGameWithoutDoingAnything))
		{
			for (int i = 0; i < list.Count; i++)
			{
				Player player = list[i];
				if (player.IsLocalPlayer)
				{
					if (!player.GetRawInputProfile().Equals_ignoringMousePos(this.inputProfiles[i]))
					{
						this.playerIsAfk[i] = false;
					}
					player.GetRawInputProfile().Clone(this.inputProfiles[i]);
				}
				else
				{
					this.playerIsAfk[i] = false;
				}
			}
		}
		if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.CloneYourself16Times))
		{
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j].IsLocalPlayer && list[j].playersAndClonesStillAlive >= 16)
				{
					AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.CloneYourself16Times);
				}
			}
		}
		if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.create10consecutiveSmokeExplosions))
		{
			this.timeSinceLastSmokeExplosion += Time.deltaTime;
			if (this.timeSinceLastSmokeExplosion > 0.4f)
			{
				this.smokeExplosions = 0;
			}
			Player player2 = PlayerHandler.Get().GetPlayer(this.lastSmokeExplosionCasterPlayerId);
			if (this.smokeExplosions >= 10 && PlayerHandler.Get().GetPlayer(this.lastSmokeExplosionCasterPlayerId) != null && player2 != null && player2.IsLocalPlayer)
			{
				AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.create10consecutiveSmokeExplosions);
			}
		}
		if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.KillThreePlayersAtTheSameTime) || !AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.KillTwoPlayersAtOnce))
		{
			for (int k = 0; k < AchievementHandler.killsThisFrame.Length; k++)
			{
				Player player3 = PlayerHandler.Get().GetPlayer(k + 1);
				if (AchievementHandler.killsThisFrame[k] >= 2 && player3 != null && player3.IsLocalPlayer)
				{
					AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.KillTwoPlayersAtOnce);
				}
				if (AchievementHandler.killsThisFrame[k] >= 3 && player3 != null && player3.IsLocalPlayer)
				{
					AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.KillThreePlayersAtTheSameTime);
				}
			}
			for (int l = 0; l < AchievementHandler.killsThisFrame.Length; l++)
			{
				AchievementHandler.killsThisFrame[l] = 0;
			}
		}
		if (!AchievementHandler.IsAchieved(AchievementHandler.AchievementEnum.Get2KillsRightAfterATimeStopHasEnded))
		{
			if (!GameTime.IsTimeStopped())
			{
				this.timeSinceTimeStopEnded += Time.deltaTime;
			}
			if (this.timeSinceTimeStopEnded < 1f)
			{
				Player player4 = PlayerHandler.Get().GetPlayer(this.timeStopperId);
				if (player4 != null && player4.IsLocalPlayer && player4.IsAlive && player4.Kills >= this.killsWhenTimeStopEnded + 2)
				{
					AchievementHandler.TryAwardAchievement(AchievementHandler.AchievementEnum.Get2KillsRightAfterATimeStopHasEnded);
				}
			}
		}
	}

	// Token: 0x0600014C RID: 332 RVA: 0x0000ECFE File Offset: 0x0000CEFE
	public static void RegisterTimeStopEnded(int casterId)
	{
		AchievementHandler.instance.timeSinceTimeStopEnded = 0f;
		AchievementHandler.instance.timeStopperId = casterId;
		AchievementHandler.instance.killsWhenTimeStopEnded = PlayerHandler.Get().GetPlayer(casterId).Kills;
	}

	// Token: 0x0600014D RID: 333 RVA: 0x0000ED34 File Offset: 0x0000CF34
	public static void RegisterKill(int playerId)
	{
		if (playerId < 1 || playerId > 4)
		{
			return;
		}
		AchievementHandler.killsThisFrame[playerId - 1]++;
	}

	// Token: 0x04000202 RID: 514
	private static string[] achievementNames = new string[]
	{
		"WinAGameWith3Dashes",
		"WinAGameAgainstAPlayerWith3Dashes",
		"WinAGameWithoutDoingAnything",
		"PlayAGameWhereEveryoneOnlyPickedBlinkGuns",
		"PlayAGameWhereEveryPlayerSelectedOnlyRANDOM",
		"CloneYourself16Times",
		"GrowthRayYourself",
		"GetAKillWithTheEngineAbility",
		"LandALongRangeArrow",
		"BuildATowerOfMachoSlime",
		"WinAGameWithNoOffensiveAbilities",
		"StayInDrillFormFor10Seconds",
		"MoonwalkLikeABoss",
		"CreateAVeryBigBlackHole",
		"CreateAWhiteHole",
		"create10consecutiveSmokeExplosions",
		"ClearTheTutorialInLessThan9Seconds",
		"HoldAGrenadeUntilItExplodes",
		"KillTwoPlayersAtOnce",
		"KillThreePlayersAtTheSameTime",
		"HaveAGameEndInA4personDraw",
		"Get2KillsRightAfterATimeStopHasEnded",
		"Get2KillsWith1UseOfRock",
		"WinA1v3",
		"Reach100Wins",
		"GustAGrenadeIntoAPlayer",
		"EatAPlayer",
		"Eat3Players"
	};

	// Token: 0x04000203 RID: 515
	private static Achievement[] achievements = new Achievement[28];

	// Token: 0x04000204 RID: 516
	private static bool[] isAchieved = new bool[28];

	// Token: 0x04000205 RID: 517
	public static Fix timeInDrillBeforeAcheivementIsAwarded = (Fix)10L;

	// Token: 0x04000206 RID: 518
	private static bool isInitialized;

	// Token: 0x04000207 RID: 519
	public bool isTestStage;

	// Token: 0x04000208 RID: 520
	private Player.InputProfile[] inputProfiles;

	// Token: 0x04000209 RID: 521
	private bool[] playerIsAfk;

	// Token: 0x0400020A RID: 522
	public NamedSpriteList abilityIcons;

	// Token: 0x0400020B RID: 523
	private static AchievementHandler instance;

	// Token: 0x0400020C RID: 524
	public int lastSmokeExplosionCasterPlayerId;

	// Token: 0x0400020D RID: 525
	private int smokeExplosions;

	// Token: 0x0400020E RID: 526
	private float timeSinceLastSmokeExplosion;

	// Token: 0x0400020F RID: 527
	private const float maxTimeInBetweenExplosions = 0.4f;

	// Token: 0x04000210 RID: 528
	private int timeStopperId;

	// Token: 0x04000211 RID: 529
	private int killsWhenTimeStopEnded;

	// Token: 0x04000212 RID: 530
	private float timeSinceTimeStopEnded = 100000000f;

	// Token: 0x04000213 RID: 531
	private static int[] killsThisFrame = new int[4];

	// Token: 0x02000182 RID: 386
	public enum AchievementEnum
	{
		// Token: 0x04000F93 RID: 3987
		WinAGameWith3Dashes,
		// Token: 0x04000F94 RID: 3988
		WinAGameAgainstAPlayerWith3Dashes,
		// Token: 0x04000F95 RID: 3989
		WinAGameWithoutDoingAnything,
		// Token: 0x04000F96 RID: 3990
		PlayAGameWhereEveryoneOnlyPickedBlinkGuns,
		// Token: 0x04000F97 RID: 3991
		PlayAGameWhereEveryPlayerSelectedOnlyRANDOM,
		// Token: 0x04000F98 RID: 3992
		CloneYourself16Times,
		// Token: 0x04000F99 RID: 3993
		GrowthRayYourself,
		// Token: 0x04000F9A RID: 3994
		GetAKillWithTheEngineAbility,
		// Token: 0x04000F9B RID: 3995
		LandALongRangeArrow,
		// Token: 0x04000F9C RID: 3996
		BuildATowerOfMachoSlime,
		// Token: 0x04000F9D RID: 3997
		WinAGameWithNoOffensiveAbilities,
		// Token: 0x04000F9E RID: 3998
		StayInDrillFormFor10Seconds,
		// Token: 0x04000F9F RID: 3999
		MoonwalkLikeABoss,
		// Token: 0x04000FA0 RID: 4000
		CreateAVeryBigBlackHole,
		// Token: 0x04000FA1 RID: 4001
		CreateAWhiteHole,
		// Token: 0x04000FA2 RID: 4002
		create10consecutiveSmokeExplosions,
		// Token: 0x04000FA3 RID: 4003
		ClearTheTutorialInLessThan9Seconds,
		// Token: 0x04000FA4 RID: 4004
		HoldAGrenadeUntilItExplodes,
		// Token: 0x04000FA5 RID: 4005
		KillTwoPlayersAtOnce,
		// Token: 0x04000FA6 RID: 4006
		KillThreePlayersAtTheSameTime,
		// Token: 0x04000FA7 RID: 4007
		HaveAGameEndInA4personDraw,
		// Token: 0x04000FA8 RID: 4008
		Get2KillsRightAfterATimeStopHasEnded,
		// Token: 0x04000FA9 RID: 4009
		Get2KillsWith1UseOfRock,
		// Token: 0x04000FAA RID: 4010
		WinA1v3,
		// Token: 0x04000FAB RID: 4011
		Reach100Wins,
		// Token: 0x04000FAC RID: 4012
		GustAGrenadeIntoAPlayer,
		// Token: 0x04000FAD RID: 4013
		EatAPlayer,
		// Token: 0x04000FAE RID: 4014
		Eat3Players
	}
}
