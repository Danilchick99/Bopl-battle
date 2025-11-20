using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000105 RID: 261
public class CharacterStatsList : MonoBehaviour
{
	// Token: 0x0600096D RID: 2413 RVA: 0x0005E53A File Offset: 0x0005C73A
	private IEnumerator DelayedActivate(GameObject obj, float StartDelay)
	{
		yield return new WaitForSeconds(StartDelay);
		obj.SetActive(true);
		obj.GetComponent<Animator>().SetBool("visible", true);
		yield break;
	}

	// Token: 0x0600096E RID: 2414 RVA: 0x0005E550 File Offset: 0x0005C750
	private IEnumerator DelayedRemove(GameObject obj, float StartDelay, float DestructionDelay)
	{
		yield return new WaitForSeconds(StartDelay);
		obj.GetComponent<Animator>().SetBool("visible", false);
		yield return new WaitForSeconds(DestructionDelay);
		Updater.DestroyFix(obj);
		yield break;
	}

	// Token: 0x0600096F RID: 2415 RVA: 0x0005E56D File Offset: 0x0005C76D
	private IEnumerator DelayedDeactivate(GameObject obj, float StartDelay, float DeactivationDelay)
	{
		yield return new WaitForSeconds(StartDelay);
		obj.GetComponent<Animator>().SetBool("visible", false);
		yield return new WaitForSeconds(DeactivationDelay);
		obj.SetActive(false);
		yield break;
	}

	// Token: 0x06000970 RID: 2416 RVA: 0x0005E58A File Offset: 0x0005C78A
	public void OnEnterHover_NextLevel()
	{
	}

	// Token: 0x06000971 RID: 2417 RVA: 0x0005E58C File Offset: 0x0005C78C
	public void OnExitHover_NextLevel()
	{
	}

	// Token: 0x06000972 RID: 2418 RVA: 0x0005E58E File Offset: 0x0005C78E
	public void OnEnterHover_AbilitySelect()
	{
	}

	// Token: 0x06000973 RID: 2419 RVA: 0x0005E590 File Offset: 0x0005C790
	public void OnExitHover_AbilitySelect()
	{
	}

