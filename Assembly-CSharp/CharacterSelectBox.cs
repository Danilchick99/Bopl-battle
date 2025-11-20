using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Token: 0x02000101 RID: 257
public class CharacterSelectBox : MonoBehaviour
{
	// Token: 0x06000932 RID: 2354 RVA: 0x0005B848 File Offset: 0x00059A48
	public void SetInputsEnabled(bool enabled)
	{
		base.enabled = enabled;
		this.selectables[1].text.enabled = enabled;
		for (int i = 1; i < this.selectables.Count; i++)
		{
			this.selectables[i].gameObject.SetActive(enabled);
		}
	}

	// Token: 0x06000933 RID: 2355 RVA: 0x0005B8A0 File Offset: 0x00059AA0
	private void AdaptToNrOfAbilites(bool animate = false)
	{
		int num = (Settings.Get() == null) ? 3 : Settings.Get().NumberOfAbilities;
		this.currentNumberOfAbilites = num;
		int index = 4;
		int index2 = 3;
		int index3 = 2;
		if (num == 1)
		{
			this.selectables[index2].Skip = true;
			((SelectAbility)this.selectables[index2]).DisableAbility();
			this.selectables[index2].gameObject.SetActive(false);
		}
		if (num <= 2)
		{
			this.selectables[index].Skip = true;
			((SelectAbility)this.selectables[index]).DisableAbility();
			this.selectables[index].gameObject.SetActive(false);
		}
		if (num >= 2)
		{
			this.selectables[index2].Skip = false;
			((SelectAbility)this.selectables[index2]).EnableAbility();
			this.selectables[index2].gameObject.SetActive(true);
		}
		if (num == 3)
		{
			this.selectables[index].Skip = false;
			((SelectAbility)this.selectables[index]).EnableAbility();
			this.selectables[index].gameObject.SetActive(true);
		}
		switch (num)
		{
		case 1:
		{
			RectTransform component = this.selectables[index3].GetComponent<RectTransform>();
			component.anchoredPosition = new Vector2(component.anchoredPosition.x, this.AbilitySelectYPos1);
			break;
		}
		case 2:
		{
			RectTransform component2 = this.selectables[index3].GetComponent<RectTransform>();
			component2.anchoredPosition = new Vector2(component2.anchoredPosition.x, this.AbilitySelectYPos2[0]);
			RectTransform component3 = this.selectables[index2].GetComponent<RectTransform>();
			component3.anchoredPosition = new Vector2(component3.anchoredPosition.x, this.AbilitySelectYPos2[1]);
			break;
		}
		case 3:
		{
			RectTransform component4 = this.selectables[index3].GetComponent<RectTransform>();
			component4.anchoredPosition = new Vector2(component4.anchoredPosition.x, this.originalAbilitySelectPos[0]);
			RectTransform component5 = this.selectables[index2].GetComponent<RectTransform>();
			component5.anchoredPosition = new Vector2(component5.anchoredPosition.x, this.originalAbilitySelectPos[1]);
			RectTransform component6 = this.selectables[index].GetComponent<RectTransform>();
			component6.anchoredPosition = new Vector2(component6.anchoredPosition.x, this.originalAbilitySelectPos[2]);
			break;
		}
		}
		if (animate)
		{
			for (int i = 0; i < this.animateSelectables.Length - 1; i++)
			{
				this.animateSelectables[i].AnimateIn();
			}
		}
		this.Move(0);
	}

	// Token: 0x06000934 RID: 2356 RVA: 0x0005BB48 File Offset: 0x00059D48
	private void Awake()
	{
		this.originalAbilitySelectPos = new float[3];
		this.originalAbilitySelectPos[0] = this.selectables[2].GetComponent<RectTransform>().anchoredPosition.y;
		this.originalAbilitySelectPos[1] = this.selectables[3].GetComponent<RectTransform>().anchoredPosition.y;
		this.originalAbilitySelectPos[2] = this.selectables[4].GetComponent<RectTransform>().anchoredPosition.y;
		this.AdaptToNrOfAbilites(false);
	}

