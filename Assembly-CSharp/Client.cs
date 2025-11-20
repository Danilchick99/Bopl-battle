using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Steamworks;
using Steamworks.Data;
using UnityEngine;

// Token: 0x020000B5 RID: 181
public class Client
{
	// Token: 0x1700007A RID: 122
	// (get) Token: 0x0600069B RID: 1691 RVA: 0x0004620D File Offset: 0x0004440D
	public int PlayerId
	{
		get
		{
			return this.playerId;
		}
	}

	// Token: 0x1700007B RID: 123
	// (get) Token: 0x0600069C RID: 1692 RVA: 0x00046215 File Offset: 0x00044415
	public SteamId Id { get; }

	// Token: 0x0600069D RID: 1693 RVA: 0x00046220 File Offset: 0x00044420
	public Client(Client oldClient)
	{
		this.playerId = oldClient.playerId;
		this.steamConnection = oldClient.steamConnection;
		this.connection = oldClient.steamConnection.Connection;
		this.Id = oldClient.Id;
		this.receivedPackets = new ConcurrentQueue<InputPacketUpdate>();
		this.receivedAckQueue = new ConcurrentQueue<TimedAck>();
		this.checksumPacketQueue = new ConcurrentQueue<ChecksumPacket>();
		this.inputHistory = new Queue<InputPacket>(128);
		this.HasReceivedSyncAck = false;
		this.HasSentSyncAck = false;
		this.AcksReceived = 0U;
		this.inputReceivedTimeStamp = 0f;
		this.ping = oldClient.ping;
		this.HighestPing = oldClient.HighestPing;
		this.lagstandardDeviation = oldClient.lagstandardDeviation;
		this.lagEstimateMillis = oldClient.lagEstimateMillis;
	}

	// Token: 0x0600069E RID: 1694 RVA: 0x00046348 File Offset: 0x00044548
	public Client(int playerId, SteamConnection connection)
	{
		this.playerId = playerId;
		this.steamConnection = connection;
		this.connection = connection.Connection;
		this.Id = connection.id;
		this.receivedPackets = new ConcurrentQueue<InputPacketUpdate>();
		this.receivedAckQueue = new ConcurrentQueue<TimedAck>();
		this.checksumPacketQueue = new ConcurrentQueue<ChecksumPacket>();
		this.inputHistory = new Queue<InputPacket>(128);
		this.HasReceivedSyncAck = false;
		this.HasSentSyncAck = false;
		this.AcksReceived = 0U;
		this.inputReceivedTimeStamp = 0f;
		this.ping = -1.0;
		this.HighestPing = -1.0;
	}

	// Token: 0x0600069F RID: 1695 RVA: 0x00046450 File Offset: 0x00044650
	public void SendPacket(byte[] data, int ExtraInputDelayMillis, int ExtraRandomInputDelay, SendType sendType)
	{
		Client.<>c__DisplayClass18_0 CS$<>8__locals1 = new Client.<>c__DisplayClass18_0();
		CS$<>8__locals1.ExtraInputDelayMillis = ExtraInputDelayMillis;
		CS$<>8__locals1.<>4__this = this;
		CS$<>8__locals1.sendType = sendType;
		string.Concat(new string[]
		{
			"Sending packet to ",
			this.Id.ToString(),
			":",
			this.connection.ConnectionName,
			" playerId: ",
			this.playerId.ToString()
		});
		if (CS$<>8__locals1.ExtraInputDelayMillis > 0 || ExtraRandomInputDelay > 0)
		{
			CS$<>8__locals1.randomBonus = (int)(UnityEngine.Random.value * (float)ExtraRandomInputDelay);
			CS$<>8__locals1.dataCopy = new byte[data.Length];
			for (int i = 0; i < data.Length; i++)
			{
				CS$<>8__locals1.dataCopy[i] = data[i];
			}
			Task.Run(delegate()
			{
				Client.<>c__DisplayClass18_0.<<SendPacket>b__0>d <<SendPacket>b__0>d;
				<<SendPacket>b__0>d.<>t__builder = AsyncTaskMethodBuilder.Create();
				<<SendPacket>b__0>d.<>4__this = CS$<>8__locals1;
				<<SendPacket>b__0>d.<>1__state = -1;
				<<SendPacket>b__0>d.<>t__builder.Start<Client.<>c__DisplayClass18_0.<<SendPacket>b__0>d>(ref <<SendPacket>b__0>d);
				return <<SendPacket>b__0>d.<>t__builder.Task;
			});
			return;
		}
		this.connection.SendMessage(data, CS$<>8__locals1.sendType);
	}

