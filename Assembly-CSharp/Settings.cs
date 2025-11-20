using System;
using Steamworks;
using UnityEngine;

// Token: 0x0200012D RID: 301
[CreateAssetMenu(fileName = "Settings", menuName = "Dynaslimes/Settings", order = 1)]
public class Settings : ScriptableObject
{
	// Token: 0x06000A6F RID: 2671 RVA: 0x00065135 File Offset: 0x00063335
	public static Settings Get()
	{
		return Settings.instance;
	}

	// Token: 0x06000A70 RID: 2672 RVA: 0x0006513C File Offset: 0x0006333C
	public void Init()
	{
		Settings.instance = this;
		this.numberOfAbilities = PlayerPrefs.GetInt("NumberOfAbilities", 3);
		this.AllowScreenShake = (PlayerPrefs.GetInt("AllowScreenShake", 1) == 1);
		this.Vsync = (PlayerPrefs.GetInt("Vsync", 0) == 1);
		this.MusicVolume = PlayerPrefs.GetInt("MusicVolume", 7);
		this.SfxVolume = PlayerPrefs.GetInt("SfxVolume", 10);
		this.Rumble = PlayerPrefs.GetInt("Rumble", 1);
		this.FullScreen = PlayerPrefs.GetInt("FullScreen", 1);
		int defaultValue = 0;
		if (SteamClient.IsValid)
		{
			for (int i = 0; i < Settings.languages.Length; i++)
			{
				if (SteamApps.GameLanguage.Equals(Settings.languages[i]))
				{
					defaultValue = i;
					break;
				}
			}
		}
		this.Language = (Language)PlayerPrefs.GetInt("Language", defaultValue);
		this.ResolutionWidth = PlayerPrefs.GetInt("ResolutionWidth", Screen.currentResolution.width);
		this.ResolutionHeight = PlayerPrefs.GetInt("ResolutionHeight", Screen.currentResolution.height);
		this.Hide = PlayerPrefs.GetInt("Hide", 0);
		this.Save();
	}

	// Token: 0x06000A71 RID: 2673 RVA: 0x00065264 File Offset: 0x00063464
	public void Save()
	{
		PlayerPrefs.SetInt("NumberOfAbilities", this.numberOfAbilities);
		PlayerPrefs.SetInt("AllowScreenShake", this.AllowScreenShake ? 1 : 0);
		PlayerPrefs.SetInt("MusicVolume", this.MusicVolume);
		PlayerPrefs.SetInt("SfxVolume", this.SfxVolume);
		PlayerPrefs.SetInt("Rumble", this.Rumble);
		PlayerPrefs.SetInt("Vsync", this.Vsync ? 1 : 0);
		PlayerPrefs.SetInt("ResolutionWidth", this.ResolutionWidth);
		PlayerPrefs.SetInt("ResolutionHeight", this.ResolutionHeight);
		PlayerPrefs.SetInt("FullScreen", this.FullScreen);
		PlayerPrefs.SetInt("Hide", this.Hide);
		FullScreenMode fullScreenMode;
		if (this.FullScreen == 0)
		{
			fullScreenMode = FullScreenMode.Windowed;
		}
		else if (this.FullScreen == 1)
		{
			fullScreenMode = FullScreenMode.FullScreenWindow;
		}
		else
		{
			fullScreenMode = FullScreenMode.ExclusiveFullScreen;
		}
		if (Screen.currentResolution.width != this.ResolutionWidth || Screen.currentResolution.height != this.ResolutionHeight || Screen.fullScreenMode != fullScreenMode)
		{
			Screen.SetResolution(this.ResolutionWidth, this.ResolutionHeight, fullScreenMode);
			SettingsInitializer.UpdateQualityLevelBasedOnResolution((float)this.ResolutionHeight);
		}
		QualitySettings.vSyncCount = (this.Vsync ? 1 : 0);
		if (SteamClient.IsValid && SteamManager.instance != null && SteamManager.instance.currentLobby.IsOwnedBy(SteamClient.SteamId))
		{
			GameLobby.nrOfAbilities = this.numberOfAbilities;
			SteamManager.instance.BroadcastLobbyInitPacket();
		}
		if (Settings.Get().Hide == 2)
		{
			SteamFrame.HideAllAvatars();
			return;
		}
		SteamFrame.ShowAllAvatars();
	}

	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x06000A72 RID: 2674 RVA: 0x000653F0 File Offset: 0x000635F0
	public int TrueNumberOfAbilities
	{
		get
		{
			return this.numberOfAbilities;
		}
	}

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x06000A73 RID: 2675 RVA: 0x000653F8 File Offset: 0x000635F8
	// (set) Token: 0x06000A74 RID: 2676 RVA: 0x00065420 File Offset: 0x00063620
	public int NumberOfAbilities
	{
		get
		{
			if (GameLobby.nrOfAbilities > 0 && GameLobby.isOnlineGame)
			{
				return GameLobby.nrOfAbilities;
			}
			if (this.numberOfAbilities <= 0)
			{
				return 2;
			}
			return this.numberOfAbilities;
		}
		set
		{
			this.numberOfAbilities = value;
		}
	}

	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x06000A75 RID: 2677 RVA: 0x00065429 File Offset: 0x00063629
	// (set) Token: 0x06000A76 RID: 2678 RVA: 0x00065431 File Offset: 0x00063631
	public bool AllowScreenShake { get; set; }

	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x06000A77 RID: 2679 RVA: 0x0006543A File Offset: 0x0006363A
	// (set) Token: 0x06000A78 RID: 2680 RVA: 0x00065442 File Offset: 0x00063642
	public bool Vsync { get; set; }

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x06000A79 RID: 2681 RVA: 0x0006544B File Offset: 0x0006364B
	// (set) Token: 0x06000A7A RID: 2682 RVA: 0x00065453 File Offset: 0x00063653
	public int FullScreen { get; set; }

