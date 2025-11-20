using System;
using System.Collections.Generic;
using System.IO;
using Steamworks.Data;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Token: 0x020000B6 RID: 182
public class Host : MonoBehaviour
{
	// Token: 0x1700007C RID: 124
	// (get) Token: 0x060006A7 RID: 1703 RVA: 0x00046BD4 File Offset: 0x00044DD4
	public static int CurrentDelayBufferSize
	{
		get
		{
			if (!GameLobby.isOnlineGame)
			{
				return 0;
			}
			return Host.delayBufferSize;
		}
	}

	// Token: 0x060006A8 RID: 1704 RVA: 0x00046BE4 File Offset: 0x00044DE4
	private void OnApplicationQuit()
	{
	}

	// Token: 0x060006A9 RID: 1705 RVA: 0x00046BE8 File Offset: 0x00044DE8
	private static Host.ReplayFile[] FindReplayFiles(FileInfo[] files)
	{
		Host.ReplayFile[] array = new Host.ReplayFile[files.Length];
		for (int i = 0; i < array.Length; i++)
		{
			int length = files[i].Name.LastIndexOf('.');
			string s = files[i].Name.Substring(0, length);
			int number = 0;
			if (!int.TryParse(s, out number))
			{
				throw new Exception("replay of strange name in replays folder \"" + files[i].Name + "\" all replays need to be named a NUMBER.rep. ");
			}
			array[i].info = files[i];
			array[i].number = number;
		}
		Array.Sort<Host.ReplayFile>(array, delegate(Host.ReplayFile x, Host.ReplayFile y)
		{
			if (x.number < y.number)
			{
				return -1;
			}
			if (x.number > y.number)
			{
				return 1;
			}
			return 0;
		});
		return array;
	}

