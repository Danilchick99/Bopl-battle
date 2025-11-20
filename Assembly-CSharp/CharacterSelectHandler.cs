using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Token: 0x02000102 RID: 258
public class CharacterSelectHandler : MonoBehaviour
{
	// Token: 0x06000947 RID: 2375 RVA: 0x0005C5D6 File Offset: 0x0005A7D6
	public void HoverStartButton()
	{
		this.isHovering = true;
		this.timeSinceHover = 0f;
	}

	// Token: 0x06000948 RID: 2376 RVA: 0x0005C5EA File Offset: 0x0005A7EA
	public void DeHoverStartButton()
	{
		this.isHovering = false;
		this.timeSinceHover = Mathf.Min(this.timeSinceHover, 1f / this.fadeSpeed);
	}

	// Token: 0x06000949 RID: 2377 RVA: 0x0005C610 File Offset: 0x0005A810
	public void ClickStartButton()
	{
		CharacterSelectHandler.TryStartGame();
	}

	// Token: 0x0600094A RID: 2378 RVA: 0x0005C617 File Offset: 0x0005A817
	public static void TryStartGame()
	{
		CharacterSelectHandler.selfRef.TryStartGame_inner();
	}

	// Token: 0x0600094B RID: 2379 RVA: 0x0005C624 File Offset: 0x0005A824
	private void TryStartGame_inner()
	{
		if (CharacterSelectHandler.startButtonAvailable && CharacterSelectHandler.allReadyForMoreThanOneFrame)
		{
			AudioManager audioManager = AudioManager.Get();
			if (audioManager != null)
			{
				audioManager.Play("startGame");
			}
			CharacterSelectHandler.startButtonAvailable = false;
			List<Player> list = PlayerHandler.Get().PlayerList();
			list.Clear();
			int num = 1;
			NamedSpriteList abilityIcons = SteamManager.instance.abilityIcons;
			for (int i = 0; i < this.characterSelectBoxes.Length; i++)
			{
				if (this.characterSelectBoxes[i].menuState == CharSelectMenu.ready)
				{
					PlayerInit playerInit = this.characterSelectBoxes[i].playerInit;
					Player player = new Player(num, playerInit.team);
					player.Color = this.playerColors[playerInit.color].playerMaterial;
					player.UsesKeyboardAndMouse = playerInit.usesKeyboardMouse;
					player.CanUseAbilities = true;
					player.inputDevice = playerInit.inputDevice;
					player.Abilities = new List<GameObject>(3);
					player.AbilityIcons = new List<Sprite>(3);
					player.Abilities.Add(abilityIcons.sprites[playerInit.ability0].associatedGameObject);
					player.AbilityIcons.Add(abilityIcons.sprites[playerInit.ability0].sprite);
					Settings settings = Settings.Get();
					if (settings != null && settings.NumberOfAbilities > 1)
					{
						player.Abilities.Add(abilityIcons.sprites[playerInit.ability1].associatedGameObject);
						player.AbilityIcons.Add(abilityIcons.sprites[playerInit.ability1].sprite);
					}
					Settings settings2 = Settings.Get();
					if (settings2 != null && settings2.NumberOfAbilities > 2)
					{
						player.Abilities.Add(abilityIcons.sprites[playerInit.ability2].associatedGameObject);
						player.AbilityIcons.Add(abilityIcons.sprites[playerInit.ability2].sprite);
					}
					player.CustomKeyBinding = playerInit.keybindOverride;
					num++;
					list.Add(player);
				}
			}
			GameSession.Init();
			SceneManager.LoadScene("Level1");
			if (!WinnerTriangleCanvas.HasBeenSpawned)
			{
				SceneManager.LoadScene("winnerTriangle", LoadSceneMode.Additive);
			}
		}
	}

