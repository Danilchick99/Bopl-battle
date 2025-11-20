using System;
using System.Collections.Generic;
using System.Text;
using BoplFixedMath;
using Unity.Mathematics;
using UnityEngine;

// Token: 0x020000C9 RID: 201
public class Updater : MonoBehaviour
{
	// Token: 0x060006F9 RID: 1785 RVA: 0x0004D884 File Offset: 0x0004BA84
	public static void PreLevelLoad()
	{
		List<Player> list = PlayerHandler.Get().PlayerList();
		for (int i = 0; i < list.Count; i++)
		{
			int id = list[i].Id;
			list[i].isProtectedFromTimeStop = false;
			list[i].isInvisible = false;
			list[i].timeSpentInvisible = Fix.Zero;
			list[i].timeSinceEnteredAbility = Fix.Zero;
		}
		GameTime.PlayerTimeScale = (Fix)1L;
		Updater.toDestroyBuffer.Clear();
		Updater.updatables.Clear();
		Updater.toBeAddedUpdatables.Clear();
		Updater.toBeAddedPrefab.Clear();
		Updater.SimTimeSinceLevelLoaded = Fix.Zero;
	}

	// Token: 0x060006FA RID: 1786 RVA: 0x0004D934 File Offset: 0x0004BB34
	public static void PostLevelLoad()
	{
		Updater.LoadedALevelThisUpdate = true;
	}

	// Token: 0x060006FB RID: 1787 RVA: 0x0004D93C File Offset: 0x0004BB3C
	public static void DestroyFix(GameObject go)
	{
		go.GetComponentsInChildren<MonoUpdatable>(true, Updater.toDestroyBuffer);
		FixTransform component = go.GetComponent<FixTransform>();
		for (int i = 0; i < Updater.toDestroyBuffer.Count; i++)
		{
			Updater.toDestroyBuffer[i].IsDestroyed = true;
		}
		if (component != null)
		{
			component.IsDestroyed = true;
		}
		for (int j = 0; j < go.transform.childCount; j++)
		{
			FixTransform component2 = go.transform.GetChild(j).GetComponent<FixTransform>();
			if (component2 != null)
			{
				component2.IsDestroyed = true;
			}
		}
		Updater.destroyedObjects.Enqueue(go);
	}

	// Token: 0x060006FC RID: 1788 RVA: 0x0004D9D5 File Offset: 0x0004BBD5
	public static void DestroyFix(MonoBehaviour mb)
	{
		if (mb is MonoUpdatable)
		{
			((MonoUpdatable)mb).IsDestroyed = true;
		}
		if (mb is FixTransform)
		{
			((FixTransform)mb).IsDestroyed = true;
		}
		Updater.destroyedMonos.Enqueue(mb);
	}

	// Token: 0x060006FD RID: 1789 RVA: 0x0004DA0C File Offset: 0x0004BC0C
	public static void ReInit()
	{
		Updater.SimTimePassed = Fix.Zero;
		Updater.SimTimeSinceLevelLoaded = Fix.Zero;
		Updater.SimulationTicks = 0;
		Updater.updatables.Clear();
		Updater.toBeAddedPrefab.Clear();
		Updater.toBeAddedUpdatables.Clear();
		Updater.addedUpdatables = 0;
		Updater.prefabsAdded = 0;
		Updater.registeringAPrefab = false;
	}

	// Token: 0x17000081 RID: 129
	// (get) Token: 0x060006FE RID: 1790 RVA: 0x0004DA63 File Offset: 0x0004BC63
	public static int AddedUpdatables
	{
		get
		{
			return Updater.addedUpdatables;
		}
	}

	// Token: 0x060006FF RID: 1791 RVA: 0x0004DA6A File Offset: 0x0004BC6A
	public static void BeginRegisterPrefab()
	{
		Updater.registeringAPrefab = true;
	}

	// Token: 0x06000700 RID: 1792 RVA: 0x0004DA74 File Offset: 0x0004BC74
	public static void EndRegisterPrefab()
	{
		Updater.registeringAPrefab = false;
		for (int i = 0; i < Updater.toBeAddedPrefab.Count; i++)
		{
			Updater.toBeAddedPrefab[i].HierarchyNumber += Updater.prefabsAdded + 100000000;
			Updater.toBeAddedUpdatables.Add(Updater.toBeAddedPrefab[i]);
		}
		Updater.prefabsAdded += Updater.toBeAddedPrefab.Count;
		Updater.toBeAddedPrefab.Clear();
	}

