using System;
using System.Collections.Generic;
using BoplFixedMath;
using Steamworks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Utilities;

// Token: 0x020000D0 RID: 208
public class Player
{
	// Token: 0x17000082 RID: 130
	// (get) Token: 0x06000720 RID: 1824 RVA: 0x0004EE3F File Offset: 0x0004D03F
	// (set) Token: 0x06000721 RID: 1825 RVA: 0x0004EE47 File Offset: 0x0004D047
	public Vec2 Position { get; set; }

	// Token: 0x06000722 RID: 1826 RVA: 0x0004EE50 File Offset: 0x0004D050
	public void SetPosition(Vec2 pos, SlimeController controller)
	{
		if (controller == null || controller.IsDestroyed)
		{
			return;
		}
		int num = this.comparePriority(controller, this.positionSetterThisFrame);
		if (num > 0 || (num == 0 && this.positionSetterLastFrame == controller))
		{
			this.positionSetterThisFrame = controller;
			this.Position = pos;
		}
	}

	// Token: 0x06000723 RID: 1827 RVA: 0x0004EEA0 File Offset: 0x0004D0A0
	private int comparePriority(SlimeController a, SlimeController b)
	{
		bool flag = a != null && !a.IsDestroyed;
		bool flag2 = b != null && !b.IsDestroyed;
		if (!flag)
		{
			return -1;
		}
		if (!flag2 && flag)
		{
			return 1;
		}
		int count = a.abilities.Count;
		int count2 = b.abilities.Count;
		return count - count2;
	}

	// Token: 0x17000083 RID: 131
	// (get) Token: 0x06000724 RID: 1828 RVA: 0x0004EF01 File Offset: 0x0004D101
	// (set) Token: 0x06000725 RID: 1829 RVA: 0x0004EF09 File Offset: 0x0004D109
	public Fix Scale
	{
		get
		{
			return this.scale;
		}
		set
		{
			this.scale = Fix.Clamp(value, (Fix)0.3, (Fix)3L);
		}
	}

	// Token: 0x17000084 RID: 132
	// (get) Token: 0x06000726 RID: 1830 RVA: 0x0004EF2C File Offset: 0x0004D12C
	// (set) Token: 0x06000727 RID: 1831 RVA: 0x0004EF34 File Offset: 0x0004D134
	public int Id { get; set; }

	// Token: 0x17000085 RID: 133
	// (get) Token: 0x06000728 RID: 1832 RVA: 0x0004EF3D File Offset: 0x0004D13D
	// (set) Token: 0x06000729 RID: 1833 RVA: 0x0004EF45 File Offset: 0x0004D145
	public Material Color { get; set; }

	// Token: 0x17000086 RID: 134
	// (get) Token: 0x0600072A RID: 1834 RVA: 0x0004EF4E File Offset: 0x0004D14E
	// (set) Token: 0x0600072B RID: 1835 RVA: 0x0004EF56 File Offset: 0x0004D156
	public List<GameObject> Abilities { get; set; }

	// Token: 0x17000087 RID: 135
	// (get) Token: 0x0600072C RID: 1836 RVA: 0x0004EF5F File Offset: 0x0004D15F
	// (set) Token: 0x0600072D RID: 1837 RVA: 0x0004EF67 File Offset: 0x0004D167
	public List<Sprite> AbilityIcons { get; set; }

	// Token: 0x17000088 RID: 136
	// (get) Token: 0x0600072E RID: 1838 RVA: 0x0004EF70 File Offset: 0x0004D170
	// (set) Token: 0x0600072F RID: 1839 RVA: 0x0004EF78 File Offset: 0x0004D178
	public int Team { get; set; }

	// Token: 0x17000089 RID: 137
	// (get) Token: 0x06000730 RID: 1840 RVA: 0x0004EF81 File Offset: 0x0004D181
	// (set) Token: 0x06000731 RID: 1841 RVA: 0x0004EF89 File Offset: 0x0004D189
	public bool CanUseAbilities { get; set; } = true;

	// Token: 0x1700008A RID: 138
	// (get) Token: 0x06000732 RID: 1842 RVA: 0x0004EF92 File Offset: 0x0004D192
	// (set) Token: 0x06000733 RID: 1843 RVA: 0x0004EF9A File Offset: 0x0004D19A
	public List<GameObject> CurrentAbilities { get; set; }

	// Token: 0x1700008B RID: 139
	// (get) Token: 0x06000734 RID: 1844 RVA: 0x0004EFA3 File Offset: 0x0004D1A3
	// (set) Token: 0x06000735 RID: 1845 RVA: 0x0004EFAB File Offset: 0x0004D1AB
	public int KillsAtStartOfRound { get; set; }

	// Token: 0x1700008C RID: 140
	// (get) Token: 0x06000736 RID: 1846 RVA: 0x0004EFB4 File Offset: 0x0004D1B4
	// (set) Token: 0x06000737 RID: 1847 RVA: 0x0004EFBC File Offset: 0x0004D1BC
	public int Kills { get; set; }

