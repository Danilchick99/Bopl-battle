using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x0200010F RID: 271
public class HandleAbilitySelectUI : MonoBehaviour
{
	// Token: 0x060009BB RID: 2491 RVA: 0x0006022C File Offset: 0x0005E42C
	public void NotifySomeoneIsBlockedByOpenAbilityList(int blockedPlayerId)
	{
		bool flag = false;
		for (int i = 0; i < this.Selectors.Length; i++)
		{
			Player player = PlayerHandler.Get().GetPlayer(this.Selectors[i].GetPlayerId());
			if (player != null)
			{
				if (GameLobby.isOnlineGame)
				{
					List<SteamConnection> connectedPlayers = SteamManager.instance.connectedPlayers;
					bool flag2 = false;
					for (int j = 0; j < connectedPlayers.Count; j++)
					{
						if (connectedPlayers[j].id == player.steamId)
						{
							flag2 = !connectedPlayers[j].lobby_isReady;
							break;
						}
					}
					if (player.Id != blockedPlayerId && flag2)
					{
						flag = true;
						this.Selectors[i].Wiggle();
					}
				}
				else if (player.HasAbilitySelectOpenend && player.Id != blockedPlayerId)
				{
					flag = true;
					this.Selectors[i].Wiggle();
				}
			}
		}
		if (flag)
		{
			AudioManager.Get().Play("smallError");
		}
	}

	// Token: 0x060009BC RID: 2492 RVA: 0x00060323 File Offset: 0x0005E523
	private void Awake()
	{
	}

	// Token: 0x060009BD RID: 2493 RVA: 0x00060328 File Offset: 0x0005E528
	private void Init()
	{
		this.Selectors = new AbilitySelectCircle[PlayerHandler.Get().NumberOfPlayers()];
		List<Player> list = PlayerHandler.Get().PlayerList();
		Vector2 a = Vector2.left * this.Separation * (float)(PlayerHandler.Get().NumberOfPlayers() - 1);
		for (int i = 0; i < PlayerHandler.Get().NumberOfPlayers(); i++)
		{
			this.Selectors[i] = UnityEngine.Object.Instantiate<AbilitySelectCircle>(this.abilitySelectCirclePrefab, base.transform);
			this.Selectors[i].trans.anchoredPosition = a + Vector2.right * (float)i * this.Separation;
			this.Selectors[i].Init(list[i].Id, false);
		}
		for (int j = 0; j < list.Count; j++)
		{
			list[j].playerDied -= this.OnPlayerDied;
			list[j].playerDied += this.OnPlayerDied;
			list[j].playerWon -= this.OnPlayerWon;
			list[j].playerWon += this.OnPlayerWon;
		}
		this.IsInitialized = true;
	}