	// Token: 0x06000935 RID: 2357 RVA: 0x0005BBD4 File Offset: 0x00059DD4
	public void OnEnterReady()
	{
		if (this.menuState == CharSelectMenu.select)
		{
			this.animateSelect.AnimateOut();
			this.animateReady.AnimateIn();
			for (int i = 0; i < this.animateReadyBox.Length; i++)
			{
				this.animateReadyBox[i].AnimateIn();
			}
		}
		this.menuState = CharSelectMenu.ready;
		this.Deselect();
		this.UpdatePlayerInit();
	}

	// Token: 0x06000936 RID: 2358 RVA: 0x0005BC34 File Offset: 0x00059E34
	internal void SetToPlayerChoices(Player player)
	{
		this.UseskeyboardMouse = player.UsesKeyboardAndMouse;
		this.joinColor.GetComponent<CharSelectClickToJoin>().LoadPlayerChoice(player);
		CharacterSelectBox.occupiedRectangles[this.RectangleIndex] = true;
		for (int i = 0; i < this.animateSelectables.Length; i++)
		{
			this.animateSelectables[i].AnimateIn();
		}
		this.animateSelect.AnimateIn();
		this.animateJoin.AnimateOut();
		this.menuState = CharSelectMenu.select;
		this.SetSelected(1);
		this.UpdatePlayerInit();
		for (int j = 0; j < this.selectables.Count; j++)
		{
			this.selectables[j].SetToPlayerChoices(player, j - 2);
		}
	}

	// Token: 0x06000937 RID: 2359 RVA: 0x0005BCE0 File Offset: 0x00059EE0
	public void UpdatePlayerInit()
	{
		if (this.menuState == CharSelectMenu.join)
		{
			this.playerInit = default(PlayerInit);
			return;
		}
		this.playerInit.usesKeyboardMouse = this.UseskeyboardMouse;
		this.playerInit.inputDevice = this.currentGamePad;
		for (int i = 0; i < this.selectables.Count; i++)
		{
			this.selectables[i].UpdatePlayerInit(ref this.playerInit, i - 2);
		}
	}

	// Token: 0x06000938 RID: 2360 RVA: 0x0005BD54 File Offset: 0x00059F54
	public void OnEnterJoin()
	{
		if (this.UseskeyboardMouse)
		{
			CharacterSelectBox.keyboardMouseIsOccupied = false;
		}
		this.UseskeyboardMouse = false;
		CharacterSelectBox.deviceIds[this.RectangleIndex] = 0;
		CharacterSelectBox.occupiedRectangles[this.RectangleIndex] = false;
		if (this.menuState == CharSelectMenu.select)
		{
			this.animateSelect.AnimateIn_reverse();
			this.animateJoin.AnimateOut_reverse();
			AudioManager.Get().Play("decline");
		}
		this.menuState = CharSelectMenu.join;
		this.Deselect();
		this.UpdatePlayerInit();
	}

	// Token: 0x06000939 RID: 2361 RVA: 0x0005BDD4 File Offset: 0x00059FD4
	public void OnEnterSelect()
	{
		CharacterSelectBox.occupiedRectangles[this.RectangleIndex] = true;
		if (this.UseskeyboardMouse)
		{
			this.rebindImageControllerImage.sprite = this.keyboardMouseSprite;
		}
		else
		{
			this.rebindImageControllerImage.sprite = this.controllerSprite;
		}
		if (this.menuState == CharSelectMenu.join)
		{
			for (int i = 0; i < this.animateSelectables.Length; i++)
			{
				this.animateSelectables[i].AnimateIn();
			}
			this.animateSelect.AnimateIn();
			this.animateJoin.AnimateOut();
		}
		else
		{
			for (int j = 0; j < this.animateSelectables.Length - 1; j++)
			{
				this.animateSelectables[j].AnimateIn();
			}
			this.animateSelect.AnimateOut_reverse();
			this.animateReady.AnimateIn_reverse();
			AudioManager.Get().Play("decline");
		}
		this.menuState = CharSelectMenu.select;
		this.SetSelected(1);
		this.UpdatePlayerInit();
	}

	// Token: 0x0600093A RID: 2362 RVA: 0x0005BEB5 File Offset: 0x0005A0B5
	public void ClickLeft()
	{
		if (this.menuState == CharSelectMenu.select && this.UseskeyboardMouse)
		{
			this.selectables[this.selectedIndex].Move(false);
		}
	}