	// Token: 0x060006A0 RID: 1696 RVA: 0x0004653C File Offset: 0x0004473C
	private void SendAck(uint seqNum, byte localPlayerId)
	{
		NetworkTools.EncodeAckForNetwork(ref this.ackBuffer, new Ack
		{
			seqNumber = seqNum,
			playerId = localPlayerId,
			level = Host.level
		});
		this.connection.SendMessage(this.ackBuffer, SendType.NoNagle);
	}

	// Token: 0x060006A1 RID: 1697 RVA: 0x0004658C File Offset: 0x0004478C
	public void SendChecksum(uint seqNum, byte level, ulong checksum, byte localPlayerId)
	{
		NetworkTools.EncodeCheckSum(ref this.checksumBuffer, seqNum, level, checksum, localPlayerId);
		this.connection.SendMessage(this.checksumBuffer, SendType.Unreliable);
	}

	// Token: 0x060006A2 RID: 1698 RVA: 0x000465B4 File Offset: 0x000447B4
	public void ProcessNetworkPackets(float unscaledCurrentTime, TimedInputPacket[] inputHistory, bool adaptiveInputDelayBuffer, byte localPlayerId)
	{
		bool flag = false;
		while (!this.receivedPackets.IsEmpty)
		{
			InputPacketUpdate inputPacketUpdate;
			if (this.receivedPackets.TryDequeue(out inputPacketUpdate))
			{
				this.inputReceivedTimeStamp = unscaledCurrentTime;
				if (inputPacketUpdate.seqNumber != 0U)
				{
					this.InputUpdatesReceived += 1U;
				}
				if (inputPacketUpdate.seqNumber == 0U)
				{
					if (!flag)
					{
						this.SendAck(0U, localPlayerId);
						flag = true;
						this.HasSentSyncAck = true;
					}
				}
				else if (inputPacketUpdate.seqNumber > this.InputPacketsReceived)
				{
					bool flag2 = this.UpdateInputHistory(inputPacketUpdate);
					this.latestTimePassedReceived = inputPacketUpdate.timePassed;
					this.newTimePassed = true;
					if (flag2)
					{
						this.OutOfOrderUpdates.Add(inputPacketUpdate);
					}
					else
					{
						this.InputPacketsReceived = inputPacketUpdate.seqNumber;
						this.FillHistoryWithOutOfOrderUpdates();
					}
				}
			}
			else
			{
				Debug.LogError("couldnt dequeue a network packet for some reason");
			}
		}
		while (!this.checksumPacketQueue.IsEmpty)
		{
			ChecksumPacket checksumPacket;
			if (this.checksumPacketQueue.TryDequeue(out checksumPacket) && checksumPacket.level == Host.level)
			{
				this.receivedCheckSumPackets.Add(checksumPacket);
			}
		}
		while (!this.receivedAckQueue.IsEmpty)
		{
			TimedAck timedAck;
			if (this.receivedAckQueue.TryDequeue(out timedAck))
			{
				if (timedAck.level == Host.level)
				{
					if (timedAck.seqNumber != 0U)
					{
						this.AckPacketsReceived += 1U;
					}
					if (timedAck.seqNumber == 0U)
					{
						this.HasReceivedSyncAck = true;
						if (this.AcksReceived == 0U)
						{
							this.AcksReceived = 1U;
						}
					}
					else if (timedAck.seqNumber > this.AcksReceived)
					{
						this.AcksReceived = timedAck.seqNumber;
						int i = 0;
						while (i < inputHistory.Length)
						{
							if (timedAck.seqNumber == inputHistory[i].input.seqNumber)
							{
								double num = Client.TicksToMillis(timedAck.TimeOfArrivalTicks - inputHistory[i].TimeSentTicks);
								double val = 1024.0;
								double val2 = 256.0;
								double num2 = this.lagstandardDeviation * 8.0;
								num2 = Math.Min(num2, val);
								num2 = Math.Max(num2, val2);
								if (num > num2)
								{
									num = this.lagEstimateMillis * 2.0 + Math.Max(8.0 * this.lagstandardDeviation, 1.0);
								}
								this.ping = num;
								double num3 = num * 0.5;
								if (this.lagEstimateMillis == 0.0)
								{
									this.lagEstimateMillis = num3;
									break;
								}
								this.lagEstimateMillis = 0.9499999992549419 * this.lagEstimateMillis + 0.05000000074505806 * num3;
								this.lagstandardDeviation = 0.9499999992549419 * this.lagstandardDeviation + 0.05000000074505806 * Math.Abs(num3 - this.lagEstimateMillis);
								break;
							}
							else
							{
								i++;
							}
						}
					}
				}
			}
			else
			{
				Debug.LogError("couldnt dequeue an ack for some reason");
			}
		}
	}

