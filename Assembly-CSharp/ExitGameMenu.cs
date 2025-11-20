using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Token: 0x0200010E RID: 270
public class ExitGameMenu : MonoBehaviour
{
	// Token: 0x060009AF RID: 2479 RVA: 0x0005FC5C File Offset: 0x0005DE5C
	private void Awake()
	{
		this.canvas.SetActive(false);
		this.isOpen = false;
		this.yesColor = this.vImage.color;
		this.noColor = this.xImage.color;
	}

	// Token: 0x060009B0 RID: 2480 RVA: 0x0005FC93 File Offset: 0x0005DE93
	private void Open(Player player)
	{
		this.isOpen = true;
		this.controllingPlayer = player;
		this.canvas.SetActive(true);
		player.ignoreAllInputs = true;
		AudioManager.Get().Play("return");
	}

	// Token: 0x060009B1 RID: 2481 RVA: 0x0005FCC5 File Offset: 0x0005DEC5
	public void Close()
	{
		this.isOpen = false;
		this.controllingPlayer.ignoreAllInputs = false;
		this.controllingPlayer = null;
		this.canvas.SetActive(false);
		AudioManager.Get().Play("return");
	}

	// Token: 0x060009B2 RID: 2482 RVA: 0x0005FCFC File Offset: 0x0005DEFC
	public void HoverLeaveGame()
	{
		this.leaveGameSelected = true;
	}

	// Token: 0x060009B3 RID: 2483 RVA: 0x0005FD05 File Offset: 0x0005DF05
	public void HoverCancel()
	{
		this.leaveGameSelected = false;
	}

	// Token: 0x060009B4 RID: 2484 RVA: 0x0005FD0E File Offset: 0x0005DF0E
	public void LeaveGame()
	{
		GameSessionHandler.LeaveGame(false, true);
	}

	// Token: 0x060009B5 RID: 2485 RVA: 0x0005FD17 File Offset: 0x0005DF17
	private void clickSelectedButton()
	{
		if (this.leaveGameSelected)
		{
			this.LeaveGame();
			return;
		}
		this.Close();
	}

	// Token: 0x060009B6 RID: 2486 RVA: 0x0005FD30 File Offset: 0x0005DF30
	private void flipSelected()
	{
		AudioManager.Get().Play("navigateMenu");
		this.timeSinceFlip = 0f;
		if (this.leaveGameSelected)
		{
			this.leaveGameButton.localScale = new Vector3(1f, 1f, 1f);
		}
		else
		{
			this.exitButton.localScale = new Vector3(1f, 1f, 1f);
		}
		this.leaveGameSelected = !this.leaveGameSelected;
	}

	// Token: 0x060009B7 RID: 2487 RVA: 0x0005FDB0 File Offset: 0x0005DFB0
	private void UpdatePlayer(Player player)
	{
		int id = player.Id;
		if (player.UsesKeyboardAndMouse)
		{
			Keyboard current = Keyboard.current;
			if (current.enterKey.wasPressedThisFrame)
			{
				this.clickSelectedButton();
				return;
			}
			if (current.escapeKey.wasPressedThisFrame)
			{
				this.Close();
				return;
			}
			if (current.rightArrowKey.wasPressedThisFrame || current.leftArrowKey.wasPressedThisFrame || current.dKey.wasPressedThisFrame || current.aKey.wasPressedThisFrame)
			{
				this.flipSelected();
				return;
			}
		}
		else
		{
			Gamepad gamepad = (Gamepad)player.inputDevice;
			if (gamepad.IsUsable_())
			{
				if (gamepad.aButton.wasPressedThisFrame)
				{
					this.clickSelectedButton();
				}
				else if (gamepad.bButton.wasPressedThisFrame || gamepad.selectButton.wasPressedThisFrame)
				{
					this.Close();
				}
				if (gamepad.rightStick.ReadValue().x > (float)Constants.DEADZONE && !this.padClickedRight)
				{
					this.padClickedRight = true;
					this.padClickedLeft = false;
					this.flipSelected();
				}
				else if (gamepad.rightStick.ReadValue().x < -(float)Constants.DEADZONE && !this.padClickedLeft)
				{
					this.padClickedRight = false;
					this.padClickedLeft = true;
					this.flipSelected();
				}
				else if (Mathf.Abs(gamepad.rightStick.ReadValue().x) < (float)Constants.DEADZONE)
				{
					this.padClickedRight = false;
					this.padClickedLeft = false;
				}
				if (gamepad.leftStick.ReadValue().x > (float)Constants.DEADZONE && !this.padClickedRight2)
				{
					this.padClickedRight2 = true;
					this.padClickedLeft2 = false;
					this.flipSelected();
				}
				else if (gamepad.leftStick.ReadValue().x < -(float)Constants.DEADZONE && !this.padClickedLeft2)
				{
					this.padClickedRight2 = false;
					this.padClickedLeft2 = true;
					this.flipSelected();
				}
				else if (Mathf.Abs(gamepad.leftStick.ReadValue().x) < (float)Constants.DEADZONE)
				{
					this.padClickedRight2 = false;
					this.padClickedLeft2 = false;
				}
				if (gamepad.dpad.right.wasPressedThisFrame || gamepad.dpad.left.wasPressedThisFrame)
				{
					this.flipSelected();
					return;
				}
			}
			else
			{
				this.padClickedRight2 = false;
				this.padClickedLeft2 = false;
				this.padClickedRight = false;
				this.padClickedLeft = false;
			}
		}
	}