	// Token: 0x1700008D RID: 141
	// (get) Token: 0x06000738 RID: 1848 RVA: 0x0004EFC5 File Offset: 0x0004D1C5
	// (set) Token: 0x06000739 RID: 1849 RVA: 0x0004EFCD File Offset: 0x0004D1CD
	public int Deaths { get; set; }

	// Token: 0x1700008E RID: 142
	// (get) Token: 0x0600073A RID: 1850 RVA: 0x0004EFD6 File Offset: 0x0004D1D6
	// (set) Token: 0x0600073B RID: 1851 RVA: 0x0004EFDE File Offset: 0x0004D1DE
	public int GamesWon { get; private set; }

	// Token: 0x1700008F RID: 143
	// (get) Token: 0x0600073C RID: 1852 RVA: 0x0004EFE7 File Offset: 0x0004D1E7
	// (set) Token: 0x0600073D RID: 1853 RVA: 0x0004EFEF File Offset: 0x0004D1EF
	public bool IsMostRecentWinner { get; set; }

	// Token: 0x17000090 RID: 144
	// (get) Token: 0x0600073E RID: 1854 RVA: 0x0004EFF8 File Offset: 0x0004D1F8
	public bool IsAlive
	{
		get
		{
			return this.playersAndClonesStillAlive > 0;
		}
	}

	// Token: 0x17000091 RID: 145
	// (get) Token: 0x0600073F RID: 1855 RVA: 0x0004F003 File Offset: 0x0004D203
	// (set) Token: 0x06000740 RID: 1856 RVA: 0x0004F00B File Offset: 0x0004D20B
	public int playersAndClonesStillAlive { get; set; }

	// Token: 0x17000092 RID: 146
	// (get) Token: 0x06000741 RID: 1857 RVA: 0x0004F014 File Offset: 0x0004D214
	// (set) Token: 0x06000742 RID: 1858 RVA: 0x0004F01C File Offset: 0x0004D21C
	public bool WonThisRound { get; set; }

	// Token: 0x17000093 RID: 147
	// (get) Token: 0x06000743 RID: 1859 RVA: 0x0004F025 File Offset: 0x0004D225
	// (set) Token: 0x06000744 RID: 1860 RVA: 0x0004F02D File Offset: 0x0004D22D
	public long TimestampWhenKilled { get; private set; }

	// Token: 0x17000094 RID: 148
	// (get) Token: 0x06000745 RID: 1861 RVA: 0x0004F036 File Offset: 0x0004D236
	// (set) Token: 0x06000746 RID: 1862 RVA: 0x0004F03E File Offset: 0x0004D23E
	public CauseOfDeath CauseOfDeath { get; set; }

	// Token: 0x17000095 RID: 149
	// (get) Token: 0x06000747 RID: 1863 RVA: 0x0004F047 File Offset: 0x0004D247
	// (set) Token: 0x06000748 RID: 1864 RVA: 0x0004F04F File Offset: 0x0004D24F
	public bool isProtectedFromTimeStop { get; set; }

	// Token: 0x17000096 RID: 150
	// (get) Token: 0x06000749 RID: 1865 RVA: 0x0004F058 File Offset: 0x0004D258
	// (set) Token: 0x0600074A RID: 1866 RVA: 0x0004F060 File Offset: 0x0004D260
	public ReviveStatus ExtraLife { get; set; }

	// Token: 0x17000097 RID: 151
	// (get) Token: 0x0600074B RID: 1867 RVA: 0x0004F069 File Offset: 0x0004D269
	// (set) Token: 0x0600074C RID: 1868 RVA: 0x0004F071 File Offset: 0x0004D271
	public List<RevivePositionIndicator> RespawnPositions { get; set; } = new List<RevivePositionIndicator>();

	// Token: 0x17000098 RID: 152
	// (get) Token: 0x0600074D RID: 1869 RVA: 0x0004F07A File Offset: 0x0004D27A
	// (set) Token: 0x0600074E RID: 1870 RVA: 0x0004F082 File Offset: 0x0004D282
	public Vec2 SpawnPosition { get; set; }

	// Token: 0x17000099 RID: 153
	// (get) Token: 0x0600074F RID: 1871 RVA: 0x0004F08B File Offset: 0x0004D28B
	// (set) Token: 0x06000750 RID: 1872 RVA: 0x0004F093 File Offset: 0x0004D293
	public Revive ReviveInstance { get; set; }

	// Token: 0x1700009A RID: 154
	// (get) Token: 0x06000751 RID: 1873 RVA: 0x0004F09C File Offset: 0x0004D29C
	// (set) Token: 0x06000752 RID: 1874 RVA: 0x0004F0A4 File Offset: 0x0004D2A4
	public int timesHitByBlinkgunThisRound { get; set; }

	// Token: 0x1700009B RID: 155
	// (get) Token: 0x06000753 RID: 1875 RVA: 0x0004F0AD File Offset: 0x0004D2AD
	// (set) Token: 0x06000754 RID: 1876 RVA: 0x0004F0B5 File Offset: 0x0004D2B5
	public Vec2 CustomAimAbilityPosition { get; set; }