	// Token: 0x060006AA RID: 1706 RVA: 0x00046C98 File Offset: 0x00044E98
	public static void PrepareReplaySaving()
	{
		try
		{
			Host.replaysSaved = 0;
			FileInfo[] files = Directory.CreateDirectory(Application.persistentDataPath + "/replays").GetFiles();
			Host.ReplayFile[] array = Host.FindReplayFiles(files);
			if (array.Length != 0)
			{
				Host.replaysSaved = array[array.Length - 1].number;
			}
			else
			{
				Host.replaysSaved = 0;
			}
			if (files.Length > 1000)
			{
				int num = files.Length - 1000;
				for (int i = 0; i < num; i++)
				{
					FileInfo info = array[i].info;
					if (info != null)
					{
						info.Delete();
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Failed to initialize replays. turning off replay function " + ex.Message);
			Host.recordReplay = false;
		}
	}

	// Token: 0x060006AB RID: 1707 RVA: 0x00046D58 File Offset: 0x00044F58
	public void RecordReplayFrame(InputPacketQuad quadToSave)
	{
		this.inputRecording.Add(quadToSave);
	}

	// Token: 0x060006AC RID: 1708 RVA: 0x00046D68 File Offset: 0x00044F68
	public void SaveReplay()
	{
		Updater.gameHasStopped = true;
		if (Host.recordReplay && this.inputRecording.Count != 0 && !(SteamManager.instance == null))
		{
			string str = Application.persistentDataPath + "/replays/";
			byte[] bytes = NetworkTools.SerializeReplay_compressed(this.inputRecording, this.EncodedStartRequest);
			Host.replaysSaved++;
			string str2 = str + Host.replaysSaved.ToString() + ".rep";
			File.WriteAllBytes(str + Host.replaysSaved.ToString() + ".rep", bytes);
			Debug.Log("saved replay " + str2);
		}
		this.inputRecording.Clear();
	}

	// Token: 0x060006AD RID: 1709 RVA: 0x00046E17 File Offset: 0x00045017
	private void Start()
	{
		if (this.PlayReplayInEditor)
		{
			Settings.Get().NumberOfAbilities = (int)SteamManager.startParameters.nrOfAbilites;
		}
	}

	// Token: 0x060006AE RID: 1710 RVA: 0x00046E38 File Offset: 0x00045038
	private void OnLevelWasLoaded(int level)
	{
		if (this.PlayReplayInEditor && level != 0 && level != 1)
		{
			if (Host.replayLevelsLoaded > 0)
			{
				Application.Quit();
				return;
			}
			MonoBehaviour.print("loaded level " + level.ToString());
			Host.replayLevelsLoaded++;
		}
	}

	// Token: 0x060006AF RID: 1711 RVA: 0x00046E84 File Offset: 0x00045084
	private void Awake()
	{
		if (!this.PlayReplayInEditor)
		{
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			for (int i = 0; i < commandLineArgs.Length; i++)
			{
				if (commandLineArgs[i].EndsWith(".rep"))
				{
					if (File.Exists(commandLineArgs[i]))
					{
						bool flag = true;
						Host.replayPath = commandLineArgs[i];
						Debug.Log("found a valid .rep argument: " + commandLineArgs[i]);
						if (flag)
						{
							SceneManager.LoadScene("Replay");
						}
						return;
					}
					Debug.Log("found .rep argument, but can't find the file: " + commandLineArgs[i]);
				}
			}
		}
		if (this.PlayReplayInEditor)
		{
			Host.recordReplay = false;
			string text = Host.replayPath;
			if (text != null)
			{
				StartRequestPacket startRequestPacket;
				this.replay = NetworkTools.ReadCompressedReplay(File.ReadAllBytes(text), out startRequestPacket);
				SteamManager.startParameters = startRequestPacket;
				GameLobby.isPlayingAReplay = true;
				this.clients = new List<Client>();
				for (int j = 0; j < (int)(startRequestPacket.nrOfPlayers - 1); j++)
				{
					this.clients.Add(new Client(1, new SteamConnection()));
				}
			}
		}
		if (!Host.isLoaded)
		{
			UnityEngine.Object.DontDestroyOnLoad(this);
			UnityEngine.Object.DontDestroyOnLoad(this.DebugTextRenderer);
			Host.isLoaded = true;
		}
	}

	// Token: 0x060006B0 RID: 1712 RVA: 0x00046F98 File Offset: 0x00045198
	public static InputPacket CurrentInputAsPacket(int hostPlayerId, uint inputPacketsSent, TimedInputPacket[] inputHistory)
	{
		Player player = PlayerHandler.Get().GetPlayer(hostPlayerId);
		Player.InputProfile rawInputProfile = player.GetRawInputProfile();
		InputPacket result = default(InputPacket);
		result.seqNumber = inputPacketsSent;
		result.joystickAngle = rawInputProfile.joystickAngleByte;
		result.jump = rawInputProfile.jumpButton_IS_DOWN;
		result.ab1 = rawInputProfile.firstAbilityButton_IS_DOWN;
		result.ab2 = rawInputProfile.secondAbilityButton_IS_DOWN;
		result.ab3 = rawInputProfile.thirdAbilityButton_IS_DOWN;
		result.select = rawInputProfile.selectButton_IS_DOWN;
		result.start = rawInputProfile.startButton_IS_DOWN;
		result.w = rawInputProfile.w_IS_DOWN;
		result.a = rawInputProfile.a_IS_DOWN;
		result.s = rawInputProfile.s_IS_DOWN;
		result.d = rawInputProfile.d_IS_DOWN;
		int currentDelayBufferSize = Host.CurrentDelayBufferSize;
		if (player.InPlatformTransform && player.UsesKeyboardAndMouse && currentDelayBufferSize != 0)
		{
			Vec2 vec = player.CustomAimAbilityPosition;
			for (int i = currentDelayBufferSize; i >= 0; i--)
			{
				Vec2 aimVector = Player.InputProfile.inputVectorFromByte(inputHistory[i].input.joystickAngle);
				vec = PlatformTransform.EstimateCursorPosition(vec, aimVector);
			}
			Vector2 b = (Vector2)vec;
			Vector2 v = player.mouseWorldPos - b;
			if (v.SqrMagnitude() < 0.2f)
			{
				v = Vector2.zero;
			}
			else
			{
				v = v.normalized;
			}
			result.joystickAngle = Player.InputProfile.JoyStickAngleByteFromVector((Vec2)v);
		}
		return result;
	}

	// Token: 0x060006B1 RID: 1713 RVA: 0x00047104 File Offset: 0x00045304
	private byte TargetPlayoutDelay(uint seqNum)
	{
		double num = -1.0;
		for (int i = 0; i < this.clients.Count; i++)
		{
			if (this.clients[i].ping < 0.0)
			{
				return 0;
			}
			double num2 = this.clients[i].lagEstimateMillis + this.clients[i].lagstandardDeviation * this.StandardDeviationMultiple;
			if (num2 > num)
			{
				num = num2;
			}
		}
		byte b = (byte)Math.Min(Math.Max(1.0, this.extraDelayBuffer + num / 16.667), 32.0);
		if ((byte)Host.delayBufferSize > b)
		{
			b = (byte)Math.Min(Math.Max(1.0, this.delayBufferDecreaseResistence + this.extraDelayBuffer + num / 16.667), 32.0);
		}
		return b;
	}

	// Token: 0x060006B2 RID: 1714 RVA: 0x000471F4 File Offset: 0x000453F4
	public void ReadPacket(byte[] bytes, int size)
	{
		int num = 0;
		if (bytes != null && size >= 1)
		{
			byte b = bytes[0];
			for (int i = 0; i < this.clients.Count; i++)
			{
				if ((byte)this.clients[i].PlayerId == b)
				{
					num = i;
					break;
				}
			}
			if (num < 0 || num >= this.clients.Count)
			{
				return;
			}
		}
		if (size == 6)
		{
			Ack ack = NetworkTools.ReadAck(bytes, ref this.uintConversionArray);
			long ticks = DateTime.UtcNow.Ticks;
			this.clients[num].receivedAckQueue.Enqueue(new TimedAck
			{
				seqNumber = ack.seqNumber,
				TimeOfArrivalTicks = ticks,
				level = ack.level
			});
			return;
		}
		if (size != 83 && size != 67)
		{
			if (size == 14)
			{
				ChecksumPacket item = NetworkTools.ReadChecksum(ref bytes, ref this.ulongConversionArray, ref this.uintConversionArray);
				this.clients[num].checksumPacketQueue.Enqueue(item);
			}
			return;
		}
		if (NetworkTools.ReadInputPacketUpdateLevel(bytes) != Host.level)
		{
			return;
		}
		uint num2 = NetworkTools.ReadInputPacketUpdateSeqNum(bytes, ref this.uintConversionArray);
		if ((ulong)num2 % (ulong)((long)Host.PingMeasurmentsRate) == 1UL && num2 > this.clients[num].InputPacketsReceived)
		{
			NetworkTools.EncodeAckForNetwork(ref this.dataBufferAck, new Ack
			{
				seqNumber = num2,
				playerId = (byte)this.localPlayerId,
				level = Host.level
			});
			this.clients[num].SendPacket(this.dataBufferAck, this.ExtraInputDelayMillis, this.ExtraInputDelayVariation, SendType.NoNagle);
		}
		bool usesKeyboardAndMouse = size == 83;
		InputPacketUpdate item2 = NetworkTools.ReadInputPacketUpdate(bytes, size, ref this.uintConversionArray);
		if (PlayerHandler.Get() != null)
		{
			PlayerHandler.Get().GetPlayer(this.clients[num].PlayerId).UsesKeyboardAndMouse = usesKeyboardAndMouse;
		}
		this.clients[num].receivedPackets.Enqueue(item2);
	}

	// Token: 0x060006B3 RID: 1715 RVA: 0x000473E7 File Offset: 0x000455E7
	public void DeInit()
	{
		this.hasBeenInitialized = false;
	}

	// Token: 0x060006B4 RID: 1716 RVA: 0x000473F0 File Offset: 0x000455F0
	public void ClearClients()
	{
		this.clients.Clear();
	}

	// Token: 0x060006B5 RID: 1717 RVA: 0x00047400 File Offset: 0x00045600
	public void ReInit()
	{
		List<Client> list = new List<Client>();
		for (int i = 0; i < this.clients.Count; i++)
		{
			list.Add(new Client(this.clients[i]));
		}
		this.Init(list, this.localPlayerId, GameSession.CurrentLevel(), (int)SteamManager.startParameters.frameBufferSize, SteamManager.instance.checkForDesyncs);
	}

	// Token: 0x060006B6 RID: 1718 RVA: 0x00047468 File Offset: 0x00045668
	public void Init(List<Client> clients, int localPlayerId, byte currentLevel, int sizeOfDelayBuffer = 4, bool checkForDesyncs = false)
	{
		Host.level = currentLevel;
		this.hasBeenInitialized = true;
		Application.targetFrameRate = 60;
		QualitySettings.vSyncCount = 0;
		this.InputBuffer.Clear();
		this.inputHistory = new TimedInputPacket[32];
		this.sentPacketHistory.Clear();
		this.lastRebroadcastTime = Time.unscaledTime;
		this.previousInputQuad = default(InputPacketQuad);
		this.simulationTicksPassed = 0U;
		this.timePassed = 0f;
		this.timeSpentHalted = 0f;
		this.UpdatesPlacedInDelayBuffer = 0;
		this.allClientsSynced = false;
		this.inputPacketsSent = 0U;
		Updater.ReInit();
		Environment.GetCommandLineArgs();
		int count = clients.Count;
		this.clients = clients;
		this.localPlayerId = localPlayerId;
		Host.delayBufferSize = sizeOfDelayBuffer;
		this.broadcastChecksums = checkForDesyncs;
		if (Host.recordReplay)
		{
			this.inputRecording.Clear();
		}
		if (this.PlayReplayInEditor)
		{
			return;
		}
		for (int i = 0; i < clients.Count; i++)
		{
			clients[i].inputReceivedTimeStamp = Time.unscaledTime;
		}
		this.targetDelayBufferSize = Host.delayBufferSize;
		this.dataBufferWASD = new byte[83];
		this.dataBufferNoWASD = new byte[67];
		this.dataBufferAck = new byte[6];
	}

	// Token: 0x060006B7 RID: 1719 RVA: 0x00047598 File Offset: 0x00045798
	private void UpdateLocalInputHistory()
	{
		InputPacket inputPacket = Host.CurrentInputAsPacket(this.localPlayerId, this.inputPacketsSent, this.inputHistory);
		for (int i = this.inputHistory.Length - 1; i > 0; i--)
		{
			this.inputHistory[i] = this.inputHistory[i - 1];
		}
		if (this.AdaptiveInputDelayBuffer)
		{
			if (this.inputPacketsSent % 32U == 0U)
			{
				inputPacket.targetDelayBufferSize = this.TargetPlayoutDelay(this.inputPacketsSent);
			}
			else
			{
				inputPacket.targetDelayBufferSize = this.inputHistory[0].input.targetDelayBufferSize;
			}
		}
		this.inputHistory[0] = new TimedInputPacket
		{
			input = inputPacket,
			TimeSentTicks = DateTime.UtcNow.Ticks
		};
		this.sentPacketHistory.Enqueue(inputPacket);
	}

	// Token: 0x060006B8 RID: 1720 RVA: 0x00047670 File Offset: 0x00045870
	private void BroadcastInputPacket()
	{
		bool usesKeyboardAndMouse = PlayerHandler.Get().GetPlayer(this.localPlayerId).UsesKeyboardAndMouse;
		if (this.allClientsSynced)
		{
			this.inputPacketsSent += 1U;
			this.UpdateLocalInputHistory();
		}
		byte[] data = usesKeyboardAndMouse ? this.dataBufferWASD : this.dataBufferNoWASD;
		NetworkTools.EncodeInputForNetwork(ref data, Host.level, this.inputHistory, usesKeyboardAndMouse, (byte)this.localPlayerId, this.timePassed);
		for (int i = 0; i < this.clients.Count; i++)
		{
			if (this.packetLoss == 0f || UnityEngine.Random.value > this.packetLoss)
			{
				this.clients[i].SendPacket(data, this.ExtraInputDelayMillis, this.ExtraInputDelayVariation, SendType.NoNagle);
			}
		}
		this.lastSentPacketData = data;
	}

	// Token: 0x060006B9 RID: 1721 RVA: 0x00047738 File Offset: 0x00045938
	private void SendChecksumToPlayer1(uint seqNum)
	{
		if (this.localPlayerId == 1)
		{
			string value = Updater.SerializeState();
			ulong checkSum = Updater.ComputeChecksum();
			for (int i = 0; i < this.clients.Count; i++)
			{
				this.clients[i].serializedStates.Add(seqNum, value);
				this.clients[i].localChecksums.Add(new ChecksumPacket
				{
					seqNumber = seqNum,
					checkSum = checkSum,
					level = Host.level
				});
			}
			return;
		}
		ulong checksum = Updater.ComputeChecksum();
		for (int j = 0; j < this.clients.Count; j++)
		{
			if (this.clients[j].PlayerId == 1)
			{
				this.clients[j].SendChecksum(seqNum, Host.level, checksum, (byte)this.localPlayerId);
				return;
			}
		}
	}

	// Token: 0x060006BA RID: 1722 RVA: 0x0004781C File Offset: 0x00045A1C
	private void RebroadcastLastInputPacket()
	{
		for (int i = 0; i < this.clients.Count; i++)
		{
			if (UnityEngine.Random.value > this.packetLoss)
			{
				this.clients[i].SendPacket(this.lastSentPacketData, this.ExtraInputDelayMillis, this.ExtraInputDelayVariation, SendType.NoNagle);
			}
		}
	}

	// Token: 0x060006BB RID: 1723 RVA: 0x00047870 File Offset: 0x00045A70
	private void ProcessNetworkPackets()
	{
		if (this.clients.Count == 0)
		{
			MonoBehaviour.print("There are no clients");
		}
		for (int i = 0; i < this.clients.Count; i++)
		{
			if (!this.clients[i].steamConnection.Connected && !this.clients[i].steamConnection.Connecting)
			{
				MonoBehaviour.print(" a client is not connected nor connecting");
			}
		}
		bool flag = true;
		for (int j = 0; j < this.clients.Count; j++)
		{
			this.clients[j].ProcessNetworkPackets(Time.unscaledTime, this.inputHistory, this.AdaptiveInputDelayBuffer, (byte)this.localPlayerId);
			flag &= this.clients[j].HasReceivedSyncAck;
			flag &= this.clients[j].HasSentSyncAck;
		}
		if (flag && !this.allClientsSynced)
		{
			this.allClientsSynced = true;
			for (int k = 0; k < Host.delayBufferSize; k++)
			{
				InputPacketQuad item = default(InputPacketQuad);
				this.InputBuffer.Enqueue(item);
			}
		}
		if (this.allClientsSynced)
		{
			uint num = uint.MaxValue;
			for (int l = 0; l < this.clients.Count; l++)
			{
				if (this.clients[l].InputPacketsReceived < num)
				{
					num = this.clients[l].InputPacketsReceived;
				}
			}
			if (this.inputPacketsSent < num)
			{
				num = this.inputPacketsSent;
			}
			int num2 = (int)(num - (uint)this.UpdatesPlacedInDelayBuffer);
			for (int m = 0; m < num2; m++)
			{
				InputPacketQuad item2 = default(InputPacketQuad);
				for (int n = 0; n < this.clients.Count; n++)
				{
					InputPacket inputPacket = this.clients[n].inputHistory.Dequeue();
					switch (this.clients[n].PlayerId)
					{
					case 1:
						item2.p1 = inputPacket;
						break;
					case 2:
						item2.p2 = inputPacket;
						break;
					case 3:
						item2.p3 = inputPacket;
						break;
					case 4:
						item2.p4 = inputPacket;
						break;
					}
				}
				InputPacket inputPacket2 = this.sentPacketHistory.Dequeue();
				switch (this.localPlayerId)
				{
				case 1:
					item2.p1 = inputPacket2;
					break;
				case 2:
					item2.p2 = inputPacket2;
					break;
				case 3:
					item2.p3 = inputPacket2;
					break;
				case 4:
					item2.p4 = inputPacket2;
					break;
				}
				this.InputBuffer.Enqueue(item2);
				this.UpdatesPlacedInDelayBuffer++;
			}
			try
			{
				if (this.localPlayerId == 1)
				{
					for (int num3 = 0; num3 < this.clients.Count; num3++)
					{
						this.clients[num3].CheckForDesyncs();
					}
				}
			}
			catch (Exception ex)
			{
				string str = "Desync occured, ending game ";
				Exception ex2 = ex;
				Debug.LogError(str + ((ex2 != null) ? ex2.ToString() : null));
				GameSessionHandler.EndGameImmediately();
			}
		}
	}

	// Token: 0x060006BC RID: 1724 RVA: 0x00047B84 File Offset: 0x00045D84
	public float EstimateTimePassedDelta()
	{
		float num = 0f;
		for (int i = 0; i < this.timePassedDeltas.array.Length; i++)
		{
			num += this.timePassedDeltas.array[i];
		}
		return num / (float)this.timePassedDeltas.Length;
	}

	// Token: 0x060006BD RID: 1725 RVA: 0x00047BD0 File Offset: 0x00045DD0
	private void UpdateTimePassed(float delta)
	{
		this.timePassed += delta;
		for (int i = 0; i < this.timePassedDeltas.array.Length; i++)
		{
			this.timePassedDeltas.array[i] -= delta;
		}
	}

	// Token: 0x060006BE RID: 1726 RVA: 0x00047C1C File Offset: 0x00045E1C
	private void GoToNextReplay()
	{
		Host.replayLevelsLoaded = 0;
		FileInfo[] files = Directory.CreateDirectory(Application.persistentDataPath + "/replays").GetFiles();
		Array.Sort<FileInfo>(files, (FileInfo x, FileInfo y) => x.CreationTime.CompareTo(y.CreationTime));
		int num = -1;
		string b = Host.replayPath.Replace("/", "\\");
		for (int i = 0; i < files.Length; i++)
		{
			if (files[i].FullName == b)
			{
				num = i;
			}
		}
		int num2 = (num + 1) % Math.Max(files.Length, 1);
		if (num2 >= files.Length)
		{
			Application.Quit();
			return;
		}
		Host.replayPath = files[num2].FullName;
		Host.recordReplay = false;
		string text = Host.replayPath;
		if (text != null)
		{
			StartRequestPacket startRequestPacket;
			try
			{
				this.replay = NetworkTools.ReadCompressedReplay(File.ReadAllBytes(text), out startRequestPacket);
				MonoBehaviour.print("Loaded replay: " + files[num2].Name);
			}
			catch (Exception ex)
			{
				Debug.LogError("could not load next replay: " + files[num2].Name + "file possibly corrupted " + ex.Message);
				Application.Quit();
				return;
			}
			SteamManager.startParameters = startRequestPacket;
			GameLobby.isPlayingAReplay = true;
			this.clients = new List<Client>();
			for (int j = 0; j < (int)(startRequestPacket.nrOfPlayers - 1); j++)
			{
				this.clients.Add(new Client(1, new SteamConnection()));
			}
		}
		Updater.PreLevelLoad();
		this.Init(this.clients, 1, SteamManager.startParameters.currentLevel, 4, false);
		CharacterSelectHandler_online.ForceStartGame(this.playerColors);
		Updater.PostLevelLoad();
		List<Player> list = PlayerHandler.Get().PlayerList();
		for (int k = 0; k < list.Count; k++)
		{
			if (list[k].Id == 1)
			{
				list[k].UsesKeyboardAndMouse = (SteamManager.startParameters.p1_id > 0UL);
			}
			else if (list[k].Id == 2)
			{
				list[k].UsesKeyboardAndMouse = (SteamManager.startParameters.p2_id > 0UL);
			}
			else if (list[k].Id == 3)
			{
				list[k].UsesKeyboardAndMouse = (SteamManager.startParameters.p3_id > 0UL);
			}
			else if (list[k].Id == 4)
			{
				list[k].UsesKeyboardAndMouse = (SteamManager.startParameters.p4_id > 0UL);
			}
		}
	}

	// Token: 0x060006BF RID: 1727 RVA: 0x00047EAC File Offset: 0x000460AC
	private void Update()
	{
		if (!this.PlayReplayInEditor && this.clients != null && this.clients.Count > 0)
		{
			for (int i = this.clients.Count - 1; i >= 0; i--)
			{
				bool flag = false;
				for (int j = 0; j < SteamManager.instance.connectedPlayers.Count; j++)
				{
					if (SteamManager.instance.connectedPlayers[j].id == this.clients[i].Id)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					Host.disconnectedPlayerName = this.clients[i].steamConnection.steamName;
					Host.disconnectedPlayerId = this.clients[i].PlayerId;
					if (SceneManager.GetActiveScene().buildIndex < 6 && GameLobby.isOnlineGame)
					{
						this.clients.Clear();
						Debug.Log("A client was disconnected, abandoning lobby");
						GameSessionHandler.LeaveGame(true, false);
						return;
					}
					this.clients.RemoveAt(i);
				}
			}
			if (this.clients.Count == 0)
			{
				GameSessionHandler.LeaveGame(false, false);
				return;
			}
		}
		if (this.PlayReplayInEditor && SceneManager.GetActiveScene().name == "Replay")
		{
			this.Init(this.clients, 1, SteamManager.startParameters.currentLevel, 4, false);
			CharacterSelectHandler_online.ForceStartGame(this.playerColors);
			List<Player> list = PlayerHandler.Get().PlayerList();
			for (int k = 0; k < list.Count; k++)
			{
				if (list[k].Id == 1)
				{
					list[k].UsesKeyboardAndMouse = (SteamManager.startParameters.p1_id > 0UL);
				}
				else if (list[k].Id == 2)
				{
					list[k].UsesKeyboardAndMouse = (SteamManager.startParameters.p2_id > 0UL);
				}
				else if (list[k].Id == 3)
				{
					list[k].UsesKeyboardAndMouse = (SteamManager.startParameters.p3_id > 0UL);
				}
				else if (list[k].Id == 4)
				{
					list[k].UsesKeyboardAndMouse = (SteamManager.startParameters.p4_id > 0UL);
				}
			}
			return;
		}
		if (GameLobby.isPlayingAReplay && ((Keyboard.current != null && Keyboard.current.f10Key.wasPressedThisFrame) || Host.goToNextReplay))
		{
			Host.goToNextReplay = false;
			this.GoToNextReplay();
			return;
		}
		if (!this.hasBeenInitialized)
		{
			return;
		}
		if (this.replay != null && GameLobby.isPlayingAReplay)
		{
			this.PlayReplayUpdate();
			return;
		}
		this.ProcessNetworkPackets();
		if (!this.allClientsSynced)
		{
			if (this.timeSinceLastBroadcast > 0.016666668f)
			{
				this.BroadcastInputPacket();
				this.timeSinceLastBroadcast = 0f;
			}
			this.timeSinceLastBroadcast += Time.deltaTime;
			return;
		}
		float b = 8f * (float)GameTime.FixedTimeStep;
		this.timePassed += Mathf.Min(Time.deltaTime, b);
		bool isCatchingUp = false;
		bool flag2 = false;
		int team = PlayerHandler.Get().GetPlayer(this.localPlayerId).Team;
		for (int l = 0; l < this.clients.Count; l++)
		{
			if (PlayerHandler.Get().GetPlayer(this.clients[l].PlayerId).Team != team)
			{
				flag2 = true;
			}
		}
		if (!flag2)
		{
			SteamManager.ForceBacktoAbilitySelect();
		}
		if (this.localPlayerId != 1 && this.clients.Count != 0)
		{
			Client client = this.clients[0];
			for (int m = 0; m < this.clients.Count; m++)
			{
				if (this.clients[m].PlayerId == 1)
				{
					client = this.clients[m];
					break;
				}
			}
			if (client.newTimePassed)
			{
				float num = client.latestTimePassedReceived + (float)client.lagEstimateMillis * 0.001f;
				client.newTimePassed = false;
				float num2 = num - this.timePassed;
				this.timePassedDeltas.Add(num2);
				num2 = this.EstimateTimePassedDelta();
				if (num2 > this.catchupWindow)
				{
					this.UpdateTimePassed(num2);
					isCatchingUp = true;
					MonoBehaviour.print("catching up on frame:" + Updater.SimulationTicks.ToString() + ", timeDiff: " + num2.ToString());
				}
				else if (num2 < -this.catchupWindow)
				{
					this.UpdateTimePassed(num2);
					isCatchingUp = true;
					MonoBehaviour.print("slowing down on frame:" + Updater.SimulationTicks.ToString() + ", timeDiff: " + num2.ToString());
				}
			}
		}
		for (;;)
		{
			double num3 = (double)Updater.SimulationTicks * (double)GameTime.FixedTimeStep;
			if ((double)this.timePassed - num3 < (double)GameTime.FixedTimeStep)
			{
				goto IL_8F4;
			}
			if (this.InputBuffer.Count == 0)
			{
				break;
			}
			this.timeSpentHalted = 0f;
			InputPacketQuad inputPacketQuad = this.InputBuffer.Dequeue();
			if (Host.recordReplay)
			{
				this.inputRecording.Add(inputPacketQuad);
			}
			if (this.AdaptiveInputDelayBuffer)
			{
				uint num4 = (inputPacketQuad.p1.seqNumber > inputPacketQuad.p2.seqNumber) ? inputPacketQuad.p1.seqNumber : inputPacketQuad.p2.seqNumber;
				num4 = ((num4 > inputPacketQuad.p3.seqNumber) ? num4 : inputPacketQuad.p3.seqNumber);
				num4 = ((num4 > inputPacketQuad.p4.seqNumber) ? num4 : inputPacketQuad.p4.seqNumber);
				if (num4 % 32U == 0U)
				{
					int num5 = Mathf.Max(Mathf.Max(Mathf.Max((int)this.previousInputQuad.p1.targetDelayBufferSize, (int)this.previousInputQuad.p2.targetDelayBufferSize), (int)this.previousInputQuad.p3.targetDelayBufferSize), (int)this.previousInputQuad.p4.targetDelayBufferSize);
					if (num5 > 0)
					{
						this.targetDelayBufferSize = num5;
					}
				}
				if (this.targetDelayBufferSize > Host.delayBufferSize)
				{
					Host.delayBufferSize++;
					this.BroadcastInputPacket();
					this.BroadcastInputPacket();
				}
				else if (this.targetDelayBufferSize < Host.delayBufferSize)
				{
					Host.delayBufferSize--;
				}
				else
				{
					this.BroadcastInputPacket();
				}
			}
			else
			{
				this.BroadcastInputPacket();
			}
			this.lastRebroadcastTime = Time.unscaledTime;
			Player player = PlayerHandler.Get().GetPlayer(1);
			Player player2 = PlayerHandler.Get().GetPlayer(2);
			Player player3 = PlayerHandler.Get().GetPlayer(3);
			Player player4 = PlayerHandler.Get().GetPlayer(4);
			if (player != null)
			{
				player.OverrideInputWithNetworkInput(inputPacketQuad.p1);
			}
			if (player2 != null)
			{
				player2.OverrideInputWithNetworkInput(inputPacketQuad.p2);
			}
			if (player3 != null)
			{
				player3.OverrideInputWithNetworkInput(inputPacketQuad.p3);
			}
			if (player4 != null)
			{
				player4.OverrideInputWithNetworkInput(inputPacketQuad.p4);
			}
			this.previousInputQuad = inputPacketQuad;
			try
			{
				Updater.TickSimulation(GameTime.FixedTimeStep);
			}
			catch (Exception ex)
			{
				string str = "Exception caught in simulation. loading next level as recovery: e = ";
				Exception ex2 = ex;
				Debug.LogError(str + ((ex2 != null) ? ex2.ToString() : null));
				this.simulationTicksPassed += 1U;
				GameSessionHandler.EndGameImmediately();
				return;
			}
			this.simulationTicksPassed += 1U;
			if (this.broadcastChecksums && !GameSessionHandler.GameIsPaused)
			{
				this.SendChecksumToPlayer1(this.simulationTicksPassed);
			}
			if (Updater.LoadedALevelThisUpdate)
			{
				goto Block_61;
			}
		}
		if (this.allClientsSynced && this.clients.Count > 0)
		{
			this.timeSpentHalted += Time.deltaTime;
			float num6 = Time.unscaledTime - this.lastRebroadcastTime;
			int index = 0;
			for (int n = 0; n < this.clients.Count; n++)
			{
				if (this.clients[n].inputReceivedTimeStamp < this.clients[index].inputReceivedTimeStamp)
				{
					index = n;
				}
			}
			float num7 = Time.unscaledTime - this.clients[index].inputReceivedTimeStamp;
			float num8 = 10f;
			if (num7 > num8)
			{
				MonoBehaviour.print("Disconnecting player " + this.clients[index].PlayerId.ToString());
				Debug.LogError("Disconnecting player " + this.clients[index].PlayerId.ToString());
				Host.disconnectedPlayerName = this.clients[index].steamConnection.steamName;
				Host.disconnectedPlayerId = this.clients[index].PlayerId;
				GameSessionHandler.LeaveGame(true, false);
				return;
			}
			if (num7 > 0.53333f)
			{
				if (num6 >= 0.25f)
				{
					this.RebroadcastLastInputPacket();
					this.lastRebroadcastTime = Time.unscaledTime;
				}
			}
			else if (num6 >= 0.016129032f)
			{
				this.RebroadcastLastInputPacket();
				this.lastRebroadcastTime = Time.unscaledTime;
			}
		}
		if (this.clients.Count > 0)
		{
			this.renderDebugText(isCatchingUp);
		}
		this.timePassed -= Time.deltaTime;
		return;
		Block_61:
		Updater.LoadedALevelThisUpdate = false;
		IL_8F4:
		if (this.clients.Count > 0)
		{
			this.renderDebugText(isCatchingUp);
		}
	}

	// Token: 0x060006C0 RID: 1728 RVA: 0x000487D4 File Offset: 0x000469D4
	private void renderDebugText(bool isCatchingUp)
	{
		double num = this.clients[0].lagEstimateMillis + this.clients[0].lagstandardDeviation * this.StandardDeviationMultiple;
		float num2 = Mathf.Clamp01(1f - this.clients[0].AckPacketsReceived * (float)Host.PingMeasurmentsRate / this.inputPacketsSent);
		string text = string.Concat(new string[]
		{
			"\nCurrentFrame = ",
			Updater.SimulationTicks.ToString(),
			"\nTimePassed= ",
			this.timePassed.ToString(),
			"\nPing = ",
			this.clients[0].ping.ToString(),
			"ms\nDelayBufferSize= ",
			Host.delayBufferSize.ToString(),
			"\nTargetDelayBuffer= ",
			this.targetDelayBufferSize.ToString(),
			"\nLagEstimate= ",
			this.clients[0].lagEstimateMillis.ToString(),
			"\nStd = ",
			this.clients[0].lagstandardDeviation.ToString(),
			"\nPlayoutDelay = ",
			num.ToString(),
			"\nPacketLoss= ",
			num2.ToString()
		});
		for (int i = 0; i < this.clients.Count; i++)
		{
			text = string.Concat(new string[]
			{
				text,
				"\nTimePassed",
				this.clients[i].PlayerId.ToString(),
				"= ",
				this.clients[i].latestTimePassedReceived.ToString()
			});
		}
		if (isCatchingUp)
		{
			text += "\nCatching up!";
		}
		this.DebugTextRenderer.SetText(text, true);
	}

	// Token: 0x060006C1 RID: 1729 RVA: 0x000489B8 File Offset: 0x00046BB8
	private void PlayReplayUpdate()
	{
		this.timePassed += Time.deltaTime;
		double num = (double)Updater.SimulationTicks * (double)GameTime.FixedTimeStep;
		int num2 = (int)Mathf.Max((float)((double)this.timePassed - num) / (float)GameTime.FixedTimeStep, 0f);
		num2 = ((num2 > 4) ? 4 : num2);
		if (Keyboard.current.f9Key.IsActuated(0f))
		{
			num2 = 8;
			this.timePassed = (float)(num + (double)GameTime.FixedTimeStep * (double)num2);
		}
		for (int i = 0; i < num2; i++)
		{
			InputPacketQuad inputPacketQuad;
			if (this.replay.Count > 0)
			{
				inputPacketQuad = this.replay.Dequeue();
			}
			else
			{
				inputPacketQuad = default(InputPacketQuad);
			}
			Player player = PlayerHandler.Get().GetPlayer(1);
			Player player2 = PlayerHandler.Get().GetPlayer(2);
			Player player3 = PlayerHandler.Get().GetPlayer(3);
			Player player4 = PlayerHandler.Get().GetPlayer(4);
			if (GameTime.IsTimeStopped())
			{
				if (player != null && player.isProtectedFromTimeStop)
				{
					player.OverrideInputWithNetworkInput(inputPacketQuad.p1);
				}
				if (player2 != null && player2.isProtectedFromTimeStop)
				{
					player2.OverrideInputWithNetworkInput(inputPacketQuad.p2);
				}
				if (player3 != null && player3.isProtectedFromTimeStop)
				{
					player3.OverrideInputWithNetworkInput(inputPacketQuad.p3);
				}
				if (player4 != null && player4.isProtectedFromTimeStop)
				{
					player4.OverrideInputWithNetworkInput(inputPacketQuad.p4);
				}
			}
			else
			{
				if (player != null)
				{
					player.OverrideInputWithNetworkInput(inputPacketQuad.p1);
				}
				if (player2 != null)
				{
					player2.OverrideInputWithNetworkInput(inputPacketQuad.p2);
				}
				if (player3 != null)
				{
					player3.OverrideInputWithNetworkInput(inputPacketQuad.p3);
				}
				if (player4 != null)
				{
					player4.OverrideInputWithNetworkInput(inputPacketQuad.p4);
				}
			}
			Updater.TickSimulation(GameTime.FixedTimeStep);
			if (Updater.LoadedALevelThisUpdate)
			{
				Updater.LoadedALevelThisUpdate = false;
				break;
			}
		}
		if (this.clients.Count > 0)
		{
			this.renderDebugText(false);
		}
	}

	// Token: 0x04000889 RID: 2185
	private TimedInputPacket[] inputHistory = new TimedInputPacket[32];

	// Token: 0x0400088A RID: 2186
	private static int delayBufferSize = 8;

	// Token: 0x0400088B RID: 2187
	private int localPlayerId = 1;

	// Token: 0x0400088C RID: 2188
	[HideInInspector]
	public uint inputPacketsSent;

	// Token: 0x0400088D RID: 2189
	public bool AdaptiveInputDelayBuffer = true;

	// Token: 0x0400088E RID: 2190
	private bool broadcastChecksums;

	// Token: 0x0400088F RID: 2191
	public const int MaxInputDelayBufferSize = 32;

	// Token: 0x04000890 RID: 2192
	public const int MinInputDelayBufferSize = 1;

	// Token: 0x04000891 RID: 2193
	public static bool recordReplay = true;

	// Token: 0x04000892 RID: 2194
	private static Host host;

	// Token: 0x04000893 RID: 2195
	public const int maxReplays = 1000;

	// Token: 0x04000894 RID: 2196
	public static int replaysSaved = 0;

	// Token: 0x04000895 RID: 2197
	[HideInInspector]
	public byte[] EncodedStartRequest;

	// Token: 0x04000896 RID: 2198
	public static int replayLevelsLoaded = 0;

	// Token: 0x04000897 RID: 2199
	public static string replayPath = null;

	// Token: 0x04000898 RID: 2200
	private static bool isLoaded = false;

	// Token: 0x04000899 RID: 2201
	private List<Client> clients;

	// Token: 0x0400089A RID: 2202
	public double StandardDeviationMultiple = 2.0;

	// Token: 0x0400089B RID: 2203
	public double extraDelayBuffer = 2.0;

	// Token: 0x0400089C RID: 2204
	public double delayBufferDecreaseResistence = 0.25;

	// Token: 0x0400089D RID: 2205
	public const int listenPort = 11000;

	// Token: 0x0400089E RID: 2206
	public int ExtraInputDelayMillis = 30;

	// Token: 0x0400089F RID: 2207
	public int ExtraInputDelayVariation;

	// Token: 0x040008A0 RID: 2208
	public static int PingMeasurmentsRate = 4;

	// Token: 0x040008A1 RID: 2209
	private byte[] uintConversionArray = new byte[4];

	// Token: 0x040008A2 RID: 2210
	private byte[] ulongConversionArray = new byte[8];

	// Token: 0x040008A3 RID: 2211
	private byte[] uintConversionHelperArray = new byte[4];

	// Token: 0x040008A4 RID: 2212
	private Queue<InputPacketQuad> replay;

	// Token: 0x040008A5 RID: 2213
	public bool PlayReplayInEditor;

	// Token: 0x040008A6 RID: 2214
	public uint replayToPlay;

	// Token: 0x040008A7 RID: 2215
	[HideInInspector]
	public bool hasBeenInitialized;

	// Token: 0x040008A8 RID: 2216
	[SerializeField]
	private PlayerColors playerColors;

	// Token: 0x040008A9 RID: 2217
	[Range(0f, 1f)]
	public float packetLoss;

	// Token: 0x040008AA RID: 2218
	private byte[] dataBufferWASD;

	// Token: 0x040008AB RID: 2219
	private byte[] dataBufferNoWASD;

	// Token: 0x040008AC RID: 2220
	private byte[] dataBufferAck;

	// Token: 0x040008AD RID: 2221
	private Queue<InputPacket> sentPacketHistory = new Queue<InputPacket>(64);

	// Token: 0x040008AE RID: 2222
	public static byte level = 0;

	// Token: 0x040008AF RID: 2223
	private byte[] lastSentPacketData;

	// Token: 0x040008B0 RID: 2224
	private Queue<InputPacketQuad> InputBuffer = new Queue<InputPacketQuad>();

	// Token: 0x040008B1 RID: 2225
	public TextMeshPro DebugTextRenderer;

	// Token: 0x040008B2 RID: 2226
	private bool allClientsSynced;

	// Token: 0x040008B3 RID: 2227
	private int UpdatesPlacedInDelayBuffer;

	// Token: 0x040008B4 RID: 2228
	private float timePassed;

	// Token: 0x040008B5 RID: 2229
	private const int maxUpdatesPerFrame = 4;

	// Token: 0x040008B6 RID: 2230
	private const float minimumBroadcastTimeBetweenPackets = 0.016666668f;

	// Token: 0x040008B7 RID: 2231
	private float timeSinceLastBroadcast = 10000f;

	// Token: 0x040008B8 RID: 2232
	private const float minimumRebroadcastTime = 0.016129032f;

	// Token: 0x040008B9 RID: 2233
	private float timeSpentHalted;

	// Token: 0x040008BA RID: 2234
	private float lastRebroadcastTime;

	// Token: 0x040008BB RID: 2235
	private const float congestionModeTimeStep = 0.25f;

	// Token: 0x040008BC RID: 2236
	private const float timeHaltedBeforeCongestionMode = 0.53333f;

	// Token: 0x040008BD RID: 2237
	private const float timeHaltedBeforeDisconnect = 10f;

	// Token: 0x040008BE RID: 2238
	private InputPacketQuad previousInputQuad;

	// Token: 0x040008BF RID: 2239
	private int targetDelayBufferSize;

	// Token: 0x040008C0 RID: 2240
	private List<InputPacketQuad> inputRecording = new List<InputPacketQuad>(18000);

	// Token: 0x040008C1 RID: 2241
	private uint simulationTicksPassed;

	// Token: 0x040008C2 RID: 2242
	private bool TEMP_PAUSEMUSIC = true;

	// Token: 0x040008C3 RID: 2243
	public float catchupWindow = 0.008333334f;

	// Token: 0x040008C4 RID: 2244
	private RingBufferSimple<float> timePassedDeltas = new RingBufferSimple<float>(100);

	// Token: 0x040008C5 RID: 2245
	public static string disconnectedPlayerName = null;

	// Token: 0x040008C6 RID: 2246
	public static int disconnectedPlayerId = -1;

	// Token: 0x040008C7 RID: 2247
	public static bool goToNextReplay = false;

	// Token: 0x02000195 RID: 405
	private struct ReplayFile
	{
		// Token: 0x0400100F RID: 4111
		public int number;

		// Token: 0x04001010 RID: 4112
		public FileInfo info;
	}
}
