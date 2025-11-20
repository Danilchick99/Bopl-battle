using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Token: 0x02000119 RID: 281
public class MidGameAbilitySelect : MonoBehaviour
{
	// Token: 0x06000A04 RID: 2564 RVA: 0x00062004 File Offset: 0x00060204
	public void SetPlayer(int playerId)
	{
		this.YPos = 0;
		this.player = PlayerHandler.Get().GetPlayer(playerId);
		this.CircleImages = new Image[Settings.Get().NumberOfAbilities];
		this.rectTrans = base.GetComponent<RectTransform>();
		this.rectTrans.anchoredPosition = Vector2.zero;
		this.XPos = new int[Settings.Get().NumberOfAbilities];
		for (int i = 0; i < this.Circles.Length; i++)
		{
			if (i >= Settings.Get().NumberOfAbilities)
			{
				this.Circles[i].gameObject.SetActive(false);
				this.rectTrans.anchoredPosition += Vector2.down * this.circleDistance;
			}
			else
			{
				this.CircleImages[i] = this.Circles[i].transform.GetChild(0).GetComponent<Image>();
			}
		}
		this.localAbilityIcons = (SteamManager.instance.dlc.HasDLC() ? this.AbilityIcons : this.AbilityIcons_demo);
		for (int j = 0; j < this.CircleImages.Length; j++)
		{
			int index = j;
			if (this.XPos.Length == 3)
			{
				if (j == 2)
				{
					index = 1;
				}
				else if (j == 1)
				{
					index = 2;
				}
			}
			this.XPos[j] = this.localAbilityIcons.IndexOf(this.player.Abilities[index].name);
			if (this.XPos[j] < 0)
			{
				this.XPos[j] = 0;
			}
			this.CircleImages[j].sprite = this.localAbilityIcons.GetSprite(this.XPos[j]);
		}
		this.ArrowR.anchoredPosition = this.Circles[this.YPos].anchoredPosition;
		this.ArrowL.anchoredPosition = this.Circles[this.YPos].anchoredPosition;
	}

	// Token: 0x06000A05 RID: 2565 RVA: 0x000621D8 File Offset: 0x000603D8
	private void Awake()
	{
	}

	// Token: 0x06000A06 RID: 2566 RVA: 0x000621DA File Offset: 0x000603DA
	private void Start()
	{
		this.timeSinceAbilitySwap = 10000f;
		this.timeSinceLeftArrowClicked = 10000f;
		this.timeSinceRightArrowClicked = 10000f;
	}

	// Token: 0x06000A07 RID: 2567 RVA: 0x000621FD File Offset: 0x000603FD
	public float TotalYOffset()
	{
		return (float)(3 - Settings.Get().NumberOfAbilities) * this.circleDistance;
	}

	// Token: 0x06000A08 RID: 2568 RVA: 0x00062213 File Offset: 0x00060413
	public void HoverCircle(int index)
	{
		if (this.player.UsesKeyboardAndMouse)
		{
			AudioManager.Get().Play("navigateMenu");
			this.YPos = index;
		}
	}

	// Token: 0x06000A09 RID: 2569 RVA: 0x00062238 File Offset: 0x00060438
	public void ClickArrow(bool right)
	{
		if (this.player.UsesKeyboardAndMouse)
		{
			this.timeSinceAbilitySwap = 0f;
			if (right)
			{
				this.Right();
				return;
			}
			this.Left();
		}
	}

	// Token: 0x06000A0A RID: 2570 RVA: 0x00062262 File Offset: 0x00060462
	private void Down()
	{
		AudioManager.Get().Play("navigateMenu");
		this.YPos = (this.YPos + 1) % Settings.Get().NumberOfAbilities;
	}

	// Token: 0x06000A0B RID: 2571 RVA: 0x0006228C File Offset: 0x0006048C
	private void Up()
	{
		AudioManager.Get().Play("navigateMenu");
		this.YPos = (this.YPos - 1 + Settings.Get().NumberOfAbilities) % Settings.Get().NumberOfAbilities;
	}

	// Token: 0x06000A0C RID: 2572 RVA: 0x000622C4 File Offset: 0x000604C4
	private void Left()
	{
		AudioManager.Get().Play("navigateMenu");
		this.timeSinceLeftArrowClicked = 0f;
		this.XPos[this.YPos] = (this.XPos[this.YPos] + 1) % this.localAbilityIcons.sprites.Count;
		if (this.XPos[this.YPos] == 0)
		{
			this.XPos[this.YPos] = 1;
		}
		this.UpdatePlayerAbilityChoices();
	}