	// Token: 0x1700009C RID: 156
	// (get) Token: 0x06000755 RID: 1877 RVA: 0x0004F0BE File Offset: 0x0004D2BE
	// (set) Token: 0x06000756 RID: 1878 RVA: 0x0004F0C6 File Offset: 0x0004D2C6
	public bool InSparkShot { get; set; }

	// Token: 0x1700009D RID: 157
	// (get) Token: 0x06000757 RID: 1879 RVA: 0x0004F0CF File Offset: 0x0004D2CF
	// (set) Token: 0x06000758 RID: 1880 RVA: 0x0004F0D7 File Offset: 0x0004D2D7
	public bool InPlatformTransform { get; set; }

	// Token: 0x1700009E RID: 158
	// (get) Token: 0x06000759 RID: 1881 RVA: 0x0004F0E0 File Offset: 0x0004D2E0
	// (set) Token: 0x0600075A RID: 1882 RVA: 0x0004F0E8 File Offset: 0x0004D2E8
	public bool InMachoThrow { get; set; }

	// Token: 0x1700009F RID: 159
	// (get) Token: 0x0600075B RID: 1883 RVA: 0x0004F0F1 File Offset: 0x0004D2F1
	// (set) Token: 0x0600075C RID: 1884 RVA: 0x0004F0F9 File Offset: 0x0004D2F9
	public Vector2 mouseWorldPos { get; set; }

	// Token: 0x170000A0 RID: 160
	// (get) Token: 0x0600075D RID: 1885 RVA: 0x0004F102 File Offset: 0x0004D302
	// (set) Token: 0x0600075E RID: 1886 RVA: 0x0004F10A File Offset: 0x0004D30A
	public bool HasAbilitySelectOpenend { get; set; }

	// Token: 0x170000A1 RID: 161
	// (get) Token: 0x0600075F RID: 1887 RVA: 0x0004F113 File Offset: 0x0004D313
	// (set) Token: 0x06000760 RID: 1888 RVA: 0x0004F11B File Offset: 0x0004D31B
	public uint AbilitesThatShouldBeResetMask { get; set; }

	// Token: 0x170000A2 RID: 162
	// (get) Token: 0x06000761 RID: 1889 RVA: 0x0004F124 File Offset: 0x0004D324
	// (set) Token: 0x06000762 RID: 1890 RVA: 0x0004F12C File Offset: 0x0004D32C
	public bool IsLocalPlayer { get; set; } = true;

	// Token: 0x170000A3 RID: 163
	// (get) Token: 0x06000763 RID: 1891 RVA: 0x0004F135 File Offset: 0x0004D335
	// (set) Token: 0x06000764 RID: 1892 RVA: 0x0004F13D File Offset: 0x0004D33D
	public SteamId steamId { get; set; }

	// Token: 0x170000A4 RID: 164
	// (get) Token: 0x06000765 RID: 1893 RVA: 0x0004F146 File Offset: 0x0004D346
	// (set) Token: 0x06000766 RID: 1894 RVA: 0x0004F14E File Offset: 0x0004D34E
	public Rumble RumbleState { get; set; }

	// Token: 0x170000A5 RID: 165
	// (get) Token: 0x06000767 RID: 1895 RVA: 0x0004F157 File Offset: 0x0004D357
	// (set) Token: 0x06000768 RID: 1896 RVA: 0x0004F15F File Offset: 0x0004D35F
	public bool isInvisible { get; set; }

	// Token: 0x170000A6 RID: 166
	// (get) Token: 0x06000769 RID: 1897 RVA: 0x0004F168 File Offset: 0x0004D368
	// (set) Token: 0x0600076A RID: 1898 RVA: 0x0004F170 File Offset: 0x0004D370
	public Fix timeSpentInvisible { get; set; }

	// Token: 0x170000A7 RID: 167
	// (get) Token: 0x0600076B RID: 1899 RVA: 0x0004F179 File Offset: 0x0004D379
	// (set) Token: 0x0600076C RID: 1900 RVA: 0x0004F181 File Offset: 0x0004D381
	public Fix timeSinceEnteredAbility { get; set; }

	// Token: 0x0600076D RID: 1901 RVA: 0x0004F18C File Offset: 0x0004D38C
	public void UpdatePlayer(Fix deltaTime)
	{
		if (this.isInvisible)
		{
			this.timeSpentInvisible += GameTime.FixedDeltaTime(this.Id, deltaTime);
			this.timeSinceEnteredAbility += GameTime.FixedDeltaTime(this.Id, deltaTime);
			if (this.timeSpentInvisible > 5L)
			{
				this.isInvisible = false;
				this.timeSpentInvisible = Fix.Zero;
				this.timeSinceEnteredAbility = Fix.Zero;
			}
		}
		else
		{
			this.timeSpentInvisible = Fix.Zero;
			this.timeSinceEnteredAbility = Fix.Zero;
		}
		if (this.positionSetterLastFrame != null && !this.positionSetterLastFrame.IsDestroyed)
		{
			bool flag = !this.positionSetterLastFrame.IsEnabled();
		}
		this.positionSetterLastFrame = this.positionSetterThisFrame;
		this.positionSetterThisFrame = null;
	}