	// Token: 0x06000974 RID: 2420 RVA: 0x0005E594 File Offset: 0x0005C794
	public void OnClick_NextLevel()
	{
		if (CharacterStatsList.isLoading || this.timeSinceDisabled <= this.TimeBeforeInputsAreAllowed)
		{
			return;
		}
		List<Player> list = PlayerHandler.Get().PlayerList();
		bool flag = true;
		int blockedPlayerId = -1;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].UsesKeyboardAndMouse)
			{
				blockedPlayerId = list[i].Id;
			}
		}
		if (GameLobby.isOnlineGame)
		{
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j].IsLocalPlayer)
				{
					flag &= !list[j].HasAbilitySelectOpenend;
				}
			}
			List<SteamConnection> connectedPlayers = SteamManager.instance.connectedPlayers;
			for (int k = 0; k < connectedPlayers.Count; k++)
			{
				bool flag2 = false;
				for (int l = 0; l < list.Count; l++)
				{
					if (list[l].steamId == connectedPlayers[k].id)
					{
						flag2 = list[l].WonThisRound;
					}
				}
				flag &= (flag2 || connectedPlayers[k].lobby_isReady);
			}
			Player player = null;
			for (int m = 0; m < list.Count; m++)
			{
				if (list[m].IsLocalPlayer)
				{
					player = list[m];
				}
			}
			if (GameSession.IsInitialized())
			{
				this.TryStartNextLevel_online(flag, player.Id);
				return;
			}
		}
		else
		{
			for (int n = 0; n < list.Count; n++)
			{
				flag &= !list[n].HasAbilitySelectOpenend;
			}
			if (flag)
			{
				AudioManager.Get().Play("startGame");
				CharacterStatsList.isLoading = true;
				this.Transition();
				GameSessionHandler.LoadNextLevelScene();
				return;
			}
			this.abilitySelectUi.NotifySomeoneIsBlockedByOpenAbilityList(blockedPlayerId);
		}
	}

	// Token: 0x06000975 RID: 2421 RVA: 0x0005E75C File Offset: 0x0005C95C
	public void OnClick_AbilitySelect()
	{
		if (CharacterStatsList.isLoading || this.timeSinceDisabled <= this.TimeBeforeInputsAreAllowed)
		{
			return;
		}
		List<Player> list = PlayerHandler.Get().PlayerList();
		bool flag = true;
		int blockedPlayerId = -1;
		for (int i = 0; i < list.Count; i++)
		{
			flag &= !list[i].HasAbilitySelectOpenend;
			if (list[i].UsesKeyboardAndMouse)
			{
				blockedPlayerId = list[i].Id;
			}
		}
		if (GameLobby.isOnlineGame)
		{
			Player player = null;
			for (int j = 0; j < list.Count; j++)
			{
				if (list[j].IsLocalPlayer)
				{
					player = list[j];
				}
			}
			if (GameSession.IsInitialized())
			{
				this.TryReturnToAbilitySelect_online(flag, player.Id);
				return;
			}
		}
		else
		{
			if (flag)
			{
				CharacterStatsList.isLoading = true;
				this.Transition();
				GameSessionHandler.LoadAbilitySelectScene();
				return;
			}
			this.abilitySelectUi.NotifySomeoneIsBlockedByOpenAbilityList(blockedPlayerId);
		}
	}

	// Token: 0x06000976 RID: 2422 RVA: 0x0005E83B File Offset: 0x0005CA3B
	public static void ForceBackToAbilitySelect()
	{
		if (!CharacterStatsList.hostRequestsNextLevelLoad)
		{
			CharacterStatsList.hostRequestsBackToAbilitySelect = true;
		}
	}

	// Token: 0x06000977 RID: 2423 RVA: 0x0005E84A File Offset: 0x0005CA4A
	public static void ForceNextLevelLoad()
	{
		if (!CharacterStatsList.hostRequestsBackToAbilitySelect)
		{
			CharacterStatsList.hostRequestsNextLevelLoad = true;
		}
	}

	// Token: 0x06000978 RID: 2424 RVA: 0x0005E859 File Offset: 0x0005CA59
	public static void OnNextLevelWasSuggested(int hostPlayerId, NamedSpriteList AbilityIcons)
	{
		if (GameSessionHandler.GameIsPaused)
		{
			CharacterStatsList.someoneSuggestedNextLevel = true;
			return;
		}
		SteamManager.instance.HostNextLevel(PlayerHandler.Get().GetPlayer(hostPlayerId), AbilityIcons);
		CharacterStatsList.ForceNextLevelImmediately();
	}

	// Token: 0x06000979 RID: 2425 RVA: 0x0005E884 File Offset: 0x0005CA84
	public static void SuggestBacktoAbilitySelect()
	{
		CharacterStatsList.someoneSuggestedBacktoAbilitySelect = true;
	}

	// Token: 0x0600097A RID: 2426 RVA: 0x0005E88C File Offset: 0x0005CA8C
	private void TryStartNextLevel_online(bool allReady, int startedId)
	{
		if (allReady)
		{
			if (SteamManager.LocalPlayerIsLobbyOwner)
			{
				SteamManager.instance.HostNextLevel(PlayerHandler.Get().GetPlayer(startedId), this.abilityIcons);
				SteamManager.ForceLoadNextLevel();
				return;
			}
			if (this.timeSinceLastStartSuggest > 0.1f)
			{
				SteamManager.instance.SendStartSuggest();
				AudioManager.Get().Play("startGame");
				this.timeSinceLastStartSuggest = 0f;
				return;
			}
		}
		else
		{
			this.abilitySelectUi.NotifySomeoneIsBlockedByOpenAbilityList(startedId);
		}
	}

	// Token: 0x0600097B RID: 2427 RVA: 0x0005E904 File Offset: 0x0005CB04
	private void TryReturnToAbilitySelect_online(bool allReady, int startedId)
	{
		if (allReady)
		{
			if (SteamManager.LocalPlayerIsLobbyOwner)
			{
				SteamManager.instance.currentLobby.SetJoinable(true);
				SteamManager.instance.BroadcastBacktoAbilityCommand();
				SteamManager.ForceBacktoAbilitySelect();
				AudioManager.Get().Play("return");
				CharacterStatsList.isLoading = true;
				this.Transition();
				return;
			}
			if (this.timeSinceLastStartSuggest > 0.1f)
			{
				SteamManager.instance.SendReturnToAbilitySelectSuggest();
				AudioManager.Get().Play("return");
				this.timeSinceLastStartSuggest = 0f;
				return;
			}
		}
		else
		{
			this.abilitySelectUi.NotifySomeoneIsBlockedByOpenAbilityList(startedId);
		}
	}

	// Token: 0x0600097C RID: 2428 RVA: 0x0005E995 File Offset: 0x0005CB95
	private void LateUpdate()
	{
		this.timeSinceDisabled += Time.deltaTime;
		this.timeSinceLastStartSuggest += Time.deltaTime;
		if (GameLobby.isOnlineGame)
		{
			this.OnlineUpdate();
			return;
		}
		this.OfflineUpdate();
	}

	// Token: 0x0600097D RID: 2429 RVA: 0x0005E9D0 File Offset: 0x0005CBD0
	public static void ForceBackToAbilitySelectImmediately()
	{
		if (WinnerTriangleCanvas.instance != null)
		{
			GameObject gameObject = WinnerTriangleCanvas.instance.gameObject;
			GameObject gameObject2 = WinnerTriangleCanvas.instance.charStatsList.transform.parent.gameObject;
			gameObject.SetActive(false);
			gameObject2.SetActive(false);
		}
		CharacterStatsList.hostRequestsBackToAbilitySelect = false;
		CharacterStatsList.hostRequestsNextLevelLoad = false;
		GameSessionHandler.InstantlyLoadAbilitySelectScene();
	}

	// Token: 0x0600097E RID: 2430 RVA: 0x0005EA2C File Offset: 0x0005CC2C
	public static void ForceBackToAbilitySelectTransitionFade()
	{
		CharacterStatsList.hostRequestsBackToAbilitySelect = false;
		CharacterStatsList.hostRequestsNextLevelLoad = false;
		CharacterStatsList.isLoading = true;
		GameSessionHandler.LoadAbilitySelectScene();
	}

	// Token: 0x0600097F RID: 2431 RVA: 0x0005EA45 File Offset: 0x0005CC45
	public static void ForceNextLevelImmediately()
	{
		CharacterStatsList.hostRequestsNextLevelLoad = false;
		CharacterStatsList.hostRequestsBackToAbilitySelect = false;
		AudioManager.Get().Play("startGame");
		CharacterStatsList.isLoading = true;
		GameSessionHandler.LoadNextLevelScene();
	}

	// Token: 0x06000980 RID: 2432 RVA: 0x0005EA70 File Offset: 0x0005CC70
	private void OnlineUpdate()
	{
		if (CharacterStatsList.hostRequestsNextLevelLoad)
		{
			this.Transition();
			CharacterStatsList.ForceNextLevelImmediately();
			return;
		}
		if (CharacterStatsList.hostRequestsBackToAbilitySelect)
		{
			this.Transition();
			CharacterStatsList.ForceBackToAbilitySelectTransitionFade();
			return;
		}
		CharacterStatsList.hostRequestsBackToAbilitySelect = false;
		CharacterStatsList.hostRequestsNextLevelLoad = false;
		bool flag = true;
		bool flag2 = false;
		bool flag3 = false;
		if (SteamManager.LocalPlayerIsLobbyOwner)
		{
			if (CharacterStatsList.someoneSuggestedNextLevel)
			{
				flag2 = true;
			}
			else if (CharacterStatsList.someoneSuggestedBacktoAbilitySelect)
			{
				flag3 = true;
			}
			CharacterStatsList.someoneSuggestedNextLevel = false;
			CharacterStatsList.someoneSuggestedBacktoAbilitySelect = false;
		}
		List<Player> list = PlayerHandler.Get().PlayerList();
		Player player = null;
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].IsLocalPlayer)
			{
				player = list[i];
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j].IsLocalPlayer)
			{
				flag &= !list[j].HasAbilitySelectOpenend;
			}
		}
		List<SteamConnection> connectedPlayers = SteamManager.instance.connectedPlayers;
		for (int k = 0; k < connectedPlayers.Count; k++)
		{
			bool flag4 = false;
			for (int l = 0; l < list.Count; l++)
			{
				if (list[l].steamId == connectedPlayers[k].id)
				{
					flag4 = list[l].WonThisRound;
				}
			}
			flag &= (flag4 || connectedPlayers[k].lobby_isReady);
		}
		if (!CharacterStatsList.isLoading && this.timeSinceDisabled > this.TimeBeforeInputsAreAllowed)
		{
			if (player.StartButton_isDown_RAW() || player.JumpButton_isDown_RAW())
			{
				flag2 = true;
			}
			if ((player.AbilityButton_2_IsDown_RAW() && !player.UsesKeyboardAndMouse) || player.SelectButton_isDown_RAW())
			{
				flag3 = true;
			}
			if (flag3 && GameSession.IsInitialized())
			{
				this.TryReturnToAbilitySelect_online(flag, player.Id);
				return;
			}
			if (flag2)
			{
				this.TryStartNextLevel_online(flag, player.Id);
			}
		}
	}

	// Token: 0x06000981 RID: 2433 RVA: 0x0005EC48 File Offset: 0x0005CE48
	private void OfflineUpdate()
	{
		bool flag = false;
		bool flag2 = false;
		int blockedPlayerId = -1;
		int blockedPlayerId2 = -1;
		List<Player> list = PlayerHandler.Get().PlayerList();
		bool flag3 = true;
		for (int i = 0; i < list.Count; i++)
		{
			flag3 &= !list[i].HasAbilitySelectOpenend;
		}
		if (!CharacterStatsList.isLoading && this.timeSinceDisabled > this.TimeBeforeInputsAreAllowed)
		{
			for (int j = 0; j < PlayerHandler.Get().NumberOfPlayers(); j++)
			{
				Player player = PlayerHandler.Get().PlayerList()[j];
				int id = player.Id;
				if (player.StartButton_isDown_RAW() || player.JumpButton_isDown_RAW())
				{
					flag = true;
					blockedPlayerId = id;
				}
			}
			for (int k = 0; k < PlayerHandler.Get().NumberOfPlayers(); k++)
			{
				Player player2 = PlayerHandler.Get().PlayerList()[k];
				int id2 = player2.Id;
				if ((player2.AbilityButton_2_IsDown_RAW() && !player2.UsesKeyboardAndMouse) || player2.SelectButton_isDown_RAW())
				{
					flag2 = true;
					blockedPlayerId2 = id2;
				}
			}
			if (flag2 && GameSession.IsInitialized())
			{
				if (flag3)
				{
					CharacterStatsList.isLoading = true;
					this.Transition();
					GameSessionHandler.LoadAbilitySelectScene();
					return;
				}
				this.abilitySelectUi.NotifySomeoneIsBlockedByOpenAbilityList(blockedPlayerId2);
				return;
			}
			else if (flag)
			{
				if (flag3)
				{
					AudioManager.Get().Play("startGame");
					CharacterStatsList.isLoading = true;
					this.Transition();
					GameSessionHandler.LoadNextLevelScene();
					return;
				}
				this.abilitySelectUi.NotifySomeoneIsBlockedByOpenAbilityList(blockedPlayerId);
			}
		}
	}

	// Token: 0x06000982 RID: 2434 RVA: 0x0005EDB8 File Offset: 0x0005CFB8
	private void Transition()
	{
		base.StopAllCoroutines();
		for (int i = 0; i < this.playerRows.Count; i++)
		{
			base.StartCoroutine(this.DelayedRemove(this.playerRows[i], (float)i * this.DelaySpacing / this.transitionSpeed, CharacterStatsList.deleteDelay));
		}
		PlayerHandler.Get().PlayerList();
		base.StartCoroutine(this.DelayedDeactivate(this.changeAbilitiesRef, 1f * this.DelaySpacing / this.transitionSpeed, CharacterStatsList.deleteDelay));
		base.StartCoroutine(this.DelayedDeactivate(this.nextLevelRef, 2f * this.DelaySpacing / this.transitionSpeed, CharacterStatsList.deleteDelay));
		if (this.WinnerTriangleRef.isActiveAndEnabled)
		{
			this.WinnerTriangleRef.SetBool("visible", false);
		}
		if (this.DrawTriangleRef.isActiveAndEnabled)
		{
			this.DrawTriangleRef.SetBool("visible", false);
		}
		if (this.teams2v2TriangleRef.isActiveAndEnabled)
		{
			this.teams2v2TriangleRef.SetBool("visible", false);
		}
		if (this.teams3v1TriangleRef.isActiveAndEnabled)
		{
			this.teams3v1TriangleRef.SetBool("visible", false);
		}
	}

	// Token: 0x06000983 RID: 2435 RVA: 0x0005EEE8 File Offset: 0x0005D0E8
	private void OnDisable()
	{
		for (int i = 0; i < this.playerRows.Count; i++)
		{
			Updater.DestroyFix(this.playerRows[i]);
		}
		this.playerRows.Clear();
		this.changeAbilitiesRef.SetActive(false);
		this.nextLevelRef.SetActive(false);
		this.timeSinceDisabled = 0f;
	}

	// Token: 0x06000984 RID: 2436 RVA: 0x0005EF4C File Offset: 0x0005D14C
	private void OnEnable()
	{
		CharacterStatsList.isLoading = false;
		this.playerRows = new List<GameObject>();
		List<Player> list = PlayerHandler.Get().PlayerList();
		List<Player> list2 = new List<Player>();
		for (int i = 0; i < list.Count; i++)
		{
			list2.Add(list[i]);
		}
		int num = 0;
		for (int j = 0; j < list2.Count; j++)
		{
			if (list2[j].IsMostRecentWinner)
			{
				num++;
			}
		}
		bool flag = false;
		if (num > 1)
		{
			for (int k = 0; k < list2.Count; k++)
			{
				if (list2[k].IsMostRecentWinner)
				{
					for (int l = k + 1; l < list2.Count; l++)
					{
						if (list2[l].IsMostRecentWinner)
						{
							flag |= (list2[l].Team != list2[k].Team);
						}
					}
				}
			}
		}
		list2.Sort(new PlayerSorter());
		if (num == 1)
		{
			this.DrawTriangleRef.gameObject.SetActive(false);
			this.teams2v2TriangleRef.gameObject.SetActive(false);
			this.teams3v1TriangleRef.gameObject.SetActive(false);
			this.WinnerTriangleRef.gameObject.SetActive(true);
			this.WinnerRef.material = list2[0].Color;
			this.WinnerTriangleRef.SetBool("visible", true);
		}
		else if (flag)
		{
			this.WinnerTriangleRef.gameObject.SetActive(false);
			this.teams2v2TriangleRef.gameObject.SetActive(false);
			this.teams3v1TriangleRef.gameObject.SetActive(false);
			this.DrawTriangleRef.gameObject.SetActive(true);
			this.DrawTriangleRef.SetBool("visible", true);
			int m = 0;
			for (int n = 0; n < list2.Count; n++)
			{
				if (list2[n].IsMostRecentWinner)
				{
					this.winnersOfDraw[m].gameObject.SetActive(true);
					this.winnersOfDraw[m].material = list2[n].Color;
					m++;
				}
			}
			while (m < this.winnersOfDraw.Length)
			{
				this.winnersOfDraw[m].gameObject.SetActive(false);
				m++;
			}
		}
		else if (num == 2)
		{
			this.WinnerTriangleRef.gameObject.SetActive(false);
			this.DrawTriangleRef.gameObject.SetActive(false);
			this.teams3v1TriangleRef.gameObject.SetActive(false);
			this.teams2v2TriangleRef.gameObject.SetActive(true);
			this.teams2v2WinnersRef[0].material = list2[0].Color;
			this.teams2v2WinnersRef[1].material = list2[1].Color;
			this.teams2v2TriangleRef.SetBool("visible", true);
		}
		else
		{
			this.WinnerTriangleRef.gameObject.SetActive(false);
			this.DrawTriangleRef.gameObject.SetActive(false);
			this.teams2v2TriangleRef.gameObject.SetActive(false);
			this.teams3v1TriangleRef.gameObject.SetActive(true);
			this.teams3v1WinnersRef[0].material = list2[0].Color;
			this.teams3v1WinnersRef[1].material = list2[1].Color;
			this.teams3v1WinnersRef[2].material = list2[2].Color;
			this.teams3v1TriangleRef.SetBool("visible", true);
		}
		base.StartCoroutine(this.DelayedActivate(this.changeAbilitiesRef, this.Delay + (float)list2.Count * this.DelaySpacing + this.buttonsTextsDelay));
		base.StartCoroutine(this.DelayedActivate(this.nextLevelRef, this.Delay + (float)(list2.Count + 1) * this.DelaySpacing + this.buttonsTextsDelay));
	}

	// Token: 0x04000BE8 RID: 3048
	public float YOffset;

	// Token: 0x04000BE9 RID: 3049
	public float Delay;

	// Token: 0x04000BEA RID: 3050
	public float DelaySpacing;

	// Token: 0x04000BEB RID: 3051
	public float buttonsTextsDelay;

	// Token: 0x04000BEC RID: 3052
	public GameObject nextLevelRef;

	// Token: 0x04000BED RID: 3053
	public GameObject changeAbilitiesRef;

	// Token: 0x04000BEE RID: 3054
	public Image WinnerRef;

	// Token: 0x04000BEF RID: 3055
	public Animator WinnerTriangleRef;

	// Token: 0x04000BF0 RID: 3056
	public Image[] winnersOfDraw;

	// Token: 0x04000BF1 RID: 3057
	public Animator DrawTriangleRef;

	// Token: 0x04000BF2 RID: 3058
	public Image[] teams2v2WinnersRef;

	// Token: 0x04000BF3 RID: 3059
	public Animator teams2v2TriangleRef;

	// Token: 0x04000BF4 RID: 3060
	public Image[] teams3v1WinnersRef;

	// Token: 0x04000BF5 RID: 3061
	public Animator teams3v1TriangleRef;

	// Token: 0x04000BF6 RID: 3062
	private List<GameObject> playerRows;

	// Token: 0x04000BF7 RID: 3063
	public HandleAbilitySelectUI abilitySelectUi;

	// Token: 0x04000BF8 RID: 3064
	private static bool hostRequestsNextLevelLoad = false;

	// Token: 0x04000BF9 RID: 3065
	private static bool hostRequestsBackToAbilitySelect = false;

	// Token: 0x04000BFA RID: 3066
	private static bool someoneSuggestedNextLevel = false;

	// Token: 0x04000BFB RID: 3067
	private static bool someoneSuggestedBacktoAbilitySelect = false;

	// Token: 0x04000BFC RID: 3068
	private float timeSinceLastStartSuggest = 100000f;

	// Token: 0x04000BFD RID: 3069
	public NamedSpriteList abilityIcons;

	// Token: 0x04000BFE RID: 3070
	private static bool isLoading = false;

	// Token: 0x04000BFF RID: 3071
	public float TimeBeforeInputsAreAllowed = 2f;

	// Token: 0x04000C00 RID: 3072
	private static float deleteDelay = 5f;

	// Token: 0x04000C01 RID: 3073
	public float transitionSpeed = 1f;

	// Token: 0x04000C02 RID: 3074
	private float timeSinceDisabled;
}