	// Token: 0x0600094C RID: 2380 RVA: 0x0005C860 File Offset: 0x0005AA60
	public static bool IsColorTaken(int playerColor, CharacterSelectBox IgnoredCSB)
	{
		for (int i = 0; i < CharacterSelectHandler.selfRef.characterSelectBoxes.Length; i++)
		{
			if (!(CharacterSelectHandler.selfRef.characterSelectBoxes[i] == IgnoredCSB) && CharacterSelectHandler.selfRef.characterSelectBoxes[i].menuState == CharSelectMenu.ready && CharacterSelectHandler.selfRef.characterSelectBoxes[i].playerInit.color == playerColor)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600094D RID: 2381 RVA: 0x0005C8C8 File Offset: 0x0005AAC8
	private void Awake()
	{
		Application.targetFrameRate = 300;
		GameLobby.isOnlineGame = false;
		CharacterSelectHandler.startButtonAvailable = false;
		CharacterSelectHandler.selfRef = this;
		for (int i = 0; i < CharacterSelectBox.occupiedRectangles.Length; i++)
		{
			CharacterSelectBox.occupiedRectangles[i] = false;
		}
		for (int j = 0; j < CharacterSelectBox.deviceIds.Length; j++)
		{
			CharacterSelectBox.deviceIds[j] = 0;
		}
		for (int k = 0; k < this.characterSelectBoxes.Length; k++)
		{
			this.characterSelectBoxes[k].UseskeyboardMouse = false;
			this.characterSelectBoxes[k].currentGamePad = null;
		}
		CharacterSelectBox.keyboardMouseIsOccupied = false;
		SteamFrame.SetHidden(!SteamManager.currentlyLookingForPlayers);
	}

	// Token: 0x0600094E RID: 2382 RVA: 0x0005C968 File Offset: 0x0005AB68
	private void Start()
	{
		GameLobby.isOnlineGame = false;
		this.LoadPreviousChoices();
		AudioManager audioManager = AudioManager.Get();
		if (audioManager != null)
		{
			audioManager.OnEnteredMenus();
		}
		GameSession.inMenus = true;
		if (GameLobby.isOnlineGame && SteamManager.LocalPlayerIsLobbyOwner)
		{
			SteamManager.instance.currentLobby.SetJoinable(true);
		}
	}

	// Token: 0x0600094F RID: 2383 RVA: 0x0005C9B8 File Offset: 0x0005ABB8
	private void LoadPreviousChoices()
	{
		List<Player> list = PlayerHandler.Get().PlayerList();
		if (list.Count == 0)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			Player toPlayerChoices = list[i];
			this.characterSelectBoxes[i].SetToPlayerChoices(toPlayerChoices);
		}
	}

	// Token: 0x06000950 RID: 2384 RVA: 0x0005CA00 File Offset: 0x0005AC00
	private void Update()
	{
		if (this.goingBackOperation != null)
		{
			this.timeSinceBacking += Time.deltaTime;
			if (this.timeSinceBacking >= this.BackDelay)
			{
				this.goingBackOperation.allowSceneActivation = true;
				return;
			}
			float animateOutSpeed = this.AnimateOutSpeed;
			float deltaTime = Time.deltaTime;
			for (int i = 0; i < this.characterSelectBoxes.Length; i++)
			{
				if (this.timeSinceBacking > this.animateOutDelays[i])
				{
					RectTransform component = this.characterSelectBoxes[i].GetComponent<RectTransform>();
					component.anchoredPosition += (component.anchoredPosition - this.center).normalized * this.AnimateOutSpeed * this.timeSinceBacking;
				}
			}
			return;
		}
		else
		{
			Keyboard current = Keyboard.current;
			bool flag = false;
			foreach (Gamepad gamepad in Gamepad.all)
			{
				bool flag2 = true;
				for (int j = 0; j < CharacterSelectBox.deviceIds.Length; j++)
				{
					flag2 &= (CharacterSelectBox.deviceIds[j] != gamepad.deviceId);
				}
				if (flag2 && gamepad.selectButton.wasPressedThisFrame)
				{
					flag = true;
				}
			}
			bool flag3 = !CharacterSelectBox.keyboardMouseIsOccupied && (current.escapeKey.wasPressedThisFrame || current.backspaceKey.wasPressedThisFrame);
			if (flag || flag3)
			{
				PlayerHandler.Get().SetPlayerList(new List<Player>());
				this.goingBackOperation = SceneManager.LoadSceneAsync("MainMenu");
				AudioManager audioManager = AudioManager.Get();
				if (audioManager != null)
				{
					audioManager.Play("return");
				}
				AudioManager audioManager2 = AudioManager.Get();
				if (audioManager2 != null)
				{
					audioManager2.Play("menuWhoosh2");
				}
				this.goingBackOperation.allowSceneActivation = false;
				if (CharacterSelectHandler.startButtonAvailable)
				{
					this.startButton.AnimateOut();
				}
				for (int k = 0; k < this.characterSelectBoxes.Length; k++)
				{
					this.characterSelectBoxes[k].enabled = false;
				}
				return;
			}
			bool flag4 = CharacterSelectHandler.startButtonAvailable;
			bool flag5 = false;
			bool flag6 = true;
			bool flag7 = false;
			int num = 0;
			for (int l = 0; l < this.characterSelectBoxes.Length; l++)
			{
				if (this.characterSelectBoxes[l].menuState == CharSelectMenu.ready)
				{
					flag7 = true;
					num++;
				}
				else if (this.characterSelectBoxes[l].menuState == CharSelectMenu.select || this.characterSelectBoxes[l].menuState == CharSelectMenu.abilityGrid)
				{
					flag6 = false;
				}
				for (int m = 0; m < this.characterSelectBoxes.Length; m++)
				{
					if (this.characterSelectBoxes[l].playerInit.team != this.characterSelectBoxes[m].playerInit.team && l != m && this.characterSelectBoxes[m].menuState == CharSelectMenu.ready && this.characterSelectBoxes[l].menuState == CharSelectMenu.ready)
					{
						flag5 = true;
					}
				}
			}
			if ((flag6 && flag7 && flag5) || (num == 1 && flag6 && flag7))
			{
				if (!CharacterSelectHandler.startButtonAvailable)
				{
					this.startButton.AnimateIn();
					CharacterSelectHandler.startButtonAvailable = true;
				}
			}
			else
			{
				if (CharacterSelectHandler.startButtonAvailable)
				{
					this.startButton.AnimateIn_reverse();
					CharacterSelectHandler.startButtonAvailable = false;
				}
				CharacterSelectHandler.allReadyForMoreThanOneFrame = false;
			}
			if (CharacterSelectHandler.startButtonAvailable && flag4)
			{
				CharacterSelectHandler.allReadyForMoreThanOneFrame = true;
			}
			float t = this.timeSinceHover * this.fadeSpeed;
			if (this.isHovering)
			{
				this.timeSinceHover += Time.deltaTime;
			}
			else
			{
				this.timeSinceHover -= Time.deltaTime;
			}
			this.startText.color = Color.Lerp(this.darkBlue, Color.white, t);
			this.startBorder.color = Color.Lerp(this.blue, this.orange, t);
			return;
		}
	}

	// Token: 0x04000BA8 RID: 2984
	public CharacterSelectBox[] characterSelectBoxes;

	// Token: 0x04000BA9 RID: 2985
	public TextMeshProUGUI startText;

	// Token: 0x04000BAA RID: 2986
	public Image startBorder;

	// Token: 0x04000BAB RID: 2987
	public AnimateInOutUI startButton;

	// Token: 0x04000BAC RID: 2988
	public Color blue;

	// Token: 0x04000BAD RID: 2989
	public Color darkBlue;

	// Token: 0x04000BAE RID: 2990
	public Color orange;

	// Token: 0x04000BAF RID: 2991
	public static bool startButtonAvailable;

	// Token: 0x04000BB0 RID: 2992
	[SerializeField]
	private PlayerColors playerColors;

	// Token: 0x04000BB1 RID: 2993
	private static CharacterSelectHandler selfRef;

	// Token: 0x04000BB2 RID: 2994
	private static bool allReadyForMoreThanOneFrame;

	// Token: 0x04000BB3 RID: 2995
	public float AnimateOutSpeed = 1f;

	// Token: 0x04000BB4 RID: 2996
	public float BackDelay = 0.4f;

	// Token: 0x04000BB5 RID: 2997
	public Vector2 center;

	// Token: 0x04000BB6 RID: 2998
	private AsyncOperation goingBackOperation;

	// Token: 0x04000BB7 RID: 2999
	private float timeSinceBacking;

	// Token: 0x04000BB8 RID: 3000
	private RectTransform rectTransform;

	// Token: 0x04000BB9 RID: 3001
	[SerializeField]
	private float[] animateOutDelays;

	// Token: 0x04000BBA RID: 3002
	private float timeSinceHover;

	// Token: 0x04000BBB RID: 3003
	public float fadeSpeed = 10f;

	// Token: 0x04000BBC RID: 3004
	private bool isHovering;
}