	// Token: 0x06000701 RID: 1793 RVA: 0x0004DAF2 File Offset: 0x0004BCF2
	public static void RegisterUpdatable(MonoUpdatable updatable)
	{
		if (Updater.registeringAPrefab)
		{
			Updater.addedUpdatables++;
			Updater.toBeAddedPrefab.Add(updatable);
			return;
		}
		Updater.addedUpdatables++;
		Updater.toBeAddedUpdatables.Add(updatable);
	}

	// Token: 0x06000702 RID: 1794 RVA: 0x0004DB2A File Offset: 0x0004BD2A
	public static void HitStop(int frames)
	{
		Updater.hitStopFrames = frames;
	}

	// Token: 0x06000703 RID: 1795 RVA: 0x0004DB32 File Offset: 0x0004BD32
	public static bool InHitstop()
	{
		return Updater.hitStopFrames > 0;
	}

	// Token: 0x06000704 RID: 1796 RVA: 0x0004DB3C File Offset: 0x0004BD3C
	public static void InitSeed(uint seed)
	{
		Updater.random.InitState(seed);
	}

	// Token: 0x06000705 RID: 1797 RVA: 0x0004DB49 File Offset: 0x0004BD49
	public static int RandomInt(int from, int to)
	{
		return Updater.random.NextInt(from, to);
	}

	// Token: 0x06000706 RID: 1798 RVA: 0x0004DB57 File Offset: 0x0004BD57
	public static Vec2 RandomInsideUnitCircle()
	{
		return new Vec2(Updater.RandomFix(Fix.Zero, Fix.PiTimes2)) * Updater.RandomFix(Fix.Zero, Fix.One);
	}

	// Token: 0x06000707 RID: 1799 RVA: 0x0004DB81 File Offset: 0x0004BD81
	public static Vec2 RandomUnitVector()
	{
		return new Vec2(Updater.RandomFix(Fix.Zero, Fix.PiTimes2));
	}

	// Token: 0x06000708 RID: 1800 RVA: 0x0004DB98 File Offset: 0x0004BD98
	public static Fix RandomFix(Fix from, Fix to)
	{
		if (Fix.Floor(from) == Fix.Floor(to))
		{
			uint min = (uint)(from.m_rawValue & (long)((ulong)-1));
			uint max = (uint)(to.m_rawValue & (long)((ulong)-1));
			uint num = Updater.random.NextUInt(min, max);
			return Fix.FromRaw(Fix.Floor(from).m_rawValue + (long)((ulong)num));
		}
		int min2 = (int)((long)Fix.Floor(from));
		int max2 = (int)((long)Fix.Floor(to));
		long num2 = (long)Updater.random.NextInt(min2, max2);
		uint min3 = (uint)(from.m_rawValue & (long)((ulong)-1));
		uint maxValue = uint.MaxValue;
		uint num3 = Updater.random.NextUInt(min3, maxValue);
		return Fix.FromRaw((num2 << 32) + (long)((ulong)num3));
	}

