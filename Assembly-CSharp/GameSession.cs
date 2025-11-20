using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020000A0 RID: 160
public class GameSession
{
	// Token: 0x060005FD RID: 1533 RVA: 0x00042455 File Offset: 0x00040655
	public static bool IsInitialized()
	{
		return GameSession.isInitialized;
	}

	// Token: 0x060005FE RID: 1534 RVA: 0x0004245C File Offset: 0x0004065C
	public static bool IsInAbilitySelect()
	{
		return GameSession.currentLevel > 0;
	}

	// Token: 0x060005FF RID: 1535 RVA: 0x00042466 File Offset: 0x00040666
	public static void Init()
	{
		GameSession.currentLevel = 0;
		GameSession.isInitialized = true;
		int num = SceneManager.sceneCountInBuildSettings - 6;
		GameSessionHandler.GameIsPaused = false;
		GameSession.playedLevelsBag = new bool[num];
	}

	// Token: 0x06000600 RID: 1536 RVA: 0x0004248B File Offset: 0x0004068B
	public static byte CurrentLevel()
	{
		return GameSession.currentLevel;
	}

	// Token: 0x06000601 RID: 1537 RVA: 0x00042494 File Offset: 0x00040694
	public static int NextLevel()
	{
		int num = (int)((byte)(SceneManager.sceneCountInBuildSettings - 6));
		GameSession.currentLevel = (byte)((int)(GameSession.currentLevel + 1) % num);
		return (int)GameSession.currentLevel;
	}

	// Token: 0x06000602 RID: 1538 RVA: 0x000424BE File Offset: 0x000406BE
	public static void SetCurrentLevel(byte nextLevel)
	{
		GameSession.playedLevelsBag[(int)GameSession.currentLevel] = true;
		GameSession.currentLevel = nextLevel;
	}

	// Token: 0x06000603 RID: 1539 RVA: 0x000424D4 File Offset: 0x000406D4
	public static int RandomBagLevel()
	{
		GameSession.playedLevelsBag[(int)GameSession.currentLevel] = true;
		int num = 0;
		for (int i = 0; i < GameSession.playedLevelsBag.Length; i++)
		{
			if (!GameSession.playedLevelsBag[i])
			{
				num++;
			}
		}
		if (num == 0)
		{
			for (int j = 0; j < GameSession.playedLevelsBag.Length; j++)
			{
				GameSession.playedLevelsBag[j] = false;
			}
		}
		byte b = (byte)UnityEngine.Random.Range(0, num);
		byte b2 = 0;
		while ((int)b2 < GameSession.playedLevelsBag.Length)
		{
			if (!GameSession.playedLevelsBag[(int)b2])
			{
				if (b == 0)
				{
					b = b2;
					break;
				}
				b -= 1;
			}
			b2 += 1;
		}
		GameSession.currentLevel = b;
		return (int)GameSession.currentLevel;
	}

	// Token: 0x040007B1 RID: 1969
	private static byte currentLevel;

	// Token: 0x040007B2 RID: 1970
	private static bool isInitialized;

	// Token: 0x040007B3 RID: 1971
	public static bool inMenus = true;

	// Token: 0x040007B4 RID: 1972
	private static bool[] playedLevelsBag;
}
