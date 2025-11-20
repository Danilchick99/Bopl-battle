using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Token: 0x02000136 RID: 310
public class TeamSelector : SelectableMonoBehaviour
{
	// Token: 0x06000AE9 RID: 2793 RVA: 0x00068F9F File Offset: 0x0006719F
	private void Awake()
	{
		this.animateOnTeamSwap = base.GetComponent<AnimateTransformUI>();
		this.text.font = LocalizedText.localizationTable.GetFont(Settings.Get().Language, false);
	}

	// Token: 0x06000AEA RID: 2794 RVA: 0x00068FD0 File Offset: 0x000671D0
	private void UpdateColors(float deltaTime)
	{
		this.timeSinceSelect += deltaTime;
		float t = this.timeSinceSelect / this.fadeDuration;
		Color color = Color.Lerp(this.borderColorImages[0].color, this.teams.teamColors[this.selectedIndex].border, t);
		Color color2 = Color.Lerp(this.fillColorImages[0].color, this.teams.teamColors[this.selectedIndex].fill, t);
		for (int i = 0; i < this.saturatedColorImages.Length; i++)
		{
			this.saturatedColorImages[i].color = this.teams.teamColors[this.selectedIndex].saturated;
		}
		for (int j = 0; j < this.fillColorImages.Length; j++)
		{
			this.fillColorImages[j].color = color2;
		}
		for (int k = 0; k < this.borderColorImages.Length; k++)
		{
			this.borderColorImages[k].color = color;
		}
		for (int l = 0; l < this.borderColorButtons.Length; l++)
		{
			ColorBlock colors = this.borderColorButtons[l].colors;
			colors.normalColor = color;
			this.borderColorButtons[l].colors = colors;
		}
		for (int m = 0; m < this.textsToColor.Length; m++)
		{
			this.textsToColor[m].color = color;
		}
		this.readyButton.SetBaseColor(color2);
		this.keybindButton.SetBaseColor(color2);
	}

	// Token: 0x06000AEB RID: 2795 RVA: 0x0006915B File Offset: 0x0006735B
	private void OnDisable()
	{
		this.UpdateColors(100000f);
	}

	// Token: 0x06000AEC RID: 2796 RVA: 0x00069168 File Offset: 0x00067368
	public override void SetToPlayerChoices(Player player, int index)
	{
		this.Select(player.Team);
	}

	// Token: 0x06000AED RID: 2797 RVA: 0x00069178 File Offset: 0x00067378
	public override void Select(int index)
	{
		if (index < 0)
		{
			index = this.selectedIndex;
		}
		this.timeSinceSelect = 0f;
		this.selectedIndex = index;
		this.text.text = LocalizedText.localizationTable.GetText("team", Settings.Get().Language);
		this.csb.playerInit.team = index;
	}

	// Token: 0x06000AEE RID: 2798 RVA: 0x000691D8 File Offset: 0x000673D8
	public override void UpdatePlayerInit(ref PlayerInit init, int index)
	{
		init.team = this.selectedIndex;
	}

	// Token: 0x06000AEF RID: 2799 RVA: 0x000691E8 File Offset: 0x000673E8
	public override void Move(bool moveRight)
	{
		int num = moveRight ? 1 : -1;
		int index = (this.selectedIndex + num + this.teams.teamColors.Length) % this.teams.teamColors.Length;
		this.Select(index);
		AudioManager.Get().Play("navigateMenu2");
		this.animateOnTeamSwap.Animate();
	}

	// Token: 0x06000AF0 RID: 2800 RVA: 0x00069243 File Offset: 0x00067443
	public override void Activate()
	{
		this.isSelected = true;
	}

	// Token: 0x06000AF1 RID: 2801 RVA: 0x0006924C File Offset: 0x0006744C
	public override void DeActivate()
	{
		this.isSelected = false;
	}

	// Token: 0x06000AF2 RID: 2802 RVA: 0x00069258 File Offset: 0x00067458
	private void Update()
	{
		if (!this.fillColorImages[0].color.Equals(this.teams.teamColors[this.selectedIndex].fill))
		{
			this.UpdateColors(Time.deltaTime);
		}
		if (!this.isSelected)
		{
			return;
		}
		Keyboard current = Keyboard.current;
		Gamepad currentGamePad = this.csb.currentGamePad;
		if ((this.csb.UseskeyboardMouse && (current.dKey.wasPressedThisFrame || current.rightArrowKey.wasPressedThisFrame)) || (currentGamePad != null && (currentGamePad.leftStick.right.wasPressedThisFrame || currentGamePad.dpad.right.wasPressedThisFrame)))
		{
			this.Move(true);
			return;
		}
		if ((this.csb.UseskeyboardMouse && (current.aKey.wasPressedThisFrame || current.leftArrowKey.wasPressedThisFrame)) || (currentGamePad != null && (currentGamePad.leftStick.left.wasPressedThisFrame || currentGamePad.dpad.left.wasPressedThisFrame)))
		{
			this.Move(false);
		}
	}

	// Token: 0x04000D9C RID: 3484
	public CharacterSelectBox csb;

	// Token: 0x04000D9D RID: 3485
	public TeamColors teams;

	// Token: 0x04000D9E RID: 3486
	public Image[] saturatedColorImages;

	// Token: 0x04000D9F RID: 3487
	public Image[] fillColorImages;

	// Token: 0x04000DA0 RID: 3488
	public Image[] borderColorImages;

	// Token: 0x04000DA1 RID: 3489
	public Button[] borderColorButtons;

	// Token: 0x04000DA2 RID: 3490
	public TextMeshProUGUI[] textsToColor;

	// Token: 0x04000DA3 RID: 3491
	public ReadyButton readyButton;

	// Token: 0x04000DA4 RID: 3492
	public KeyBindButton keybindButton;

	// Token: 0x04000DA5 RID: 3493
	public int selectedIndex;

	// Token: 0x04000DA6 RID: 3494
	public float fadeDuration = 1f;

	// Token: 0x04000DA7 RID: 3495
	private float timeSinceSelect = 10000f;

	// Token: 0x04000DA8 RID: 3496
	private AnimateTransformUI animateOnTeamSwap;

	// Token: 0x04000DA9 RID: 3497
	private bool isSelected = true;
}