	// Token: 0x060009B8 RID: 2488 RVA: 0x0006001C File Offset: 0x0005E21C
	private void updateUnOpenend(Player player)
	{
		if (player.UsesKeyboardAndMouse)
		{
			if (Keyboard.current.escapeKey.wasPressedThisFrame)
			{
				this.Open(player);
				return;
			}
		}
		else
		{
			Gamepad gamepad = (Gamepad)player.inputDevice;
			if (gamepad.IsUsable_() && gamepad.startButton.wasPressedThisFrame)
			{
				this.Open(player);
			}
		}
	}

	// Token: 0x060009B9 RID: 2489 RVA: 0x00060074 File Offset: 0x0005E274
	private void Update()
	{
		this.timeSinceFlip += Time.deltaTime;
		if (GameSessionHandler.GameIsPaused)
		{
			if (this.isOpen)
			{
				this.Close();
			}
			return;
		}
		if (this.isOpen)
		{
			float num = this.scaleAnim.Evaluate(Time.timeSinceLevelLoad);
			if (this.leaveGameSelected)
			{
				this.leaveGameButton.localScale = new Vector3(num, num, 1f);
				this.vImage.color = this.yesSelectedColor;
				this.vCircleImage.color = this.yesSelectedColor;
				this.xImage.color = this.noColor;
				this.xCircleImage.color = this.noColor;
			}
			else
			{
				this.exitButton.localScale = new Vector3(num, num, 1f);
				this.vImage.color = this.yesColor;
				this.vCircleImage.color = this.yesColor;
				this.xImage.color = this.noSelectedColor;
				this.xCircleImage.color = this.noSelectedColor;
			}
		}
		if (GameLobby.isOnlineGame)
		{
			if (this.isOpen)
			{
				this.UpdatePlayer(this.controllingPlayer);
				return;
			}
			List<Player> list = PlayerHandler.Get().PlayerList();
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].IsLocalPlayer)
				{
					this.updateUnOpenend(list[i]);
				}
			}
			return;
		}
		else
		{
			if (this.isOpen)
			{
				this.UpdatePlayer(this.controllingPlayer);
				return;
			}
			List<Player> list2 = PlayerHandler.Get().PlayerList();
			for (int j = 0; j < list2.Count; j++)
			{
				this.updateUnOpenend(list2[j]);
				if (this.isOpen)
				{
					break;
				}
			}
			return;
		}
	}

	// Token: 0x04000C1C RID: 3100
	public GameObject canvas;

	// Token: 0x04000C1D RID: 3101
	public AnimationCurve scaleAnim;

	// Token: 0x04000C1E RID: 3102
	public RectTransform leaveGameButton;

	// Token: 0x04000C1F RID: 3103
	public RectTransform exitButton;

	// Token: 0x04000C20 RID: 3104
	public Color yesSelectedColor;

	// Token: 0x04000C21 RID: 3105
	public Color noSelectedColor;

	// Token: 0x04000C22 RID: 3106
	private Color yesColor;

	// Token: 0x04000C23 RID: 3107
	private Color noColor;

	// Token: 0x04000C24 RID: 3108
	[SerializeField]
	private Image vImage;

	// Token: 0x04000C25 RID: 3109
	[SerializeField]
	private Image vCircleImage;

	// Token: 0x04000C26 RID: 3110
	[SerializeField]
	private Image xImage;

	// Token: 0x04000C27 RID: 3111
	[SerializeField]
	private Image xCircleImage;

	// Token: 0x04000C28 RID: 3112
	private bool isOpen;

	// Token: 0x04000C29 RID: 3113
	private Player controllingPlayer;

	// Token: 0x04000C2A RID: 3114
	private bool leaveGameSelected;

	// Token: 0x04000C2B RID: 3115
	private bool padClickedLeft;

	// Token: 0x04000C2C RID: 3116
	private bool padClickedRight;

	// Token: 0x04000C2D RID: 3117
	private bool padClickedLeft2;

	// Token: 0x04000C2E RID: 3118
	private bool padClickedRight2;

	// Token: 0x04000C2F RID: 3119
	private float timeSinceFlip;
}
