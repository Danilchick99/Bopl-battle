using System;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Token: 0x02000126 RID: 294
public class SelectColor : SelectableMonoBehaviour
{
	// Token: 0x06000A5F RID: 2655 RVA: 0x00064816 File Offset: 0x00062A16
	private void Awake()
	{
		this.animateOnColorChange = base.GetComponent<AnimateTransformUI>();
		this.text.font = LocalizedText.localizationTable.GetFont(Settings.Get().Language, false);
		this.Select(-1);
	}

	// Token: 0x06000A60 RID: 2656 RVA: 0x0006484C File Offset: 0x00062A4C
	public override void Select(int index)
	{
		if (index < 0)
		{
			index = this.selectedIndex;
		}
		if (index != this.selectedIndex && !this.csb.UseskeyboardMouse)
		{
			bool isOnlineGame = GameLobby.isOnlineGame;
		}
		this.selectedIndex = index;
		this.text.text = LocalizedText.localizationTable.GetText("color", Settings.Get().Language);
		this.character.material = this.playerColors[index].uiMaterial;
		this.wobbleCharacter.material = this.playerColors[index].uiMaterial;
		this.readyCharacter.material = this.playerColors[index].uiMaterial;
	}

	// Token: 0x06000A61 RID: 2657 RVA: 0x00064900 File Offset: 0x00062B00
	public override void UpdatePlayerInit(ref PlayerInit init, int index)
	{
		if (GameLobby.isOnlineGame ? CharacterSelectHandler_online.IsColorTaken(this.playerColors[this.selectedIndex].colorIndex, false) : CharacterSelectHandler.IsColorTaken(this.playerColors[this.selectedIndex].colorIndex, this.csb))
		{
			this.Move(true);
		}
		init.color = this.playerColors[this.selectedIndex].colorIndex;
	}

	// Token: 0x06000A62 RID: 2658 RVA: 0x00064978 File Offset: 0x00062B78
	public override void SetToPlayerChoices(Player player, int index)
	{
		for (int i = 0; i < this.playerColors.Length; i++)
		{
			if (this.playerColors[i].playerMaterial == player.Color)
			{
				this.Select(i);
				return;
			}
		}
	}

	// Token: 0x06000A63 RID: 2659 RVA: 0x000649C4 File Offset: 0x00062BC4
	public override void Move(bool moveRight)
	{
		int num = moveRight ? 1 : -1;
		int num2 = (this.selectedIndex + num + this.playerColors.Length) % this.playerColors.Length;
		while (GameLobby.isOnlineGame ? CharacterSelectHandler_online.IsColorTaken(this.playerColors[num2].colorIndex, false) : CharacterSelectHandler.IsColorTaken(this.playerColors[num2].colorIndex, this.csb))
		{
			num2 = (num2 + num + this.playerColors.Length) % this.playerColors.Length;
		}
		this.animateOnColorChange.Animate();
		this.Select(num2);
		this.wobbleAnimation.PlayWobbleAnimation();
		AudioManager.Get().PlayRandomWithPrefix("transform", 0f);
	}

	// Token: 0x06000A64 RID: 2660 RVA: 0x00064A88 File Offset: 0x00062C88
	private void Update()
	{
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

	// Token: 0x04000CF1 RID: 3313
	public CharacterSelectBox csb;

	// Token: 0x04000CF2 RID: 3314
	public PlayerColors playerColors;

	// Token: 0x04000CF3 RID: 3315
	public Image character;

	// Token: 0x04000CF4 RID: 3316
	public Image wobbleCharacter;

	// Token: 0x04000CF5 RID: 3317
	public Image readyCharacter;

	// Token: 0x04000CF6 RID: 3318
	public int selectedIndex;

	// Token: 0x04000CF7 RID: 3319
	private AnimateTransformUI animateOnColorChange;

	// Token: 0x04000CF8 RID: 3320
	public WobbleAnimation wobbleAnimation;
}