	// Token: 0x0600093B RID: 2363 RVA: 0x0005BEDF File Offset: 0x0005A0DF
	public void ClickRight()
	{
		if (this.menuState == CharSelectMenu.select && this.UseskeyboardMouse)
		{
			this.selectables[this.selectedIndex].Move(true);
		}
	}

	// Token: 0x0600093C RID: 2364 RVA: 0x0005BF09 File Offset: 0x0005A109
	public void SetSelectedHover(int index)
	{
		if (this.menuState == CharSelectMenu.select && this.UseskeyboardMouse)
		{
			this.SetSelected(index);
		}
	}

	// Token: 0x0600093D RID: 2365 RVA: 0x0005BF24 File Offset: 0x0005A124
	public void SetSelected(int index)
	{
		if (this.selectables[index].Skip)
		{
			return;
		}
		SelectableMonoBehaviour selectableMonoBehaviour = this.selectables[this.selectedIndex];
		if (selectableMonoBehaviour != null)
		{
			selectableMonoBehaviour.DeActivate();
		}
		SelectableMonoBehaviour selectableMonoBehaviour2 = this.selectables[index];
		if (selectableMonoBehaviour2 != null)
		{
			selectableMonoBehaviour2.Activate();
		}
		this.selectables[index].Select(-1);
		if (this.imagesToDisable[this.selectedIndex] != null)
		{
			this.imagesToDisable[this.selectedIndex].enabled = true;
		}
		if (this.imagesToDisable[index] != null)
		{
			this.imagesToDisable[index].enabled = false;
		}
		this.selectedIndex = index;
		float y = this.selectables[index].GetComponent<RectTransform>().anchoredPosition.y;
		if (index == 0 || index == 6)
		{
			y = -1024f;
		}
		this.arrows.anchoredPosition = new Vector2(0f, y);
		this.arrowL.anchoredPosition = new Vector2(-this.arrow_Separation_YPos[index].x, 0f);
		this.arrowR.anchoredPosition = new Vector2(this.arrow_Separation_YPos[index].x, 0f);
	}

	// Token: 0x0600093E RID: 2366 RVA: 0x0005C073 File Offset: 0x0005A273
	public void Deselect()
	{
		SelectableMonoBehaviour selectableMonoBehaviour = this.selectables[this.selectedIndex];
		if (selectableMonoBehaviour == null)
		{
			return;
		}
		selectableMonoBehaviour.DeActivate();
	}

	// Token: 0x0600093F RID: 2367 RVA: 0x0005C090 File Offset: 0x0005A290
	private void Move(int movement)
	{
		int num = (this.selectedIndex + movement + this.selectables.Count) % this.selectables.Count;
		if (movement > 0)
		{
			while (this.selectables[num].Skip)
			{
				num = (num + 1 + this.selectables.Count) % this.selectables.Count;
			}
		}
		else
		{
			while (this.selectables[num].Skip)
			{
				num = (num - 1 + this.selectables.Count) % this.selectables.Count;
			}
		}
		this.SetSelected(num);
	}

	// Token: 0x06000940 RID: 2368 RVA: 0x0005C12B File Offset: 0x0005A32B
	private void Update()
	{
		if (((Settings.Get() == null) ? 3 : Settings.Get().NumberOfAbilities) != this.currentNumberOfAbilites)
		{
			this.AdaptToNrOfAbilites(true);
		}
	}