	// Token: 0x06000A0D RID: 2573 RVA: 0x0006233C File Offset: 0x0006053C
	private void UpdatePlayerAbilityChoices()
	{
		if (Settings.Get().NumberOfAbilities == 3)
		{
			int index = this.YPos;
			if (this.YPos == 2)
			{
				index = 1;
			}
			if (this.YPos == 1)
			{
				index = 2;
			}
			this.CircleImages[this.YPos].sprite = this.localAbilityIcons.GetSprite(this.XPos[this.YPos]);
			this.player.Abilities[index] = this.localAbilityIcons.sprites[this.XPos[this.YPos]].associatedGameObject;
			this.player.AbilityIcons[index] = this.localAbilityIcons.sprites[this.XPos[this.YPos]].sprite;
			return;
		}
		this.CircleImages[this.YPos].sprite = this.localAbilityIcons.GetSprite(this.XPos[this.YPos]);
		this.player.Abilities[this.YPos] = this.localAbilityIcons.sprites[this.XPos[this.YPos]].associatedGameObject;
		this.player.AbilityIcons[this.YPos] = this.localAbilityIcons.sprites[this.XPos[this.YPos]].sprite;
	}

	// Token: 0x06000A0E RID: 2574 RVA: 0x000624A4 File Offset: 0x000606A4
	private void Right()
	{
		AudioManager.Get().Play("navigateMenu");
		this.timeSinceRightArrowClicked = 0f;
		this.XPos[this.YPos] = (this.XPos[this.YPos] - 1 + this.localAbilityIcons.sprites.Count) % this.localAbilityIcons.sprites.Count;
		if (this.XPos[this.YPos] == 0)
		{
			this.XPos[this.YPos] = this.localAbilityIcons.sprites.Count - 1;
		}
		this.UpdatePlayerAbilityChoices();
	}

	// Token: 0x06000A0F RID: 2575 RVA: 0x0006253D File Offset: 0x0006073D
	private void OnEnable()
	{
		this.YPos = 0;
	}

	// Token: 0x06000A10 RID: 2576 RVA: 0x00062548 File Offset: 0x00060748
	private void Update()
	{
		float deltaTime = Time.deltaTime;
		float num = 100f / this.XScrollSpeed;
		for (int i = 0; i < this.Circles.Length; i++)
		{
			if (i == this.YPos)
			{
				this.Circles[i].localScale = Vector3.one * this.ScaleAnimation.Evaluate(this.timeSinceAbilitySwap / num);
				this.Circles[i].localEulerAngles = Vector3.forward * this.RotationAnimation.Evaluate(this.timeSinceAbilitySwap / num);
			}
			else
			{
				this.Circles[i].localScale = Vector3.one;
				this.Circles[i].localEulerAngles = Vector3.zero;
			}
		}
		this.UpdateArrowsPosition(num);
		this.timeSinceAbilitySwap += deltaTime;
		this.timeSinceLeftArrowClicked += deltaTime;
		this.timeSinceRightArrowClicked += deltaTime;
		bool flag;
		bool flag2;
		bool flag3;
		bool flag4;
		if (this.player.UsesKeyboardAndMouse)
		{
			Keyboard current = Keyboard.current;
			flag = (current.upArrowKey.wasPressedThisFrame || current.wKey.wasPressedThisFrame);
			flag2 = (current.downArrowKey.wasPressedThisFrame || current.sKey.wasPressedThisFrame);
			flag3 = (current.rightArrowKey.wasPressedThisFrame || current.dKey.wasPressedThisFrame);
			flag4 = (current.leftArrowKey.wasPressedThisFrame || current.aKey.wasPressedThisFrame);
			this.wasUp = false;
			this.wasDown = false;
			this.wasRight = false;
			this.wasLeft = false;
		}
		else
		{
			Gamepad gamepad = (Gamepad)this.player.inputDevice;
			Vector2 vector;
			Vector2 vector2;
			Vector2 vector3;
			if (gamepad.IsUsable_())
			{
				vector = gamepad.leftStick.ReadValue();
				vector2 = gamepad.rightStick.ReadValue();
				vector3 = gamepad.dpad.ReadValue();
			}
			else
			{
				vector = Vector2.zero;
				vector2 = Vector2.zero;
				vector3 = Vector2.zero;
			}
			flag = (vector.y > (float)Constants.DEADZONE + this.movementSensitivity.y);
			flag |= (vector2.y > (float)Constants.DEADZONE + this.movementSensitivity.y);
			flag |= (vector3.y > (float)Constants.DEADZONE + this.movementSensitivity.y);
			flag2 = (vector.y < -((float)Constants.DEADZONE + this.movementSensitivity.y));
			flag2 |= (vector2.y < -((float)Constants.DEADZONE + this.movementSensitivity.y));
			flag2 |= (vector3.y < -((float)Constants.DEADZONE + this.movementSensitivity.y));
			flag3 = (vector.x > (float)Constants.DEADZONE + this.movementSensitivity.x);
			flag3 |= (vector2.x > (float)Constants.DEADZONE + this.movementSensitivity.x);
			flag3 |= (vector3.x > (float)Constants.DEADZONE + this.movementSensitivity.x);
			flag4 = (vector.x < -((float)Constants.DEADZONE + this.movementSensitivity.x));
			flag4 |= (vector2.x < -((float)Constants.DEADZONE + this.movementSensitivity.x));
			flag4 |= (vector3.x < -((float)Constants.DEADZONE + this.movementSensitivity.x));
		}
		if (flag && !this.wasUp)
		{
			this.wasUp = true;
			this.Up();
			return;
		}
		if (this.wasUp && !flag)
		{
			this.wasUp = false;
			return;
		}
		if (flag2 && !this.wasDown)
		{
			this.wasDown = true;
			this.Down();
			return;
		}
		if (this.wasDown && !flag2)
		{
			this.wasDown = false;
			return;
		}
		if (flag3 && !this.wasRight)
		{
			this.wasRight = true;
			this.timeSinceAbilitySwap = 0f;
			this.Right();
		}
		else if ((this.wasRight && this.timeSinceAbilitySwap > num) || !flag3)
		{
			this.wasRight = false;
		}
		if (flag4 && !this.wasLeft)
		{
			this.wasLeft = true;
			this.timeSinceAbilitySwap = 0f;
			this.Left();
			return;
		}
		if ((this.wasLeft && this.timeSinceAbilitySwap > num) || !flag4)
		{
			this.wasLeft = false;
		}
	}