	// Token: 0x170000A8 RID: 168
	// (get) Token: 0x0600076E RID: 1902 RVA: 0x0004F25F File Offset: 0x0004D45F
	// (set) Token: 0x0600076F RID: 1903 RVA: 0x0004F267 File Offset: 0x0004D467
	public bool UsesKeyboardAndMouse { get; set; }

	// Token: 0x170000A9 RID: 169
	// (get) Token: 0x06000770 RID: 1904 RVA: 0x0004F270 File Offset: 0x0004D470
	// (set) Token: 0x06000771 RID: 1905 RVA: 0x0004F278 File Offset: 0x0004D478
	public InputDevice inputDevice { get; set; }

	// Token: 0x170000AA RID: 170
	// (get) Token: 0x06000772 RID: 1906 RVA: 0x0004F281 File Offset: 0x0004D481
	// (set) Token: 0x06000773 RID: 1907 RVA: 0x0004F289 File Offset: 0x0004D489
	public bool stillAliveThisRound { get; set; } = true;

	// Token: 0x170000AB RID: 171
	// (get) Token: 0x06000774 RID: 1908 RVA: 0x0004F292 File Offset: 0x0004D492
	// (set) Token: 0x06000775 RID: 1909 RVA: 0x0004F29A File Offset: 0x0004D49A
	public bool ignoreAllInputs { get; set; }

	// Token: 0x170000AC RID: 172
	// (get) Token: 0x06000776 RID: 1910 RVA: 0x0004F2A3 File Offset: 0x0004D4A3
	// (set) Token: 0x06000777 RID: 1911 RVA: 0x0004F2AB File Offset: 0x0004D4AB
	public int playersEatenCountThisRound { get; set; }

	// Token: 0x06000778 RID: 1912 RVA: 0x0004F2B4 File Offset: 0x0004D4B4
	public void Rumble(Rumble rumble)
	{
		this.RumbleState = rumble;
	}

	// Token: 0x06000779 RID: 1913 RVA: 0x0004F2BD File Offset: 0x0004D4BD
	public Player.InputProfile GetLocalInputs()
	{
		return this.localInputs;
	}

	// Token: 0x0600077A RID: 1914 RVA: 0x0004F2C8 File Offset: 0x0004D4C8
	public Player(int id, int team)
	{
		this.Id = id;
		this.IsLocalPlayer = true;
		this.Abilities = new List<GameObject>();
		this.AbilityIcons = new List<Sprite>();
		this.playersAndClonesStillAlive = 0;
		this.TimestampWhenKilled = long.MaxValue;
		this.localInputs = new Player.InputProfile();
		this.NetworkInput = new Player.InputProfile();
		this.NullInputs = new Player.InputProfile();
		this.Inputs = this.localInputs;
		this.Team = team;
		this.CanUseAbilities = true;
		this.WonThisRound = false;
		this.KillsAtStartOfRound = this.Kills;
		this.CauseOfDeath = CauseOfDeath.NotDeadYet;
		this.CurrentAbilities = new List<GameObject>();
	}

	// Token: 0x0600077B RID: 1915 RVA: 0x0004F3A0 File Offset: 0x0004D5A0
	public Player()
	{
		this.Id = 0;
		this.IsLocalPlayer = true;
		this.Abilities = new List<GameObject>();
		this.AbilityIcons = new List<Sprite>();
		this.playersAndClonesStillAlive = 0;
		this.TimestampWhenKilled = long.MaxValue;
		this.localInputs = new Player.InputProfile();
		this.NetworkInput = new Player.InputProfile();
		this.NullInputs = new Player.InputProfile();
		this.Inputs = this.localInputs;
		this.Team = 0;
		this.CanUseAbilities = true;
		this.WonThisRound = false;
		this.KillsAtStartOfRound = this.Kills;
		this.CauseOfDeath = CauseOfDeath.NotDeadYet;
		this.CurrentAbilities = new List<GameObject>();
	}

	// Token: 0x0600077C RID: 1916 RVA: 0x0004F478 File Offset: 0x0004D678
	public Player.InputProfile GetRawInputProfile()
	{
		return this.localInputs;
	}