	// Token: 0x06000941 RID: 2369 RVA: 0x0005C158 File Offset: 0x0005A358
	private void LateUpdate()
	{
		Keyboard current = Keyboard.current;
		this.UpdatePlayerInit();
		if (this.UseskeyboardMouse || this.currentGamePad != null)
		{
			if (this.menuState == CharSelectMenu.select)
			{
				if ((this.UseskeyboardMouse && (current.wKey.wasPressedThisFrame || current.upArrowKey.wasPressedThisFrame)) || (this.currentGamePad != null && (this.currentGamePad.leftStick.up.wasPressedThisFrame || this.currentGamePad.dpad.up.wasPressedThisFrame)))
				{
					this.Move(-1);
				}
				else if ((this.UseskeyboardMouse && (current.sKey.wasPressedThisFrame || current.downArrowKey.wasPressedThisFrame)) || (this.currentGamePad != null && (this.currentGamePad.leftStick.down.wasPressedThisFrame || this.currentGamePad.dpad.down.wasPressedThisFrame)))
				{
					this.Move(1);
				}
				else if ((this.UseskeyboardMouse && current.enterKey.wasPressedThisFrame) || (this.currentGamePad != null && this.currentGamePad.aButton.wasPressedThisFrame))
				{
					if (this.selectedIndex == 2 || this.selectedIndex == 3 || this.selectedIndex == 4)
					{
						SelectAbility selectAbility = (SelectAbility)this.selectables[this.selectedIndex];
						selectAbility.PlayScaleAnimation();
						this.abilityGrid.Init(this.UseskeyboardMouse, this.currentGamePad, selectAbility.SelectedIndex);
						this.menuState = CharSelectMenu.abilityGrid;
						return;
					}
					if (this.selectedIndex != 0)
					{
						this.Move(1);
					}
				}
			}
			if ((this.UseskeyboardMouse && (current.escapeKey.wasPressedThisFrame || current.backspaceKey.wasPressedThisFrame)) || (this.currentGamePad != null && (this.currentGamePad.bButton.wasPressedThisFrame || this.currentGamePad.selectButton.wasPressedThisFrame)))
			{
				switch (this.menuState)
				{
				case CharSelectMenu.select:
					this.OnEnterJoin();
					return;
				case CharSelectMenu.ready:
					this.OnEnterSelect();
					return;
				case CharSelectMenu.trueReady:
					CharacterSelectHandler_online.CancelLocalReady();
					this.OnEnterSelect();
					return;
				case CharSelectMenu.abilityGrid:
					this.menuState = CharSelectMenu.select;
					this.abilityGrid.DeInit();
					AudioManager.Get().Play("decline");
					return;
				default:
					return;
				}
			}
			else if (this.menuState == CharSelectMenu.ready && CharacterSelectHandler.startButtonAvailable)
			{
				if ((this.UseskeyboardMouse && current.enterKey.wasPressedThisFrame) || (this.currentGamePad != null && (this.currentGamePad.aButton.wasPressedThisFrame || this.currentGamePad.startButton.wasPressedThisFrame)))
				{
					CharacterSelectHandler.TryStartGame();
					return;
				}
			}
			else if (this.menuState == CharSelectMenu.trueReady && CharacterSelectHandler_online.startButtonAvailable)
			{
				if ((this.UseskeyboardMouse && current.enterKey.wasPressedThisFrame) || (this.currentGamePad != null && (this.currentGamePad.aButton.wasPressedThisFrame || this.currentGamePad.startButton.wasPressedThisFrame)))
				{
					CharacterSelectHandler_online.TryStartGame(true);
					return;
				}
			}
			else if (this.menuState == CharSelectMenu.abilityGrid && ((this.UseskeyboardMouse && current.enterKey.wasPressedThisFrame) || (this.currentGamePad != null && (this.currentGamePad.startButton.wasPressedThisFrame || this.currentGamePad.aButton.wasPressedThisFrame))))
			{
				this.CloseAbilityGrid(this.abilityGrid.SelectedIcon + 1);
				return;
			}
		}
	}

	// Token: 0x06000942 RID: 2370 RVA: 0x0005C4B8 File Offset: 0x0005A6B8
	public void CloseAbilityGrid(int abilityChoice)
	{
		if (!SteamManager.instance.dlc.HasDLC() && abilityChoice >= this.abilityGrid.abilityIcons_demo.sprites.Count)
		{
			return;
		}
		this.selectables[this.selectedIndex].Select(abilityChoice);
		((SelectAbility)this.selectables[this.selectedIndex]).PlayDelayedScaleAnimation(0.1f);
		this.abilityGrid.DeInit();
		this.menuState = CharSelectMenu.select;
		AudioManager.Get().Play("accept");
	}

	// Token: 0x06000943 RID: 2371 RVA: 0x0005C547 File Offset: 0x0005A747
	public void ClickEnterAbilityGrid()
	{
		if (this.UseskeyboardMouse)
		{
			this.EnterAbilityGrid();
		}
	}