	// Token: 0x060006A3 RID: 1699 RVA: 0x00046899 File Offset: 0x00044A99
	private static double TicksToMillis(long ticks)
	{
		return (double)ticks / 10000.0;
	}

	// Token: 0x060006A4 RID: 1700 RVA: 0x000468A8 File Offset: 0x00044AA8
	private void FillHistoryWithOutOfOrderUpdates()
	{
		for (int i = 0; i < this.OutOfOrderUpdates.Count; i++)
		{
			if (!this.UpdateInputHistory(this.OutOfOrderUpdates[i]))
			{
				this.OutOfOrderUpdates.RemoveAt(i);
				this.FillHistoryWithOutOfOrderUpdates();
				return;
			}
		}
	}

	// Token: 0x060006A5 RID: 1701 RVA: 0x000468F4 File Offset: 0x00044AF4
	public void CheckForDesyncs()
	{
		for (int i = this.localChecksums.Count - 1; i >= 0; i--)
		{
			int j = this.receivedCheckSumPackets.Count - 1;
			while (j >= 0)
			{
				if (this.localChecksums[i].seqNumber == this.receivedCheckSumPackets[j].seqNumber)
				{
					if (this.localChecksums[i].checkSum == this.receivedCheckSumPackets[j].checkSum)
					{
						if (this.serializedStates.ContainsKey(this.localChecksums[i].seqNumber))
						{
							this.serializedStates.Remove(this.localChecksums[i].seqNumber);
						}
						this.localChecksums.RemoveAt(i);
						this.receivedCheckSumPackets.RemoveAt(j);
						break;
					}
					Debug.Log(this.serializedStates[this.localChecksums[i].seqNumber]);
					string[] array = new string[8];
					array[0] = "desync detected on frame ";
					int num = 1;
					ChecksumPacket checksumPacket = this.localChecksums[i];
					array[num] = checksumPacket.seqNumber.ToString();
					array[2] = ", checkSums: p1= ";
					int num2 = 3;
					checksumPacket = this.localChecksums[i];
					array[num2] = checksumPacket.checkSum.ToString();
					array[4] = ", p";
					array[5] = this.playerId.ToString();
					array[6] = "= ";
					int num3 = 7;
					checksumPacket = this.receivedCheckSumPackets[j];
					array[num3] = checksumPacket.checkSum.ToString();
					throw new Exception(string.Concat(array));
				}
				else
				{
					j--;
				}
			}
		}
	}