	// Token: 0x06000A11 RID: 2577 RVA: 0x000629E0 File Offset: 0x00060BE0
	public void SyncArrowPositionToCurrentYPos()
	{
		this.ArrowR.anchoredPosition = Vector2.up * this.Circles[this.YPos].anchoredPosition.y + Vector2.right * this.arrowXOffset;
		this.ArrowL.anchoredPosition = Vector2.up * this.Circles[this.YPos].anchoredPosition.y + Vector2.left * this.arrowXOffset;
	}

	// Token: 0x06000A12 RID: 2578 RVA: 0x00062A74 File Offset: 0x00060C74
	private void UpdateArrowsPosition(float animationTime)
	{
		this.SyncArrowPositionToCurrentYPos();
		this.ArrowR.anchoredPosition += Vector2.right * this.ArrowMovementX.Evaluate(this.timeSinceRightArrowClicked / animationTime);
		this.ArrowL.anchoredPosition += Vector2.left * this.ArrowMovementX.Evaluate(this.timeSinceLeftArrowClicked / animationTime);
	}

	// Token: 0x04000C81 RID: 3201
	public RectTransform ArrowR;

	// Token: 0x04000C82 RID: 3202
	public RectTransform ArrowL;

	// Token: 0x04000C83 RID: 3203
	public RectTransform[] Circles;

	// Token: 0x04000C84 RID: 3204
	public NamedSpriteList AbilityIcons;

	// Token: 0x04000C85 RID: 3205
	public NamedSpriteList AbilityIcons_demo;

	// Token: 0x04000C86 RID: 3206
	public Sprite lockedSprite;

	// Token: 0x04000C87 RID: 3207
	private NamedSpriteList localAbilityIcons;

	// Token: 0x04000C88 RID: 3208
	private Player player;

	// Token: 0x04000C89 RID: 3209
	[HideInInspector]
	public Image[] CircleImages;

	// Token: 0x04000C8A RID: 3210
	public Image[] ArrowImages;

	// Token: 0x04000C8B RID: 3211
	private RectTransform rectTrans;

	// Token: 0x04000C8C RID: 3212
	private int[] XPos;

	// Token: 0x04000C8D RID: 3213
	private int YPos;

	// Token: 0x04000C8E RID: 3214
	[SerializeField]
	private float circleDistance = 71.7001f;

	// Token: 0x04000C8F RID: 3215
	[SerializeField]
	private AnimationCurve ScaleAnimation;

	// Token: 0x04000C90 RID: 3216
	[SerializeField]
	private AnimationCurve RotationAnimation;

	// Token: 0x04000C91 RID: 3217
	[SerializeField]
	public AnimationCurve ArrowMovementX;

	// Token: 0x04000C92 RID: 3218
	private bool wasUp;

	// Token: 0x04000C93 RID: 3219
	private bool wasDown;

	// Token: 0x04000C94 RID: 3220
	private bool wasRight;

	// Token: 0x04000C95 RID: 3221
	private bool wasLeft;

	// Token: 0x04000C96 RID: 3222
	private float timeSinceAbilitySwap;

	// Token: 0x04000C97 RID: 3223
	private float timeSinceLeftArrowClicked;

	// Token: 0x04000C98 RID: 3224
	private float timeSinceRightArrowClicked;

	// Token: 0x04000C99 RID: 3225
	[SerializeField]
	private float XScrollSpeed = 5f;

	// Token: 0x04000C9A RID: 3226
	[SerializeField]
	private Vector2 movementSensitivity = new Vector2(1f, 1f);

	// Token: 0x04000C9B RID: 3227
	[SerializeField]
	private float arrowXOffset = 50f;
}