	// Token: 0x06000944 RID: 2372 RVA: 0x0005C558 File Offset: 0x0005A758
	public void EnterAbilityGrid()
	{
		if (this.menuState == CharSelectMenu.select)
		{
			SelectAbility selectAbility = (SelectAbility)this.selectables[this.selectedIndex];
			selectAbility.PlayScaleAnimation();
			this.abilityGrid.Init(this.UseskeyboardMouse, this.currentGamePad, selectAbility.SelectedIndex);
			this.menuState = CharSelectMenu.abilityGrid;
			return;
		}
	}

	// Token: 0x04000B82 RID: 2946
	public PlayerInit playerInit;

	// Token: 0x04000B83 RID: 2947
	public List<SelectableMonoBehaviour> selectables;

	// Token: 0x04000B84 RID: 2948
	public List<Vector2> arrow_Separation_YPos;

	// Token: 0x04000B85 RID: 2949
	public List<Image> imagesToDisable;

	// Token: 0x04000B86 RID: 2950
	public RectTransform arrows;

	// Token: 0x04000B87 RID: 2951
	public RectTransform arrowL;

	// Token: 0x04000B88 RID: 2952
	public RectTransform arrowR;

	// Token: 0x04000B89 RID: 2953
	public RectTransform joinColor;

	// Token: 0x04000B8A RID: 2954
	public RectTransform joinBorder;

	// Token: 0x04000B8B RID: 2955
	public RectTransform selectColor;

	// Token: 0x04000B8C RID: 2956
	public RectTransform selectBorder;

	// Token: 0x04000B8D RID: 2957
	public RectTransform readyColor;

	// Token: 0x04000B8E RID: 2958
	public RectTransform readyBorder;

	// Token: 0x04000B8F RID: 2959
	public TextMeshProUGUI readyPlayerNameText;

	// Token: 0x04000B90 RID: 2960
	private int selectedIndex;

	// Token: 0x04000B91 RID: 2961
	public CharSelectMenu menuState;

	// Token: 0x04000B92 RID: 2962
	public bool UseskeyboardMouse;

	// Token: 0x04000B93 RID: 2963
	public int RectangleIndex;

	// Token: 0x04000B94 RID: 2964
	public static bool keyboardMouseIsOccupied = false;

	// Token: 0x04000B95 RID: 2965
	public static bool[] occupiedRectangles = new bool[5];

	// Token: 0x04000B96 RID: 2966
	public static int[] deviceIds = new int[5];

	// Token: 0x04000B97 RID: 2967
	[HideInInspector]
	public Gamepad currentGamePad;

	// Token: 0x04000B98 RID: 2968
	public AnimateInOutUI animateJoin;

	// Token: 0x04000B99 RID: 2969
	public AnimateInOutUI animateSelect;

	// Token: 0x04000B9A RID: 2970
	public AnimateInOutUI animateReady;

	// Token: 0x04000B9B RID: 2971
	private float[] originalAbilitySelectPos;

	// Token: 0x04000B9C RID: 2972
	public float[] AbilitySelectYPos2;

	// Token: 0x04000B9D RID: 2973
	public float AbilitySelectYPos1;

	// Token: 0x04000B9E RID: 2974
	public AnimateInOutUI[] animateSelectables;

	// Token: 0x04000B9F RID: 2975
	public AnimateInOutUI[] animateReadyBox;

	// Token: 0x04000BA0 RID: 2976
	public Image rebindImageControllerImage;

	// Token: 0x04000BA1 RID: 2977
	public Sprite controllerSprite;

	// Token: 0x04000BA2 RID: 2978
	public Sprite keyboardMouseSprite;

	// Token: 0x04000BA3 RID: 2979
	private const int ab1Index = 4;

	// Token: 0x04000BA4 RID: 2980
	private const int ab2Index = 3;

	// Token: 0x04000BA5 RID: 2981
	private const int ab3Index = 2;

	// Token: 0x04000BA6 RID: 2982
	private int currentNumberOfAbilites;

	// Token: 0x04000BA7 RID: 2983
	public AbilityGrid abilityGrid;
}
