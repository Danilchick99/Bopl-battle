using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Token: 0x02000106 RID: 262
public class CharSelectClickToJoin : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	// Token: 0x06000987 RID: 2439 RVA: 0x0005F385 File Offset: 0x0005D585
	private void Ready()
	{
		this.csb.OnEnterSelect();
		AudioManager.Get().Play("accept");
	}

	// Token: 0x06000988 RID: 2440 RVA: 0x0005F3A4 File Offset: 0x0005D5A4
	private int CurrentlyActiveIndex()
	{
		for (int i = 0; i < CharacterSelectBox.occupiedRectangles.Length; i++)
		{
			if (!CharacterSelectBox.occupiedRectangles[i])
			{
				return i;
			}
		}
		return 4;
	}

	// Token: 0x170000CB RID: 203
	// (get) Token: 0x06000989 RID: 2441 RVA: 0x0005F3CF File Offset: 0x0005D5CF
	private bool respondsToNonMouseInput
	{
		get
		{
			return this.CurrentlyActiveIndex() == this.csb.RectangleIndex;
		}
	}

	// Token: 0x0600098A RID: 2442 RVA: 0x0005F3E4 File Offset: 0x0005D5E4
	public void OnPointerClick(PointerEventData eventData)
	{
		if (!CharacterSelectBox.occupiedRectangles[this.csb.RectangleIndex] && !CharacterSelectBox.keyboardMouseIsOccupied)
		{
			this.csb.UseskeyboardMouse = true;
			CharacterSelectBox.keyboardMouseIsOccupied = true;
			this.Ready();
		}
	}

	// Token: 0x0600098B RID: 2443 RVA: 0x0005F418 File Offset: 0x0005D618
	public void LoadPlayerChoice(Player player)
	{
		if (player.UsesKeyboardAndMouse)
		{
			CharacterSelectBox.deviceIds[this.csb.RectangleIndex] = 0;
			this.csb.UseskeyboardMouse = true;
			CharacterSelectBox.keyboardMouseIsOccupied = true;
		}
		else
		{
			CharacterSelectBox.deviceIds[this.csb.RectangleIndex] = player.inputDevice.deviceId;
			this.csb.UseskeyboardMouse = false;
			this.csb.currentGamePad = (Gamepad)player.inputDevice;
		}
		this.Ready();
	}

	// Token: 0x0600098C RID: 2444 RVA: 0x0005F498 File Offset: 0x0005D698
	private void LateUpdate()
	{
		Keyboard current = Keyboard.current;
		for (int i = 0; i < CharacterSelectBox.deviceIds.Length; i++)
		{
			bool flag = true;
			foreach (Gamepad gamepad in Gamepad.all)
			{
				if (CharacterSelectBox.deviceIds[i] == gamepad.deviceId)
				{
					flag = false;
				}
			}
			if (flag && CharacterSelectBox.deviceIds[i] != 0)
			{
				CharacterSelectBox.deviceIds[i] = 0;
				CharacterSelectBox.occupiedRectangles[i] = false;
			}
		}
		foreach (Gamepad gamepad2 in Gamepad.all)
		{
			bool flag2 = false;
			for (int j = 0; j < CharacterSelectBox.deviceIds.Length; j++)
			{
				if (CharacterSelectBox.deviceIds[j] == gamepad2.deviceId)
				{
					flag2 = true;
				}
			}
			if (!flag2)
			{
				Gamepad gamepad3 = gamepad2;
				if (this.csb.menuState == CharSelectMenu.join && this.respondsToNonMouseInput)
				{
					if (!CharacterSelectBox.keyboardMouseIsOccupied && current.anyKey.wasPressedThisFrame && !current.escapeKey.wasPressedThisFrame)
					{
						CharacterSelectBox.deviceIds[this.csb.RectangleIndex] = 0;
						this.csb.UseskeyboardMouse = true;
						CharacterSelectBox.keyboardMouseIsOccupied = true;
						this.Ready();
						break;
					}
					if (gamepad3 != null && (gamepad3.startButton.wasPressedThisFrame || gamepad3.aButton.wasPressedThisFrame))
					{
						CharacterSelectBox.deviceIds[this.csb.RectangleIndex] = gamepad3.deviceId;
						this.csb.UseskeyboardMouse = false;
						this.csb.currentGamePad = gamepad3;
						this.Ready();
						break;
					}
				}
			}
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
		this.fillImage.color = Color.Lerp(this.baseColor, this.hoverColor, t);
		this.borderImage.color = Color.Lerp(this.borderBaseColor, this.borderHoverColor, t);
		this.textComponent.color = Color.Lerp(this.textBaseColor, this.textHoverColor, t);
	}

	// Token: 0x0600098D RID: 2445 RVA: 0x0005F71C File Offset: 0x0005D91C
	private void OnEnable()
	{
		this.isHovering = false;
		this.timeSinceHover = 0f;
	}

	// Token: 0x0600098E RID: 2446 RVA: 0x0005F730 File Offset: 0x0005D930
	public void OnPointerEnter(PointerEventData eventData)
	{
		if (CharacterSelectBox.keyboardMouseIsOccupied)
		{
			return;
		}
		this.timeSinceHover = Mathf.Max(this.timeSinceHover, 0f);
		this.isHovering = true;
	}

	// Token: 0x0600098F RID: 2447 RVA: 0x0005F757 File Offset: 0x0005D957
	public void OnPointerExit(PointerEventData eventData)
	{
		this.timeSinceHover = Mathf.Min(this.timeSinceHover, 1f / this.fadeSpeed);
		this.isHovering = false;
	}

	// Token: 0x04000C03 RID: 3075
	public CharacterSelectBox csb;

	// Token: 0x04000C04 RID: 3076
	public Color hoverColor;

	// Token: 0x04000C05 RID: 3077
	public Color baseColor;

	// Token: 0x04000C06 RID: 3078
	public Color borderHoverColor;

	// Token: 0x04000C07 RID: 3079
	public Color borderBaseColor;

	// Token: 0x04000C08 RID: 3080
	public Color textBaseColor;

	// Token: 0x04000C09 RID: 3081
	public Color textHoverColor;

	// Token: 0x04000C0A RID: 3082
	public float fadeSpeed = 10f;

	// Token: 0x04000C0B RID: 3083
	private bool isHovering;

	// Token: 0x04000C0C RID: 3084
	private float timeSinceHover;

	// Token: 0x04000C0D RID: 3085
	public Image borderImage;

	// Token: 0x04000C0E RID: 3086
	public Image fillImage;

	// Token: 0x04000C0F RID: 3087
	public TextMeshProUGUI textComponent;
}
