using System;
using BoplFixedMath;

// Token: 0x02000093 RID: 147
public static class Constants
{
	// Token: 0x1700006C RID: 108
	// (get) Token: 0x060005B2 RID: 1458 RVA: 0x00040330 File Offset: 0x0003E530
	public static bool isSpaceLevel
	{
		get
		{
			return Constants.leveltype == LevelType.space;
		}
	}

	// Token: 0x060005B3 RID: 1459 RVA: 0x0004033A File Offset: 0x0003E53A
	public static int ColorSelectorSceneIndex(GameModeSelection selection)
	{
		return 5;
	}

	// Token: 0x060005B4 RID: 1460 RVA: 0x00040340 File Offset: 0x0003E540
	public static string GetButton(Constants.Button b, int id)
	{
		switch (b)
		{
		case Constants.Button.jump:
			return Constants.jumpL[id - 1];
		case Constants.Button.ab1:
			return Constants.ab1L[id - 1];
		case Constants.Button.ab2:
			return Constants.ab2L[id - 1];
		case Constants.Button.ab3:
			return Constants.ab3L[id - 1];
		case Constants.Button.start:
			return Constants.startL[id - 1];
		case Constants.Button.select:
			return Constants.selectL[id - 1];
		default:
			return null;
		}
	}

	// Token: 0x04000721 RID: 1825
	public static Fix GROUNDALIGNMENTDEADZONE = (Fix)0.2f;

	// Token: 0x04000722 RID: 1826
	public static Fix DEADZONE = (Fix)0.4f;

	// Token: 0x04000723 RID: 1827
	public static int MAX_PLAYERS = 4;

	// Token: 0x04000724 RID: 1828
	public static int ENVIRONMENTAL_PLAYER_ID = 1000;

	// Token: 0x04000725 RID: 1829
	public static Fix MIN_TURNSPEED = (Fix)0.02f;

	// Token: 0x04000726 RID: 1830
	public static Fix WATER_HEIGHT = (Fix)(-11.22f);

	// Token: 0x04000727 RID: 1831
	public static Fix timeUntilPlatformsReturnToOriginalSize = (Fix)10L;

	// Token: 0x04000728 RID: 1832
	public static int MaxClones = 16;

	// Token: 0x04000729 RID: 1833
	public static LevelType leveltype;

	// Token: 0x0400072A RID: 1834
	public static string version;

	// Token: 0x0400072B RID: 1835
	public const int FirstLevelSceneIndex = 6;

	// Token: 0x0400072C RID: 1836
	public const int maxBeams = 64;

	// Token: 0x0400072D RID: 1837
	public static int effectLayer = 12;

	// Token: 0x0400072E RID: 1838
	public static int itemLayer = 10;

	// Token: 0x0400072F RID: 1839
	private static string horiz = "Horizontal";

	// Token: 0x04000730 RID: 1840
	private static string vert = "Vertical";

	// Token: 0x04000731 RID: 1841
	private static string ab1 = "FirstAbility";

	// Token: 0x04000732 RID: 1842
	private static string ab2 = "SecondAbility";

	// Token: 0x04000733 RID: 1843
	private static string ab3 = "ThirdAbility";

	// Token: 0x04000734 RID: 1844
	private static string jump = "jump";

	// Token: 0x04000735 RID: 1845
	private static string start = "Start";

	// Token: 0x04000736 RID: 1846
	private static string select = "Select";

	// Token: 0x04000737 RID: 1847
	private static string[] horizL = new string[]
	{
		Constants.horiz + 1.ToString(),
		Constants.horiz + 2.ToString(),
		Constants.horiz + 3.ToString(),
		Constants.horiz + 4.ToString()
	};

	// Token: 0x04000738 RID: 1848
	private static string[] vertL = new string[]
	{
		Constants.vert + 1.ToString(),
		Constants.vert + 2.ToString(),
		Constants.vert + 3.ToString(),
		Constants.vert + 4.ToString()
	};

	// Token: 0x04000739 RID: 1849
	private static string[] ab1L = new string[]
	{
		Constants.ab1 + 1.ToString(),
		Constants.ab1 + 2.ToString(),
		Constants.ab1 + 3.ToString(),
		Constants.ab1 + 4.ToString()
	};

	// Token: 0x0400073A RID: 1850
	private static string[] ab2L = new string[]
	{
		Constants.ab2 + 1.ToString(),
		Constants.ab2 + 2.ToString(),
		Constants.ab2 + 3.ToString(),
		Constants.ab2 + 4.ToString()
	};

	// Token: 0x0400073B RID: 1851
	private static string[] ab3L = new string[]
	{
		Constants.ab3 + 1.ToString(),
		Constants.ab3 + 2.ToString(),
		Constants.ab3 + 3.ToString(),
		Constants.ab3 + 4.ToString()
	};

	// Token: 0x0400073C RID: 1852
	private static string[] jumpL = new string[]
	{
		Constants.jump + 1.ToString(),
		Constants.jump + 2.ToString(),
		Constants.jump + 3.ToString(),
		Constants.jump + 4.ToString()
	};

	// Token: 0x0400073D RID: 1853
	private static string[] startL = new string[]
	{
		Constants.start + 1.ToString(),
		Constants.start + 2.ToString(),
		Constants.start + 3.ToString(),
		Constants.start + 4.ToString()
	};

	// Token: 0x0400073E RID: 1854
	private static string[] selectL = new string[]
	{
		Constants.select + 1.ToString(),
		Constants.select + 2.ToString(),
		Constants.select + 3.ToString(),
		Constants.select + 4.ToString()
	};

	// Token: 0x02000193 RID: 403
	public enum Button
	{
		// Token: 0x04001004 RID: 4100
		jump,
		// Token: 0x04001005 RID: 4101
		ab1,
		// Token: 0x04001006 RID: 4102
		ab2,
		// Token: 0x04001007 RID: 4103
		ab3,
		// Token: 0x04001008 RID: 4104
		start,
		// Token: 0x04001009 RID: 4105
		select
	}
}
