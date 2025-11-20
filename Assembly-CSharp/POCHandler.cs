using System;
using System.Collections.Generic;
using BoplFixedMath;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020000DA RID: 218
public class POCHandler : MonoUpdatable
{
	// Token: 0x060007FB RID: 2043 RVA: 0x00052880 File Offset: 0x00050A80
	private void Awake()
	{
		Updater.RegisterUpdatable(this);
		Shader.SetGlobalFloat("_Timestop01", 1f);
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		this.localPlayerId = 1;
		int num = 0;
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			if (commandLineArgs[i].StartsWith("IP1="))
			{
				commandLineArgs[i].Substring("IP1=".Length);
				num++;
			}
			else if (commandLineArgs[i].StartsWith("IP2="))
			{
				commandLineArgs[i].Substring("IP2=".Length);
				num++;
			}
			else if (commandLineArgs[i].StartsWith("IP3="))
			{
				commandLineArgs[i].Substring("IP3=".Length);
				num++;
			}
			else if (commandLineArgs[i].StartsWith("IP4="))
			{
				commandLineArgs[i].Substring("IP4=".Length);
				num++;
			}
			else if (commandLineArgs[i].StartsWith("PLAYERID="))
			{
				this.localPlayerId = int.Parse(commandLineArgs[i].Substring("PLAYERID=".Length));
			}
		}
		if (num == 0)
		{
			this.localPlayerId = 1;
		}
		List<Player> list = PlayerHandler.Get().PlayerList();
		for (int j = 0; j < list.Count; j++)
		{
			list[j].Color = this.colors[j];
			list[j].playersAndClonesStillAlive = 1;
		}
		PlayerHandler.Get().SetPlayerList(list);
	}

	// Token: 0x060007FC RID: 2044 RVA: 0x000529F0 File Offset: 0x00050BF0
	public override void Init()
	{
		int num = 3;
		List<Player> list = PlayerHandler.Get().PlayerList();
		for (int i = 0; i < list.Count; i++)
		{
			list[i].Abilities.Clear();
			for (int j = 0; j < num; j++)
			{
				list[i].Abilities.Add(this.RandomAbilityPrefab);
			}
		}
		this.startGame();
	}

	// Token: 0x060007FD RID: 2045 RVA: 0x00052A58 File Offset: 0x00050C58
	public override void UpdateSim(Fix SimDeltaTime)
	{
		if (this.gameHasStarted)
		{
			List<Player> list = PlayerHandler.Get().PlayerList();
			int num = 0;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].IsAlive)
				{
					num++;
				}
			}
			if (num <= 1)
			{
				this.timeSinceAllDead += SimDeltaTime;
				if (this.timeSinceAllDead > this.delayBeforeLevelSwap)
				{
					Updater.PreLevelLoad();
					SceneManager.LoadScene(POCHandler.levelToLoad + 1, LoadSceneMode.Single);
					Updater.PostLevelLoad();
					int num2 = SceneManager.sceneCountInBuildSettings - 1;
					POCHandler.levelToLoad = (POCHandler.levelToLoad + 1) % num2;
				}
			}
		}
	}

	// Token: 0x060007FE RID: 2046 RVA: 0x00052AF8 File Offset: 0x00050CF8
	private void startGame()
	{
		List<Player> list = PlayerHandler.Get().PlayerList();
		for (int i = 0; i < list.Count; i++)
		{
			list[i].WonThisRound = false;
			list[i].KillsAtStartOfRound = list[i].Kills;
			list[i].CauseOfDeath = CauseOfDeath.NotDeadYet;
		}
		POCHandler.Spawnplayers(base.gameObject, this.playerPrefab, this.abilityRootObject, this.AbilityReadyIndicators);
		this.gameHasStarted = true;
	}

	// Token: 0x060007FF RID: 2047 RVA: 0x00052B78 File Offset: 0x00050D78
	public static List<FixTransform> FindPlayerSpawns(GameObject playerSpawnRoot)
	{
		List<FixTransform> list = new List<FixTransform>();
		FixTransform[] componentsInChildren = playerSpawnRoot.GetComponentsInChildren<FixTransform>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].CompareTag("PlayerSpawn"))
			{
				list.Add(componentsInChildren[i]);
			}
		}
		return list;
	}

	// Token: 0x06000800 RID: 2048 RVA: 0x00052BBC File Offset: 0x00050DBC
	public static List<SlimeController> Spawnplayers(GameObject playerSpawnsRoot, GameObject playerPrefab, GameObject abilityRootObject, List<GameObject> AbilityReadyIndicators)
	{
		List<FixTransform> list = POCHandler.FindPlayerSpawns(playerSpawnsRoot);
		List<Player> list2 = new List<Player>();
		for (int i = 0; i < PlayerHandler.Get().PlayerList().Count; i++)
		{
			list2.Add(PlayerHandler.Get().PlayerList()[i]);
		}
		list2.Sort(new POCHandler.TeamSorter());
		List<SlimeController> list3 = new List<SlimeController>();
		int num = 0;
		while (num < list2.Count && num < list.Count)
		{
			GameObject gameObject = FixTransform.InstantiateFixed(playerPrefab, list[num].position);
			gameObject.transform.parent = playerSpawnsRoot.transform;
			list2[num].SpawnPosition = list[num].position;
			SlimeController component = gameObject.GetComponent<SlimeController>();
			int id = list2[num].Id;
			component.playerNumber = id;
			component.GetPlayerSprite().material = list2[num].Color;
			List<AbilityMonoBehaviour> list4 = new List<AbilityMonoBehaviour>(3);
			AbilityReadyIndicator[] array = new AbilityReadyIndicator[3];
			List<AbilityMonoBehaviour> list5 = new List<AbilityMonoBehaviour>();
			list2[num].AbilityIcons = new List<Sprite>(3);
			list2[num].AbilityIcons.Add(null);
			list2[num].AbilityIcons.Add(null);
			list2[num].AbilityIcons.Add(null);
			list2[num].CurrentAbilities = new List<GameObject>();
			for (int j = 0; j < list2[num].Abilities.Count; j++)
			{
				RandomAbility component2 = list2[num].Abilities[j].GetComponent<RandomAbility>();
				if (component2 != null)
				{
					NamedSprite randomAbilityPrefab = RandomAbility.GetRandomAbilityPrefab(component2.abilityIcons, component2.abilityIcons_demo);
					list2[num].AbilityIcons[j] = randomAbilityPrefab.sprite;
					GameObject gameObject2 = FixTransform.InstantiateFixed(randomAbilityPrefab.associatedGameObject, Vec2.zero);
					gameObject2.transform.parent = abilityRootObject.transform;
					gameObject2.SetActive(false);
					list2[num].CurrentAbilities.Add(gameObject2);
					list5.Add(gameObject2.GetComponent<AbilityMonoBehaviour>());
				}
				else
				{
					GameObject gameObject3 = FixTransform.InstantiateFixed(list2[num].Abilities[j], Vec2.zero);
					gameObject3.transform.parent = abilityRootObject.transform;
					gameObject3.SetActive(false);
					list4.Add(gameObject3.GetComponent<AbilityMonoBehaviour>());
					list2[num].CurrentAbilities.Add(list2[num].Abilities[j]);
					list5.Add(list4[j]);
				}
			}
			for (int k = 0; k < array.Length; k++)
			{
				array[k] = UnityEngine.Object.Instantiate<AbilityReadyIndicator>(AbilityReadyIndicators[k].GetComponent<AbilityReadyIndicator>(), playerSpawnsRoot.transform);
				array[k].Init();
				array[k].GetComponent<FollowTransform>().Leader = gameObject.transform;
				array[k].gameObject.SetActive(false);
				if (k < list2[num].AbilityIcons.Count)
				{
					array[k].SetSprite(list2[num].AbilityIcons[k], true);
				}
			}
			component.abilities = list5;
			component.AbilityReadyIndicators = array;
			list3.Add(component);
			PlayerHandler.Get().GetPlayer(id).playersAndClonesStillAlive = 1;
			num++;
		}
		return list3;
	}

	// Token: 0x04000A21 RID: 2593
	private int localPlayerId;

	// Token: 0x04000A22 RID: 2594
	private SlimeController[] playerObjects;

	// Token: 0x04000A23 RID: 2595
	public Material[] colors = new Material[4];

	// Token: 0x04000A24 RID: 2596
	public List<GameObject> AbilityReadyIndicators;

	// Token: 0x04000A25 RID: 2597
	public GameObject playerPrefab;

	// Token: 0x04000A26 RID: 2598
	public NamedSpriteList AbilityIcons;

	// Token: 0x04000A27 RID: 2599
	public GameObject Level;

	// Token: 0x04000A28 RID: 2600
	public GameObject abilityRootObject;

	// Token: 0x04000A29 RID: 2601
	public GameObject RandomAbilityPrefab;

	// Token: 0x04000A2A RID: 2602
	private Fix delayBeforeLevelSwap = (Fix)3L;

	// Token: 0x04000A2B RID: 2603
	private Fix timeSinceAllDead = Fix.Zero;

	// Token: 0x04000A2C RID: 2604
	public static int levelToLoad = 1;

	// Token: 0x04000A2D RID: 2605
	private bool gameHasStarted;

	// Token: 0x0200019A RID: 410
	public class TeamSorter : IComparer<Player>
	{
		// Token: 0x06000D35 RID: 3381 RVA: 0x00078FC5 File Offset: 0x000771C5
		public int Compare(Player x, Player y)
		{
			if (x.Team == y.Team)
			{
				return x.Id - y.Id;
			}
			return x.Team - y.Team;
		}
	}
}