	// Token: 0x0600077D RID: 1917 RVA: 0x0004F480 File Offset: 0x0004D680
	public bool PlayerHasValidGamepad()
	{
		if (this.UsesKeyboardAndMouse)
		{
			return true;
		}
		using (ReadOnlyArray<Gamepad>.Enumerator enumerator = Gamepad.all.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.deviceId == this.inputDevice.deviceId)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600077E RID: 1918 RVA: 0x0004F4F0 File Offset: 0x0004D6F0
	public void Kill(int idOfKiller, long timestamp, CauseOfDeath causeOfDeath)
	{
		if (this.WonThisRound)
		{
			return;
		}
		this.Rumble(global::Rumble.Big);
		Player player = PlayerHandler.Get().GetPlayer(idOfKiller);
		int num;
		if (this.playersAndClonesStillAlive != 1)
		{
			num = this.Deaths;
			this.Deaths = num + 1;
			num = this.playersAndClonesStillAlive;
			this.playersAndClonesStillAlive = num - 1;
			if (player != null)
			{
				Player player2 = player;
				num = player2.Kills;
				player2.Kills = num + 1;
				player.Rumble(global::Rumble.Small);
			}
			return;
		}
		num = this.Deaths;
		this.Deaths = num + 1;
		num = this.playersAndClonesStillAlive;
		this.playersAndClonesStillAlive = num - 1;
		if (player != null)
		{
			Player player3 = player;
			num = player3.Kills;
			player3.Kills = num + 1;
			player.Rumble(global::Rumble.Small);
		}
		if (idOfKiller != this.Id)
		{
			AchievementHandler.RegisterKill(idOfKiller);
		}
		this.stillAliveThisRound = false;
		this.TimestampWhenKilled = timestamp;
		this.CauseOfDeath = causeOfDeath;
		Action<int, CauseOfDeath> action = this.playerDied;
		if (action == null)
		{
			return;
		}
		action(this.Id, causeOfDeath);
	}

	// Token: 0x0600077F RID: 1919 RVA: 0x0004F5D4 File Offset: 0x0004D7D4
	public void WinAGame()
	{
		int gamesWon = this.GamesWon;
		this.GamesWon = gamesWon + 1;
		this.IsMostRecentWinner = true;
		this.WonThisRound = true;
		Action<int> action = this.playerWon;
		if (action == null)
		{
			return;
		}
		action(this.Id);
	}

	// Token: 0x14000001 RID: 1
	// (add) Token: 0x06000780 RID: 1920 RVA: 0x0004F618 File Offset: 0x0004D818
	// (remove) Token: 0x06000781 RID: 1921 RVA: 0x0004F650 File Offset: 0x0004D850
	public event Action<int, CauseOfDeath> playerDied;

	// Token: 0x14000002 RID: 2
	// (add) Token: 0x06000782 RID: 1922 RVA: 0x0004F688 File Offset: 0x0004D888
	// (remove) Token: 0x06000783 RID: 1923 RVA: 0x0004F6C0 File Offset: 0x0004D8C0
	public event Action<int> playerWon;

	// Token: 0x06000784 RID: 1924 RVA: 0x0004F6F5 File Offset: 0x0004D8F5
	public Fix HorizontalAxis()
	{
		return this.Inputs.InputVector.x;
	}

	// Token: 0x06000785 RID: 1925 RVA: 0x0004F707 File Offset: 0x0004D907
	public Fix VerticalAxis()
	{
		return this.Inputs.InputVector.y;
	}

	// Token: 0x06000786 RID: 1926 RVA: 0x0004F719 File Offset: 0x0004D919
	public Vec2 InputVector()
	{
		return this.Inputs.InputVector;
	}

	// Token: 0x06000787 RID: 1927 RVA: 0x0004F726 File Offset: 0x0004D926
	public Vec2 AimVector()
	{
		return this.Inputs.AimVector;
	}

	// Token: 0x06000788 RID: 1928 RVA: 0x0004F733 File Offset: 0x0004D933
	public bool HasMouse()
	{
		return this.Inputs.UsesMouse;
	}

	// Token: 0x06000789 RID: 1929 RVA: 0x0004F740 File Offset: 0x0004D940
	public bool StartButton_isDown()
	{
		return this.Inputs.startButton_IS_DOWN;
	}

	// Token: 0x0600078A RID: 1930 RVA: 0x0004F74D File Offset: 0x0004D94D
	public bool SelectButton_isDown()
	{
		return this.Inputs.selectButton_IS_DOWN;
	}

	// Token: 0x0600078B RID: 1931 RVA: 0x0004F75A File Offset: 0x0004D95A
	public bool JumpButton_isDown()
	{
		return this.Inputs.jumpButton_IS_DOWN;
	}

	// Token: 0x0600078C RID: 1932 RVA: 0x0004F767 File Offset: 0x0004D967
	public bool AbilityButton_1_IsDown()
	{
		return this.Inputs.firstAbilityButton_IS_DOWN;
	}

	// Token: 0x0600078D RID: 1933 RVA: 0x0004F774 File Offset: 0x0004D974
	public bool AbilityButton_2_IsDown()
	{
		return this.Inputs.secondAbilityButton_IS_DOWN;
	}

	// Token: 0x0600078E RID: 1934 RVA: 0x0004F781 File Offset: 0x0004D981
	public bool AbilityButton_3_IsDown()
	{
		return this.Inputs.thirdAbilityButton_IS_DOWN;
	}

	// Token: 0x0600078F RID: 1935 RVA: 0x0004F78E File Offset: 0x0004D98E
	public bool StartButton_isDown_RAW()
	{
		return this.localInputs.startButton_IS_DOWN;
	}

	// Token: 0x06000790 RID: 1936 RVA: 0x0004F79B File Offset: 0x0004D99B
	public bool SelectButton_isDown_RAW()
	{
		return this.localInputs.selectButton_IS_DOWN;
	}

	// Token: 0x06000791 RID: 1937 RVA: 0x0004F7A8 File Offset: 0x0004D9A8
	public bool JumpButton_isDown_RAW()
	{
		return this.localInputs.jumpButton_IS_DOWN;
	}

	// Token: 0x06000792 RID: 1938 RVA: 0x0004F7B5 File Offset: 0x0004D9B5
	public bool AbilityButton_1_IsDown_RAW()
	{
		return this.localInputs.firstAbilityButton_IS_DOWN;
	}

	// Token: 0x06000793 RID: 1939 RVA: 0x0004F7C2 File Offset: 0x0004D9C2
	public bool AbilityButton_2_IsDown_RAW()
	{
		return this.localInputs.secondAbilityButton_IS_DOWN;
	}

	// Token: 0x06000794 RID: 1940 RVA: 0x0004F7CF File Offset: 0x0004D9CF
	public bool AbilityButton_3_IsDown_RAW()
	{
		return this.localInputs.thirdAbilityButton_IS_DOWN;
	}

	// Token: 0x06000795 RID: 1941 RVA: 0x0004F7DC File Offset: 0x0004D9DC
	public bool AbilityButtonIsDown(int index012)
	{
		switch (index012)
		{
		case 0:
			return this.AbilityButton_1_IsDown();
		case 1:
			return this.AbilityButton_2_IsDown();
		case 2:
			return this.AbilityButton_3_IsDown();
		default:
			return false;
		}
	}

	// Token: 0x06000796 RID: 1942 RVA: 0x0004F808 File Offset: 0x0004DA08
	public void UpdateFRAMEDependentInputs()
	{
		this.Inputs.UpdateFrameDependentInputs();
	}

	// Token: 0x06000797 RID: 1943 RVA: 0x0004F815 File Offset: 0x0004DA15
	public void GetCurrentInputAsPacket()
	{
	}

	// Token: 0x06000798 RID: 1944 RVA: 0x0004F817 File Offset: 0x0004DA17
	public bool jumpButton_PressedThisFrame()
	{
		return this.Inputs.jumpButton_DOWN_THIS_FRAME;
	}

	// Token: 0x06000799 RID: 1945 RVA: 0x0004F824 File Offset: 0x0004DA24
	public void ForceSetInputProfile(bool startDown, bool selectDown, bool jumpDown, bool firstDown, bool secondDown, bool thirdDown, byte joystickAngle, bool w, bool a, bool s, bool d)
	{
		if (!GameSessionHandler.GameIsPaused && GameTime.PlayerTimeScale <= 0L && !this.isProtectedFromTimeStop)
		{
			return;
		}
		this.localInputs.startButton_IS_DOWN = startDown;
		this.localInputs.selectButton_IS_DOWN = selectDown;
		this.localInputs.jumpButton_IS_DOWN = jumpDown;
		this.localInputs.jumpButton_DOWN_THIS_FRAME = jumpDown;
		this.localInputs.firstAbilityButton_IS_DOWN = firstDown;
		this.localInputs.secondAbilityButton_IS_DOWN = secondDown;
		this.localInputs.thirdAbilityButton_IS_DOWN = thirdDown;
		this.localInputs.joystickAngleByte = joystickAngle;
		this.localInputs.w_IS_DOWN = w;
		this.localInputs.a_IS_DOWN = a;
		this.localInputs.s_IS_DOWN = s;
		this.localInputs.d_IS_DOWN = d;
		this.localInputs.UsesMouse = this.UsesKeyboardAndMouse;
		this.Inputs = this.localInputs;
	}

	// Token: 0x0600079A RID: 1946 RVA: 0x0004F904 File Offset: 0x0004DB04
	public void OverrideInputWithNetworkInput(InputPacket current)
	{
		if (GameTime.IsTimeStopped() && !this.isProtectedFromTimeStop)
		{
			return;
		}
		this.NetworkInput.startButton_IS_DOWN = current.start;
		this.NetworkInput.selectButton_IS_DOWN = current.select;
		this.NetworkInput.jumpButton_IS_DOWN = current.jump;
		this.NetworkInput.firstAbilityButton_IS_DOWN = current.ab1;
		this.NetworkInput.secondAbilityButton_IS_DOWN = current.ab2;
		this.NetworkInput.thirdAbilityButton_IS_DOWN = current.ab3;
		this.NetworkInput.joystickAngleByte = current.joystickAngle;
		this.NetworkInput.w_IS_DOWN = current.w;
		this.NetworkInput.a_IS_DOWN = current.a;
		this.NetworkInput.s_IS_DOWN = current.s;
		this.NetworkInput.d_IS_DOWN = current.d;
		this.NetworkInput.UsesMouse = this.UsesKeyboardAndMouse;
		this.Inputs = this.NetworkInput;
	}

	// Token: 0x0600079B RID: 1947 RVA: 0x0004F9F9 File Offset: 0x0004DBF9
	public void OverrideInputWithNull()
	{
		this.Inputs = this.NullInputs;
	}

	// Token: 0x0400097D RID: 2429
	private SlimeController positionSetterThisFrame;

	// Token: 0x0400097E RID: 2430
	private SlimeController positionSetterLastFrame;

	// Token: 0x0400097F RID: 2431
	private Fix scale = Fix.One;

	// Token: 0x040009A8 RID: 2472
	public InputControl[] CustomKeyBinding;

	// Token: 0x040009A9 RID: 2473
	private Player.InputProfile Inputs;

	// Token: 0x040009AA RID: 2474
	private Player.InputProfile NetworkInput;

	// Token: 0x040009AB RID: 2475
	private Player.InputProfile NullInputs;

	// Token: 0x040009AC RID: 2476
	private Player.InputProfile localInputs;

	// Token: 0x02000198 RID: 408
	public class InputProfile
	{
		// Token: 0x06000D2A RID: 3370 RVA: 0x00078AE4 File Offset: 0x00076CE4
		public InputProfile()
		{
			if (Player.InputProfile.inputVectors == null)
			{
				Player.InputProfile.GenerateInputVectorTable();
			}
		}

		// Token: 0x06000D2B RID: 3371 RVA: 0x00078AF8 File Offset: 0x00076CF8
		public bool Equals_ignoringMousePos(Player.InputProfile that)
		{
			if (that == null)
			{
				return false;
			}
			if (this.UsesMouse)
			{
				return this.startButton_IS_DOWN == that.startButton_IS_DOWN && this.selectButton_IS_DOWN == that.selectButton_IS_DOWN && this.jumpButton_IS_DOWN == that.jumpButton_IS_DOWN && this.firstAbilityButton_IS_DOWN == that.firstAbilityButton_IS_DOWN && this.secondAbilityButton_IS_DOWN == that.secondAbilityButton_IS_DOWN && this.thirdAbilityButton_IS_DOWN == that.thirdAbilityButton_IS_DOWN && this.jumpButton_DOWN_THIS_FRAME == that.jumpButton_DOWN_THIS_FRAME && this.jumpButton_DOWN_LAST_FRAME == that.jumpButton_DOWN_LAST_FRAME && this.w_IS_DOWN == that.w_IS_DOWN && this.a_IS_DOWN == that.a_IS_DOWN && this.s_IS_DOWN == that.s_IS_DOWN && this.d_IS_DOWN == that.d_IS_DOWN;
			}
			return this.startButton_IS_DOWN == that.startButton_IS_DOWN && this.selectButton_IS_DOWN == that.selectButton_IS_DOWN && this.jumpButton_IS_DOWN == that.jumpButton_IS_DOWN && this.firstAbilityButton_IS_DOWN == that.firstAbilityButton_IS_DOWN && this.secondAbilityButton_IS_DOWN == that.secondAbilityButton_IS_DOWN && this.thirdAbilityButton_IS_DOWN == that.thirdAbilityButton_IS_DOWN && this.jumpButton_DOWN_THIS_FRAME == that.jumpButton_DOWN_THIS_FRAME && this.jumpButton_DOWN_LAST_FRAME == that.jumpButton_DOWN_LAST_FRAME && this.joystickAngleByte == that.joystickAngleByte;
		}

		// Token: 0x06000D2C RID: 3372 RVA: 0x00078C48 File Offset: 0x00076E48
		public void Clone(Player.InputProfile buffer)
		{
			buffer.startButton_IS_DOWN = this.startButton_IS_DOWN;
			buffer.selectButton_IS_DOWN = this.selectButton_IS_DOWN;
			buffer.jumpButton_IS_DOWN = this.jumpButton_IS_DOWN;
			buffer.firstAbilityButton_IS_DOWN = this.firstAbilityButton_IS_DOWN;
			buffer.secondAbilityButton_IS_DOWN = this.secondAbilityButton_IS_DOWN;
			buffer.thirdAbilityButton_IS_DOWN = this.thirdAbilityButton_IS_DOWN;
			buffer.jumpButton_DOWN_THIS_FRAME = this.jumpButton_DOWN_THIS_FRAME;
			buffer.jumpButton_DOWN_LAST_FRAME = this.jumpButton_DOWN_LAST_FRAME;
			buffer.w_IS_DOWN = this.w_IS_DOWN;
			buffer.a_IS_DOWN = this.a_IS_DOWN;
			buffer.s_IS_DOWN = this.s_IS_DOWN;
			buffer.d_IS_DOWN = this.d_IS_DOWN;
			buffer.joystickAngleByte = this.joystickAngleByte;
			buffer.UsesMouse = this.UsesMouse;
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x00078D00 File Offset: 0x00076F00
		public Vec2 InputVector
		{
			get
			{
				if (!this.UsesMouse)
				{
					return Player.InputProfile.inputVectors[(int)this.joystickAngleByte];
				}
				Vec2 zero = Vec2.zero;
				if (this.w_IS_DOWN)
				{
					zero.y += Fix.One;
				}
				if (this.s_IS_DOWN)
				{
					zero.y -= Fix.One;
				}
				if (this.d_IS_DOWN)
				{
					zero.x += Fix.One;
				}
				if (this.a_IS_DOWN)
				{
					zero.x -= Fix.One;
				}
				if (zero.x == 0L && zero.y == 0L)
				{
					return Vec2.zero;
				}
				return zero;
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x00078DE4 File Offset: 0x00076FE4
		public Vec2 AimVector
		{
			get
			{
				return Player.InputProfile.inputVectors[(int)this.joystickAngleByte];
			}
		}

		// Token: 0x06000D2F RID: 3375 RVA: 0x00078DF6 File Offset: 0x00076FF6
		public static Vec2 inputVectorFromByte(byte angle)
		{
			return Player.InputProfile.inputVectors[(int)angle];
		}

		// Token: 0x06000D30 RID: 3376 RVA: 0x00078E04 File Offset: 0x00077004
		private static void GenerateInputVectorTable()
		{
			Player.InputProfile.inputVectors = new Vec2[256];
			Player.InputProfile.inputVectors[0] = Vec2.zero;
			for (int i = 1; i < Player.InputProfile.inputVectors.Length; i++)
			{
				int num = i - 1;
				Fix x = Fix.PiTimes2 * ((Fix)((long)num) / (Fix)255f);
				Player.InputProfile.inputVectors[i] = new Vec2(Fix.Cos(x), Fix.Sin(x));
			}
		}

		// Token: 0x06000D31 RID: 3377 RVA: 0x00078E84 File Offset: 0x00077084
		public static byte JoyStickAngleByteFromVector(Vec2 v)
		{
			if (Vec2.SqrMagnitude(v) < Constants.DEADZONE * Constants.DEADZONE)
			{
				return 0;
			}
			return (byte)((int)((long)(Vec2.NormalizedVectorAngle(v) / Fix.PiTimes2 * (Fix)255L)) % 255 + 1);
		}

		// Token: 0x06000D32 RID: 3378 RVA: 0x00078EE0 File Offset: 0x000770E0
		public void Reset()
		{
			this.joystickAngleByte = 0;
			this.startButton_IS_DOWN = false;
			this.selectButton_IS_DOWN = false;
			this.jumpButton_IS_DOWN = false;
			this.firstAbilityButton_IS_DOWN = false;
			this.secondAbilityButton_IS_DOWN = false;
			this.thirdAbilityButton_IS_DOWN = false;
			this.jumpButton_DOWN_THIS_FRAME = false;
			this.UsesMouse = false;
			this.w_IS_DOWN = false;
			this.a_IS_DOWN = false;
			this.s_IS_DOWN = false;
			this.d_IS_DOWN = false;
		}

		// Token: 0x06000D33 RID: 3379 RVA: 0x00078F48 File Offset: 0x00077148
		public bool GetButtonDown(Constants.Button button)
		{
			switch (button)
			{
			case Constants.Button.jump:
				return this.jumpButton_IS_DOWN;
			case Constants.Button.ab1:
				return this.firstAbilityButton_IS_DOWN;
			case Constants.Button.ab2:
				return this.secondAbilityButton_IS_DOWN;
			case Constants.Button.ab3:
				return this.thirdAbilityButton_IS_DOWN;
			case Constants.Button.start:
				return this.startButton_IS_DOWN;
			case Constants.Button.select:
				return this.selectButton_IS_DOWN;
			default:
				return false;
			}
		}

		// Token: 0x06000D34 RID: 3380 RVA: 0x00078FA0 File Offset: 0x000771A0
		internal void UpdateFrameDependentInputs()
		{
			this.jumpButton_DOWN_THIS_FRAME = (!this.jumpButton_DOWN_LAST_FRAME && this.jumpButton_IS_DOWN);
			this.jumpButton_DOWN_LAST_FRAME = this.jumpButton_IS_DOWN;
		}

		// Token: 0x04001014 RID: 4116
		public bool startButton_IS_DOWN;

		// Token: 0x04001015 RID: 4117
		public bool selectButton_IS_DOWN;

		// Token: 0x04001016 RID: 4118
		public bool jumpButton_IS_DOWN;

		// Token: 0x04001017 RID: 4119
		public bool firstAbilityButton_IS_DOWN;

		// Token: 0x04001018 RID: 4120
		public bool secondAbilityButton_IS_DOWN;

		// Token: 0x04001019 RID: 4121
		public bool thirdAbilityButton_IS_DOWN;

		// Token: 0x0400101A RID: 4122
		public bool jumpButton_DOWN_THIS_FRAME;

		// Token: 0x0400101B RID: 4123
		public bool jumpButton_DOWN_LAST_FRAME;

		// Token: 0x0400101C RID: 4124
		public bool w_IS_DOWN;

		// Token: 0x0400101D RID: 4125
		public bool a_IS_DOWN;

		// Token: 0x0400101E RID: 4126
		public bool s_IS_DOWN;

		// Token: 0x0400101F RID: 4127
		public bool d_IS_DOWN;

		// Token: 0x04001020 RID: 4128
		public byte joystickAngleByte;

		// Token: 0x04001021 RID: 4129
		public bool UsesMouse;

		// Token: 0x04001022 RID: 4130
		private static Vec2[] inputVectors;
	}
}