	// Token: 0x170000DB RID: 219
	// (get) Token: 0x06000A7B RID: 2683 RVA: 0x0006545C File Offset: 0x0006365C
	// (set) Token: 0x06000A7C RID: 2684 RVA: 0x00065464 File Offset: 0x00063664
	public int MusicVolume { get; set; }

	// Token: 0x170000DC RID: 220
	// (get) Token: 0x06000A7D RID: 2685 RVA: 0x0006546D File Offset: 0x0006366D
	// (set) Token: 0x06000A7E RID: 2686 RVA: 0x00065475 File Offset: 0x00063675
	public int SfxVolume { get; set; }

	// Token: 0x170000DD RID: 221
	// (get) Token: 0x06000A7F RID: 2687 RVA: 0x0006547E File Offset: 0x0006367E
	// (set) Token: 0x06000A80 RID: 2688 RVA: 0x00065486 File Offset: 0x00063686
	public int Rumble { get; set; }

	// Token: 0x170000DE RID: 222
	// (get) Token: 0x06000A81 RID: 2689 RVA: 0x0006548F File Offset: 0x0006368F
	// (set) Token: 0x06000A82 RID: 2690 RVA: 0x00065497 File Offset: 0x00063697
	public int ResolutionWidth { get; set; }

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x06000A83 RID: 2691 RVA: 0x000654A0 File Offset: 0x000636A0
	// (set) Token: 0x06000A84 RID: 2692 RVA: 0x000654A8 File Offset: 0x000636A8
	public int ResolutionHeight { get; set; }

	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x06000A85 RID: 2693 RVA: 0x000654B1 File Offset: 0x000636B1
	// (set) Token: 0x06000A86 RID: 2694 RVA: 0x000654B9 File Offset: 0x000636B9
	public Language Language { get; set; }

	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x06000A87 RID: 2695 RVA: 0x000654C2 File Offset: 0x000636C2
	// (set) Token: 0x06000A88 RID: 2696 RVA: 0x000654CA File Offset: 0x000636CA
	public int Hide { get; set; }

	// Token: 0x04000D31 RID: 3377
	public static string[] languages = new string[]
	{
		"english",
		"german",
		"spanish",
		"french",
		"italian",
		"japanese",
		"koreana",
		"polish",
		"brazilian",
		"russian",
		"swedish",
		"turkish",
		"schinese",
		"tchinese"
	};

	// Token: 0x04000D32 RID: 3378
	private static Settings instance;

	// Token: 0x04000D33 RID: 3379
	public GameModeSelection GameMode;

	// Token: 0x04000D34 RID: 3380
	private int numberOfAbilities;
}