	// Token: 0x06000709 RID: 1801 RVA: 0x0004DC44 File Offset: 0x0004BE44
	public static void TickSimulation(Fix deltaTime)
	{
		List<Player> list = PlayerHandler.Get().PlayerList();
		if (Updater.LoadedALevelThisUpdate)
		{
			Updater.gameHasStopped = false;
		}
		if (!TutorialGameHandler.isInTutorial && !GameLobby.isOnlineGame && !Updater.gameHasStopped && Host.recordReplay && !GameLobby.isPlayingAReplay)
		{
			if (Updater.LoadedALevelThisUpdate || Updater.SimulationTicks == 0)
			{
				uint tickCount = (uint)Environment.TickCount;
				Updater.InitSeed(tickCount);
				StartRequestPacket startRequestPacket = new StartRequestPacket
				{
					seed = tickCount,
					seqNum = 1,
					frameBufferSize = 0,
					isDemoMask = byte.MaxValue,
					nrOfAbilites = (byte)Settings.Get().NumberOfAbilities,
					currentLevel = GameSession.CurrentLevel(),
					nrOfPlayers = (byte)list.Count
				};
				NamedSpriteList abilityIcons = SteamManager.instance.abilityIcons;
				for (int i = 0; i < list.Count; i++)
				{
					byte b = (byte)abilityIcons.IndexOf(list[i].Abilities[0].name);
					switch (list[i].Id)
					{
					case 1:
						startRequestPacket.p1_color = 1;
						startRequestPacket.p1_id = 1UL;
						startRequestPacket.p1_team = (byte)list[i].Team;
						startRequestPacket.p1_ability1 = b;
						break;
					case 2:
						startRequestPacket.p2_color = 2;
						startRequestPacket.p2_id = 2UL;
						startRequestPacket.p2_team = (byte)list[i].Team;
						startRequestPacket.p2_ability1 = b;
						break;
					case 3:
						startRequestPacket.p3_color = 3;
						startRequestPacket.p3_id = 3UL;
						startRequestPacket.p3_team = (byte)list[i].Team;
						startRequestPacket.p3_ability1 = b;
						break;
					case 4:
						startRequestPacket.p4_color = 4;
						startRequestPacket.p4_id = 4UL;
						startRequestPacket.p4_team = (byte)list[i].Team;
						startRequestPacket.p4_ability1 = b;
						break;
					}
					if (startRequestPacket.nrOfAbilites > 1)
					{
						b = (byte)abilityIcons.IndexOf(list[i].Abilities[1].name);
						switch (list[i].Id)
						{
						case 1:
							startRequestPacket.p1_ability2 = b;
							break;
						case 2:
							startRequestPacket.p2_ability2 = b;
							break;
						case 3:
							startRequestPacket.p3_ability2 = b;
							break;
						case 4:
							startRequestPacket.p4_ability2 = b;
							break;
						}
					}
					if (startRequestPacket.nrOfAbilites > 2)
					{
						b = (byte)abilityIcons.IndexOf(list[i].Abilities[2].name);
						switch (list[i].Id)
						{
						case 1:
							startRequestPacket.p1_ability3 = b;
							break;
						case 2:
							startRequestPacket.p2_ability3 = b;
							break;
						case 3:
							startRequestPacket.p3_ability3 = b;
							break;
						case 4:
							startRequestPacket.p4_ability3 = b;
							break;
						}
					}
				}
				SteamManager.instance.EncodeCurrentStartParameters_forReplay(ref SteamManager.instance.networkClient.EncodedStartRequest, startRequestPacket, true);
			}
			InputPacketQuad quadToSave = default(InputPacketQuad);
			for (int j = 0; j < list.Count; j++)
			{
				InputPacket inputPacket = Host.CurrentInputAsPacket(list[j].Id, (uint)(Updater.SimulationTicks + 1), null);
				switch (list[j].Id)
				{
				case 1:
					quadToSave.p1 = inputPacket;
					break;
				case 2:
					quadToSave.p2 = inputPacket;
					break;
				case 3:
					quadToSave.p3 = inputPacket;
					break;
				case 4:
					quadToSave.p4 = inputPacket;
					break;
				}
			}
			SteamManager instance = SteamManager.instance;
			if (instance != null)
			{
				Host networkClient = instance.networkClient;
				if (networkClient != null)
				{
					networkClient.RecordReplayFrame(quadToSave);
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			list[k].UpdateFRAMEDependentInputs();
			list[k].UpdatePlayer(deltaTime);
		}
		for (int l = Updater.toBeAddedUpdatables.Count - 1; l >= 0; l--)
		{
			if (Updater.toBeAddedUpdatables[l] == null || Updater.toBeAddedUpdatables[l].IsDestroyed)
			{
				Updater.toBeAddedUpdatables.RemoveAt(l);
			}
		}
		for (int m = 0; m < Updater.toBeAddedUpdatables.Count; m++)
		{
			MonoUpdatable value = Updater.toBeAddedUpdatables[m];
			Updater.toBeAddedUpdatables[m] = value;
		}
		Updater.toBeAddedUpdatables.Sort(Updater.updateComparer);
		for (int n = 0; n < Updater.toBeAddedUpdatables.Count; n++)
		{
			if (Updater.toBeAddedUpdatables[n] != null && !Updater.toBeAddedUpdatables[n].IsDestroyed)
			{
				Updater.toBeAddedUpdatables[n].Init();
			}
		}
		for (int num = 0; num < Updater.toBeAddedUpdatables.Count; num++)
		{
			Updater.updatables.Add(Updater.toBeAddedUpdatables[num]);
		}
		Updater.toBeAddedUpdatables.Clear();
		if (!GameTime.IsTimeStopped())
		{
			DetPhysics.Get().UpdateDuplicatedObjects();
		}
		for (int num2 = Updater.updatables.Count - 1; num2 >= 0; num2--)
		{
			if (Updater.updatables[num2] == null || Updater.updatables[num2].IsDestroyed)
			{
				MonoUpdatable monoUpdatable = Updater.updatables[num2];
				if (monoUpdatable != null)
				{
					monoUpdatable.OnDestroyUpdatable();
				}
				Updater.updatables.RemoveAt(num2);
			}
		}
		for (int num3 = 0; num3 < Updater.updatables.Count; num3++)
		{
			if (Updater.updatables[num3] != null && !Updater.updatables[num3].IsDestroyed && Updater.updatables[num3].IsEnabled())
			{
				Updater.updatables[num3].UpdateSim(deltaTime);
			}
		}
		MagnetGun.StaticUpdate();
		if (Updater.LoadedALevelThisUpdate)
		{
			Updater.SimTimePassed += deltaTime;
			Updater.SimTimeSinceLevelLoaded += deltaTime;
			Updater.SimulationTicks++;
			Updater.LoadedALevelThisUpdate = false;
			return;
		}
		DetPhysics.Get().Simulate(deltaTime);
		for (int num4 = 0; num4 < Updater.updatables.Count; num4++)
		{
			if (Updater.updatables[num4] != null && !Updater.updatables[num4].IsDestroyed && Updater.updatables[num4].IsEnabled())
			{
				Updater.updatables[num4].LateUpdateSim(deltaTime);
			}
		}
		DetPhysics.Get().VeryLateRopeUpdate();
		DetPhysics.Get().UpdateRopeMesh_parallell();
		for (int num5 = Updater.updatables.Count - 1; num5 >= 0; num5--)
		{
			if (Updater.updatables[num5] == null || Updater.updatables[num5].IsDestroyed)
			{
				MonoUpdatable monoUpdatable2 = Updater.updatables[num5];
				if (monoUpdatable2 != null)
				{
					monoUpdatable2.OnDestroyUpdatable();
				}
				Updater.updatables.RemoveAt(num5);
			}
		}
		while (Updater.destroyedObjects.Count > 0)
		{
			UnityEngine.Object.DestroyImmediate(Updater.destroyedObjects.Dequeue(), false);
		}
		while (Updater.destroyedMonos.Count > 0)
		{
			UnityEngine.Object.DestroyImmediate(Updater.destroyedMonos.Dequeue(), false);
		}
		Updater.SimTimePassed += deltaTime;
		Updater.SimTimeSinceLevelLoaded += deltaTime;
		Updater.SimulationTicks++;
	}

	// Token: 0x0600070A RID: 1802 RVA: 0x0004E3CC File Offset: 0x0004C5CC
	public static ulong ComputeChecksum()
	{
		FixTransform[] array = UnityEngine.Object.FindObjectsOfType<FixTransform>();
		Fix fix = Fix.Zero;
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].IsDestroyed)
			{
				fix = Fix.SlowAdd(fix, array[i].ComputeCheckSum());
			}
		}
		return (ulong)fix.m_rawValue;
	}

	// Token: 0x0600070B RID: 1803 RVA: 0x0004E414 File Offset: 0x0004C614
	public static string SerializeState()
	{
		FixTransform[] array = UnityEngine.Object.FindObjectsOfType<FixTransform>();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendLine("----------------");
		for (int i = 0; i < array.Length; i++)
		{
			if (!array[i].IsDestroyed)
			{
				MonoUpdatable[] components = array[i].GetComponents<MonoUpdatable>();
				if (components != null)
				{
					stringBuilder.Append(array[i].gameObject.name + " hierarchyNumbers = ");
					for (int j = 0; j < components.Length; j++)
					{
						if (components[j].IsDestroyed)
						{
							stringBuilder.Append("[DESTROYED]");
						}
						stringBuilder.Append(components[j].HierarchyNumber);
						stringBuilder.Append(", ");
					}
				}
				else
				{
					stringBuilder.Append(array[i].gameObject.name);
				}
				stringBuilder.Append("\n");
				stringBuilder.Append("posX = ");
				stringBuilder.Append(array[i].position.x);
				stringBuilder.Append(", posY = ");
				stringBuilder.Append(array[i].position.y);
				stringBuilder.Append(", rotation = ");
				stringBuilder.Append(array[i].rotation);
				stringBuilder.AppendLine("----------------");
			}
		}
		return stringBuilder.ToString();
	}

	// Token: 0x0600070C RID: 1804 RVA: 0x0004E568 File Offset: 0x0004C768
	private void Update()
	{
		if (this.autoUpdate && !GameLobby.isOnlineGame && !GameLobby.isPlayingAReplay)
		{
			this.autoUpdateAccum += Time.deltaTime;
			while (this.autoUpdateAccum > 0f)
			{
				this.autoUpdateAccum -= (float)GameTime.FixedTimeStep;
				if (Updater.hitStopFrames > 0)
				{
					Updater.hitStopFrames--;
					Updater.SimTimePassed += GameTime.FixedTimeStep;
					Updater.SimTimeSinceLevelLoaded += GameTime.FixedTimeStep;
					Updater.SimulationTicks++;
				}
				else
				{
					Updater.TickSimulation(GameTime.FixedTimeStep);
				}
			}
		}
	}

	// Token: 0x04000941 RID: 2369
	public static bool LoadedALevelThisUpdate = false;

	// Token: 0x04000942 RID: 2370
	private static List<MonoUpdatable> toDestroyBuffer = new List<MonoUpdatable>();

	// Token: 0x04000943 RID: 2371
	private static Queue<MonoBehaviour> destroyedMonos = new Queue<MonoBehaviour>();

	// Token: 0x04000944 RID: 2372
	private static Queue<GameObject> destroyedObjects = new Queue<GameObject>();

	// Token: 0x04000945 RID: 2373
	public static List<MonoUpdatable> updatables = new List<MonoUpdatable>();

	// Token: 0x04000946 RID: 2374
	private static List<MonoUpdatable> toBeAddedUpdatables = new List<MonoUpdatable>();

	// Token: 0x04000947 RID: 2375
	private static int addedUpdatables = 0;

	// Token: 0x04000948 RID: 2376
	public static Updater.UpdatableComparer updateComparer = new Updater.UpdatableComparer();

	// Token: 0x04000949 RID: 2377
	private static List<MonoUpdatable> toBeAddedPrefab = new List<MonoUpdatable>();

	// Token: 0x0400094A RID: 2378
	private static int prefabsAdded = 0;

	// Token: 0x0400094B RID: 2379
	private static bool registeringAPrefab = false;

	// Token: 0x0400094C RID: 2380
	private static Unity.Mathematics.Random random = new Unity.Mathematics.Random(37U);

	// Token: 0x0400094D RID: 2381
	private static int hitStopFrames;

	// Token: 0x0400094E RID: 2382
	public static Fix standardFixedDeltaTime = (Fix)0.016666668f;

	// Token: 0x0400094F RID: 2383
	public static Fix SimTimePassed = Fix.Zero;

	// Token: 0x04000950 RID: 2384
	public static Fix SimTimeSinceLevelLoaded = Fix.Zero;

	// Token: 0x04000951 RID: 2385
	public static int SimulationTicks = 0;

	// Token: 0x04000952 RID: 2386
	public static bool gameHasStopped = false;

	// Token: 0x04000953 RID: 2387
	public bool autoUpdate;

	// Token: 0x04000954 RID: 2388
	private float autoUpdateAccum;

	// Token: 0x02000197 RID: 407
	public class UpdatableComparer : IComparer<MonoUpdatable>
	{
		// Token: 0x06000D28 RID: 3368 RVA: 0x00078AB1 File Offset: 0x00076CB1
		public int Compare(MonoUpdatable x, MonoUpdatable y)
		{
			if (x.GetHashCode() != y.GetHashCode())
			{
				int hierarchyNumber = x.HierarchyNumber;
				int hierarchyNumber2 = y.HierarchyNumber;
			}
			return x.HierarchyNumber - y.HierarchyNumber;
		}
	}
}