	// Token: 0x060006A6 RID: 1702 RVA: 0x00046A94 File Offset: 0x00044C94
	private bool UpdateInputHistory(InputPacketUpdate update)
	{
		uint num = this.inputHistoryHeadSeqNum;
		int num2 = (int)(update.seqNumber - num);
		if (num2 > 32)
		{
			return true;
		}
		for (int i = num2 - 1; i >= 0; i--)
		{
			uint num3 = 1U << i;
			InputPacket inputPacket = default(InputPacket);
			inputPacket.jump = ((update.jump & num3) > 0U);
			inputPacket.ab1 = ((update.ab1 & num3) > 0U);
			inputPacket.ab2 = ((update.ab2 & num3) > 0U);
			inputPacket.ab3 = ((update.ab3 & num3) > 0U);
			inputPacket.select = ((update.select & num3) > 0U);
			inputPacket.start = ((update.start & num3) > 0U);
			inputPacket.w = ((update.w & num3) > 0U);
			inputPacket.a = ((update.a & num3) > 0U);
			inputPacket.s = ((update.s & num3) > 0U);
			inputPacket.d = ((update.d & num3) > 0U);
			inputPacket.joystickAngle = update.joystickAngle[i];
			inputPacket.targetDelayBufferSize = update.targetDelayBufferSize;
			inputPacket.seqNumber = num + 1U;
			num += 1U;
			this.inputHistory.Enqueue(inputPacket);
			this.inputHistoryHeadSeqNum = inputPacket.seqNumber;
		}
		return false;
	}

	// Token: 0x0400086B RID: 2155
	private int playerId;

	// Token: 0x0400086C RID: 2156
	public ConcurrentQueue<TimedAck> receivedAckQueue;

	// Token: 0x0400086D RID: 2157
	public ConcurrentQueue<InputPacketUpdate> receivedPackets;

	// Token: 0x0400086E RID: 2158
	public ConcurrentQueue<ChecksumPacket> checksumPacketQueue;

	// Token: 0x0400086F RID: 2159
	public bool HasReceivedSyncAck;

	// Token: 0x04000870 RID: 2160
	public bool HasSentSyncAck;

	// Token: 0x04000871 RID: 2161
	public float inputReceivedTimeStamp;

	// Token: 0x04000872 RID: 2162
	public double ping;

	// Token: 0x04000873 RID: 2163
	public double HighestPing;

	// Token: 0x04000875 RID: 2165
	private Connection connection;

	// Token: 0x04000876 RID: 2166
	public SteamConnection steamConnection;

	// Token: 0x04000877 RID: 2167
	private byte[] ackBuffer = new byte[6];

	// Token: 0x04000878 RID: 2168
	private byte[] checksumBuffer = new byte[14];

	// Token: 0x04000879 RID: 2169
	private byte[] uintConversionArray = new byte[4];

	// Token: 0x0400087A RID: 2170
	public uint AcksReceived;

	// Token: 0x0400087B RID: 2171
	public uint InputPacketsReceived;

	// Token: 0x0400087C RID: 2172
	public Queue<InputPacket> inputHistory;

	// Token: 0x0400087D RID: 2173
	public uint InputUpdatesReceived;

	// Token: 0x0400087E RID: 2174
	private uint inputHistoryHeadSeqNum;

	// Token: 0x0400087F RID: 2175
	public float latestTimePassedReceived;

	// Token: 0x04000880 RID: 2176
	public bool newTimePassed;

	// Token: 0x04000881 RID: 2177
	public uint AckPacketsReceived;

	// Token: 0x04000882 RID: 2178
	public double lagEstimateMillis;

	// Token: 0x04000883 RID: 2179
	public double lagstandardDeviation;

	// Token: 0x04000884 RID: 2180
	private const double rollingAverageWeight = 0.05000000074505806;

	// Token: 0x04000885 RID: 2181
	private List<InputPacketUpdate> OutOfOrderUpdates = new List<InputPacketUpdate>(32);

	// Token: 0x04000886 RID: 2182
	private List<ChecksumPacket> receivedCheckSumPackets = new List<ChecksumPacket>(256);

	// Token: 0x04000887 RID: 2183
	public List<ChecksumPacket> localChecksums = new List<ChecksumPacket>(256);

	// Token: 0x04000888 RID: 2184
	public Dictionary<uint, string> serializedStates = new Dictionary<uint, string>();
}