	// Token: 0x060009BE RID: 2494 RVA: 0x00060468 File Offset: 0x0005E668
	private void OnPlayerDied(int playerId, CauseOfDeath causeOfDeath)
	{
		if (PlayerHandler.Get().HasAliveTeammate(playerId))
		{
			return;
		}
		List<Player> list = PlayerHandler.Get().PlayerList();
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Team == PlayerHandler.Get().GetPlayer(playerId).Team)
			{
				this.ShowLoserCircle(list[i]);
			}
		}
	}

	// Token: 0x060009BF RID: 2495 RVA: 0x000604CC File Offset: 0x0005E6CC
	private void ShowLoserCircle(Player player)
	{
		for (int i = this.Selectors.Length - 1; i >= 0; i--)
		{
			if (this.Selectors[i].IsDisabled())
			{
				this.Selectors[i].SetCharacterSprite(this.LoserCharacters[(int)player.CauseOfDeath]);
				this.Selectors[i].SetPlayer(player.Id, false);
				return;
			}
		}
	}

	// Token: 0x060009C0 RID: 2496 RVA: 0x0006052C File Offset: 0x0005E72C
	private void SetWinnerSprite(int playerId, AbilitySelectCircle circle)
	{
		Player player = PlayerHandler.Get().GetPlayer(playerId);
		int num = player.Kills - player.KillsAtStartOfRound;
		num = Mathf.Clamp(num, 0, this.WinnerCharacters.Length - 1);
		if (player.CauseOfDeath != CauseOfDeath.NotDeadYet && player.CauseOfDeath != CauseOfDeath.Other)
		{
			circle.SetCharacterSprite(this.LoserCharacters[(int)player.CauseOfDeath]);
			return;
		}
		if (player.playersEatenCountThisRound > 0)
		{
			circle.SetCharacterSprite(this.SpecialCharacters[0]);
			return;
		}
		circle.SetCharacterSprite(this.WinnerCharacters[num]);
	}

	// Token: 0x060009C1 RID: 2497 RVA: 0x000605B0 File Offset: 0x0005E7B0
	private void OnPlayerWon(int playerId)
	{
		for (int i = 0; i < this.Selectors.Length; i++)
		{
			if (this.Selectors[i].IsDisabled())
			{
				this.SetWinnerSprite(playerId, this.Selectors[i]);
				this.Selectors[i].SetPlayer(playerId, true);
				return;
			}
		}
		for (int j = 0; j < this.Selectors.Length; j++)
		{
			if (this.Selectors[j].GetPlayerId() == playerId && !this.Selectors[j].isWinner)
			{
				this.SetWinnerSprite(playerId, this.Selectors[j]);
				this.Selectors[j].SetPlayer(playerId, true);
				return;
			}
		}
	}

	// Token: 0x060009C2 RID: 2498 RVA: 0x0006064F File Offset: 0x0005E84F
	private void OnEnable()
	{
		SceneManager.sceneLoaded += this.OnSceneLoaded;
	}

	// Token: 0x060009C3 RID: 2499 RVA: 0x00060664 File Offset: 0x0005E864
	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		bool flag = SceneManager.GetActiveScene().buildIndex <= Constants.ColorSelectorSceneIndex(this.settings.GameMode);
		if (this.IsInitialized && flag)
		{
			for (int i = 0; i < this.Selectors.Length; i++)
			{
				UnityEngine.Object.Destroy(this.Selectors[i].trans.gameObject);
			}
			this.Selectors = null;
			this.IsInitialized = false;
		}
		else if (!this.IsInitialized && !flag)
		{
			this.Init();
		}
		if (this.IsInitialized)
		{
			for (int j = 0; j < this.Selectors.Length; j++)
			{
				if (PlayerHandler.Get().GetPlayer(this.Selectors[j].GetPlayerId()) == null)
				{
					this.Selectors[j].gameObject.SetActive(false);
				}
				else
				{
					this.Selectors[j].Disable();
				}
			}
		}
	}

	// Token: 0x060009C4 RID: 2500 RVA: 0x0006073F File Offset: 0x0005E93F
	private void OnDisable()
	{
		SceneManager.sceneLoaded -= this.OnSceneLoaded;
	}

	// Token: 0x04000C30 RID: 3120
	[SerializeField]
	private AbilitySelectCircle abilitySelectCirclePrefab;

	// Token: 0x04000C31 RID: 3121
	[SerializeField]
	private Sprite[] LoserCharacters = new Sprite[4];

	// Token: 0x04000C32 RID: 3122
	[SerializeField]
	private Sprite[] WinnerCharacters = new Sprite[3];

	// Token: 0x04000C33 RID: 3123
	[SerializeField]
	private Sprite[] SpecialCharacters = new Sprite[1];

	// Token: 0x04000C34 RID: 3124
	[SerializeField]
	private Settings settings;

	// Token: 0x04000C35 RID: 3125
	[SerializeField]
	private float Separation;

	// Token: 0x04000C36 RID: 3126
	private AbilitySelectCircle[] Selectors;

	// Token: 0x04000C37 RID: 3127
	private bool IsInitialized;
}
