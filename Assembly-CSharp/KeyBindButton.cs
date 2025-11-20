using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Utilities;
using UnityEngine.UI;

// Token: 0x02000113 RID: 275
public class KeyBindButton : SelectableMonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerClickHandler, IPointerExitHandler
{
	// Token: 0x060009D6 RID: 2518 RVA: 0x0006085C File Offset: 0x0005EA5C
	public void Init()
	{
	}

	// Token: 0x060009D7 RID: 2519 RVA: 0x00060860 File Offset: 0x0005EA60
	private void Awake()
	{
		this.text.font = LocalizedText.localizationTable.GetFont(Settings.Get().Language, false);
		this.RebindKeyText.font = LocalizedText.localizationTable.GetFont(Settings.Get().Language, false);
		this.bindListParentTopOriginalPos = this.bindListParentTop.anchoredPosition;
		this.animateOnButtonBinded = base.GetComponent<AnimateTransformUI>();
		this.mouseOnlyTextAnimate = this.mouseOnlyText.GetComponent<AnimateTransformUI>();
		this.animateOnButtonWasAlreadyBinded = new AnimateTransformUI[this.bindingListChoices.Length];
		for (int i = 0; i < this.bindingListChoices.Length; i++)
		{
			this.animateOnButtonWasAlreadyBinded[i] = this.bindingListChoices[i].GetComponent<AnimateTransformUI>();
		}
		this.baseScale = base.transform.localScale.x;
		this.baseColor = this.buttonImage.color;
		this.targetColor = this.baseColor;
		this.keyListGamepad_spaced = new string[this.KeyListGamePad.Length];
		this.KeyListKeyboardMouse_spaced = new string[this.KeyListKeyboardMouse.Length];
		for (int j = 0; j < this.KeyListGamePad.Length; j++)
		{
			this.keyListGamepad_spaced[j] = LocalizedText.localizationTable.GetText(this.KeyListGamePad[j], Settings.Get().Language).Replace(' ', '\n').Replace('_', ' ');
		}
		for (int k = 0; k < this.KeyListKeyboardMouse.Length; k++)
		{
			this.KeyListKeyboardMouse_spaced[k] = LocalizedText.localizationTable.GetText(this.KeyListKeyboardMouse[k], Settings.Get().Language).Replace(' ', '\n').Replace('_', ' ');
		}
		this.newBinding_gamepad = new InputControl[this.KeyListGamePad.Length];
		this.newBinding_keyboardMouse = new InputControl[this.KeyListKeyboardMouse.Length];
	}

	// Token: 0x060009D8 RID: 2520 RVA: 0x00060A27 File Offset: 0x0005EC27
	public override void SetToPlayerChoices(Player player, int index)
	{
		if (player.UsesKeyboardAndMouse && player.CustomKeyBinding != null)
		{
			this.newBinding_keyboardMouse = player.CustomKeyBinding;
		}
		else if (player.CustomKeyBinding != null)
		{
			this.newBinding_gamepad = player.CustomKeyBinding;
		}
		this.UpdateKeybind();
	}

	// Token: 0x060009D9 RID: 2521 RVA: 0x00060A61 File Offset: 0x0005EC61
	private void UpdateKeybind()
	{
		if (this.charSelectBox.UseskeyboardMouse)
		{
			this.charSelectBox.playerInit.keybindOverride = this.newBinding_keyboardMouse;
			return;
		}
		this.charSelectBox.playerInit.keybindOverride = this.newBinding_gamepad;
	}

	// Token: 0x060009DA RID: 2522 RVA: 0x00060A9D File Offset: 0x0005EC9D
	public void SetBaseColor(Color color)
	{
		this.baseColor = color;
		this.targetColor = color;
	}

	// Token: 0x060009DB RID: 2523 RVA: 0x00060AB0 File Offset: 0x0005ECB0
	private int IsControlAlreadyBinded(InputControl control, InputControl[] occupied)
	{
		for (int i = 0; i < occupied.Length; i++)
		{
			if (occupied[i] == control)
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x060009DC RID: 2524 RVA: 0x00060AD4 File Offset: 0x0005ECD4
	private void LateUpdate()
	{
		if (this.leaveKeyRebind)
		{
			this.FinishRebindingKeys();
			this.leaveKeyRebind = false;
			return;
		}
		if (this.rebindingKeys)
		{
			if (this.charSelectBox.UseskeyboardMouse)
			{
				if (Keyboard.current.escapeKey.wasPressedThisFrame)
				{
					this.leaveKeyRebind = true;
					AudioManager.Get().Play("decline2");
					return;
				}
				foreach (KeyControl keyControl in Keyboard.current.allKeys)
				{
					if (keyControl.wasPressedThisFrame)
					{
						bool flag = this.MouseOnlyKeyList[this.rebindKeyIndex];
						int num = this.IsControlAlreadyBinded(keyControl, this.newBinding_keyboardMouse);
						if (num >= 0)
						{
							AudioManager.Get().Play("smallError");
							this.animateOnButtonWasAlreadyBinded[num].Animate();
						}
						else
						{
							this.newBinding_keyboardMouse[this.rebindKeyIndex] = keyControl;
							this.rebindKeyIndex++;
							if (this.rebindKeyIndex >= this.KeyListKeyboardMouse_spaced.Length)
							{
								this.leaveKeyRebind = true;
								this.UpdateKeybind();
								this.animateOnButtonBinded.Animate();
								AudioManager.Get().Play("accept2");
								return;
							}
							this.UpdateKeyText();
							AudioManager.Get().Play("navigateMenu");
							this.animateOnButtonBinded.Animate();
							return;
						}
					}
				}
				using (ReadOnlyArray<InputControl>.Enumerator enumerator2 = Mouse.current.allControls.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						InputControl inputControl = enumerator2.Current;
						if (!(inputControl.path == "/Mouse/press") && inputControl is ButtonControl && ((ButtonControl)inputControl).wasPressedThisFrame)
						{
							int num2 = this.IsControlAlreadyBinded(inputControl, this.newBinding_keyboardMouse);
							if (num2 >= 0)
							{
								this.animateOnButtonWasAlreadyBinded[num2].Animate();
								AudioManager.Get().Play("smallError");
							}
							else
							{
								this.newBinding_keyboardMouse[this.rebindKeyIndex] = inputControl;
								this.rebindKeyIndex++;
								if (this.rebindKeyIndex >= this.KeyListKeyboardMouse_spaced.Length)
								{
									this.leaveKeyRebind = true;
									this.UpdateKeybind();
									this.animateOnButtonBinded.Animate();
									AudioManager.Get().Play("accept2");
									return;
								}
								this.UpdateKeyText();
								this.animateOnButtonBinded.Animate();
								AudioManager.Get().Play("navigateMenu");
								return;
							}
						}
					}
					return;
				}
			}
			if (this.charSelectBox.currentGamePad.selectButton.wasPressedThisFrame)
			{
				this.leaveKeyRebind = true;
				AudioManager.Get().Play("decline2");
				return;
			}
			foreach (InputControl inputControl2 in this.charSelectBox.currentGamePad.allControls)
			{
				if (inputControl2 is ButtonControl && ((ButtonControl)inputControl2).wasPressedThisFrame && !(inputControl2.parent is StickControl) && inputControl2 != this.charSelectBox.currentGamePad.startButton && inputControl2 != this.charSelectBox.currentGamePad.selectButton && !(inputControl2.path == "/DualSenseGamepadHID/leftTriggerButton") && !(inputControl2.path == "/DualSenseGamepadHID/rightTriggerButton") && !inputControl2.path.Contains("/dpad"))
				{
					int num3 = this.IsControlAlreadyBinded(inputControl2, this.newBinding_gamepad);
					if (num3 >= 0)
					{
						this.animateOnButtonWasAlreadyBinded[num3].Animate();
						AudioManager.Get().Play("smallError");
					}
					else
					{
						this.newBinding_gamepad[this.rebindKeyIndex] = inputControl2;
						this.rebindKeyIndex++;
						if (this.rebindKeyIndex >= this.keyListGamepad_spaced.Length)
						{
							this.leaveKeyRebind = true;
							this.UpdateKeybind();
							this.animateOnButtonBinded.Animate();
							AudioManager.Get().Play("accept2");
							return;
						}
						this.UpdateKeyText();
						this.animateOnButtonBinded.Animate();
						AudioManager.Get().Play("navigateMenu");
						return;
					}
				}
			}
			return;
		}
		if (this.isSelected)
		{
			base.transform.localScale = this.baseScale * Vector2.one * this.HoverScaleAnim.Evaluate(this.timeSinceInteracted);
		}
		else
		{
			base.transform.localScale = this.baseScale * Vector2.one * this.HoverScaleAnim.Evaluate(this.HoverScaleAnim.keys[this.HoverScaleAnim.keys.Length - 1].time - this.timeSinceInteracted);
		}
		if (!this.buttonImage.color.Equals(this.targetColor))
		{
			this.buttonImage.color = Color.Lerp(this.buttonImage.color, this.targetColor, this.timeSinceInteracted / this.fadeTime);
		}
		this.timeSinceInteracted += Time.deltaTime;
		if (this.charSelectBox.menuState != CharSelectMenu.select)
		{
			return;
		}
		Keyboard current = Keyboard.current;
		Gamepad currentGamePad = this.charSelectBox.currentGamePad;
		if (current != null && this.charSelectBox.UseskeyboardMouse && current.enterKey.wasPressedThisFrame && this.isSelected)
		{
			this.OnClick();
			return;
		}
		if (currentGamePad != null && currentGamePad.aButton.wasPressedThisFrame && this.isSelected)
		{
			this.OnClick();
		}
	}

	// Token: 0x060009DD RID: 2525 RVA: 0x000610DC File Offset: 0x0005F2DC
	public override void Activate()
	{
		this.Select(0);
	}

	// Token: 0x060009DE RID: 2526 RVA: 0x000610E5 File Offset: 0x0005F2E5
	public override void DeActivate()
	{
		this.DeSelect();
	}

	// Token: 0x060009DF RID: 2527 RVA: 0x000610ED File Offset: 0x0005F2ED
	private void DeSelect()
	{
		this.timeSinceInteracted = 0f;
		this.isSelected = false;
		this.targetColor = this.baseColor;
		this.FakeArrows.SetActive(false);
	}

	// Token: 0x060009E0 RID: 2528 RVA: 0x0006111C File Offset: 0x0005F31C
	public override void Select(int index)
	{
		this.timeSinceInteracted = 0f;
		this.isSelected = true;
		this.text.text = LocalizedText.localizationTable.GetText("rebind keys", Settings.Get().Language);
		this.targetColor = this.baseColor + this.hoverColorAddition;
		this.FakeArrows.SetActive(true);
	}

	// Token: 0x060009E1 RID: 2529 RVA: 0x00061182 File Offset: 0x0005F382
	private void OnClick()
	{
		this.timeSinceInteracted = 0f;
		this.targetColor = this.baseColor + this.clickColorAddition;
		this.RebindAllKeys();
	}

	// Token: 0x060009E2 RID: 2530 RVA: 0x000611AC File Offset: 0x0005F3AC
	private void RebindAllKeys()
	{
		if (this.rebindingKeys)
		{
			return;
		}
		AudioManager.Get().Play("accept");
		if (this.newBinding_keyboardMouse != null)
		{
			Array.Clear(this.newBinding_keyboardMouse, 0, this.newBinding_keyboardMouse.Length);
		}
		if (this.newBinding_gamepad != null)
		{
			Array.Clear(this.newBinding_gamepad, 0, this.newBinding_gamepad.Length);
		}
		this.rebindingKeys = true;
		this.charSelectBox.SetInputsEnabled(false);
		this.RebindKeysCover.SetActive(true);
		this.rebindKeyIndex = 0;
		this.UpdateKeyText();
	}

	// Token: 0x060009E3 RID: 2531 RVA: 0x00061238 File Offset: 0x0005F438
	private void UpdateKeyText()
	{
		if (this.charSelectBox.UseskeyboardMouse)
		{
			this.mouseOnlyText.gameObject.SetActive(this.MouseOnlyKeyList[this.rebindKeyIndex]);
			this.RebindKeyText.text = this.KeyListKeyboardMouse_spaced[this.rebindKeyIndex];
			this.rebindImage.sprite = this.CircleIndicators_keyboard[this.rebindKeyIndex];
			this.rebindImage.rectTransform.localEulerAngles = new Vector3(0f, 0f, this.indicatorRotations_keyboard[this.rebindKeyIndex]);
			this.bindListParentTop.anchoredPosition = this.bindListParentTopOriginalPos;
			this.bindListParentBottom.gameObject.SetActive(true);
			this.bindingListHypens[0].gameObject.SetActive(true);
			this.bindingListHypens[1].gameObject.SetActive(true);
			for (int i = 0; i < this.bindingListChoices.Length; i++)
			{
				this.bindingListChoices[i].gameObject.SetActive(true);
				if (i < this.newBinding_keyboardMouse.Length && this.newBinding_keyboardMouse[i] != null)
				{
					this.bindingListChoices[i].text = this.newBinding_keyboardMouse[i].displayName;
				}
				else
				{
					this.bindingListChoices[i].text = "";
				}
			}
		}
		else
		{
			this.mouseOnlyText.gameObject.SetActive(false);
			this.RebindKeyText.text = this.keyListGamepad_spaced[this.rebindKeyIndex];
			this.rebindImage.sprite = this.CircleIndicators_gamePad[this.rebindKeyIndex];
			this.bindListParentTop.anchoredPosition = new Vector2(this.bindListParentTop.anchoredPosition.x, this.bindListParentTopOriginalPos.y);
			this.bindListParentBottom.gameObject.SetActive(false);
			for (int j = 0; j < this.bindingListChoices.Length; j++)
			{
				this.bindingListChoices[j].gameObject.SetActive(true);
				if (j < this.newBinding_gamepad.Length && this.newBinding_gamepad[j] != null)
				{
					this.bindingListChoices[j].text = this.newBinding_gamepad[j].displayName;
				}
				else
				{
					this.bindingListChoices[j].text = "";
				}
			}
		}
		this.rebindImage.enabled = (this.rebindImage.sprite != null);
	}

	// Token: 0x060009E4 RID: 2532 RVA: 0x00061488 File Offset: 0x0005F688
	private void FinishRebindingKeys()
	{
		for (int i = 0; i < this.animateOnButtonWasAlreadyBinded.Length; i++)
		{
			this.animateOnButtonWasAlreadyBinded[i].SetToFinalState();
		}
		this.mouseOnlyTextAnimate.SetToFinalState();
		this.rebindingKeys = false;
		this.charSelectBox.SetInputsEnabled(true);
		this.RebindKeysCover.SetActive(false);
		this.rebindKeyIndex = 0;
	}

	// Token: 0x060009E5 RID: 2533 RVA: 0x000614E6 File Offset: 0x0005F6E6
	public void OnPointerClick(PointerEventData eventData)
	{
		if (this.charSelectBox.menuState == CharSelectMenu.select && !this.rebindingKeys && this.charSelectBox.UseskeyboardMouse)
		{
			this.OnClick();
		}
	}

	// Token: 0x060009E6 RID: 2534 RVA: 0x00061511 File Offset: 0x0005F711
	public void OnPointerEnter(PointerEventData eventData)
	{
		if (this.charSelectBox.menuState == CharSelectMenu.select && !this.rebindingKeys && this.charSelectBox.UseskeyboardMouse)
		{
			this.charSelectBox.SetSelected(0);
		}
	}

	// Token: 0x060009E7 RID: 2535 RVA: 0x00061542 File Offset: 0x0005F742
	public void OnPointerExit(PointerEventData eventData)
	{
		if (this.charSelectBox.menuState == CharSelectMenu.select && this.charSelectBox.UseskeyboardMouse)
		{
			this.DeSelect();
		}
	}

	// Token: 0x04000C39 RID: 3129
	public CharacterSelectBox charSelectBox;

	// Token: 0x04000C3A RID: 3130
	public Image buttonImage;

	// Token: 0x04000C3B RID: 3131
	public Color hoverColorAddition;

	// Token: 0x04000C3C RID: 3132
	public Color clickColorAddition;

	// Token: 0x04000C3D RID: 3133
	private Color baseColor;

	// Token: 0x04000C3E RID: 3134
	public GameObject FakeArrows;

	// Token: 0x04000C3F RID: 3135
	public AnimationCurve HoverScaleAnim;

	// Token: 0x04000C40 RID: 3136
	public GameObject RebindKeysCover;

	// Token: 0x04000C41 RID: 3137
	public TextMeshProUGUI RebindKeyText;

	// Token: 0x04000C42 RID: 3138
	public Image rebindImage;

	// Token: 0x04000C43 RID: 3139
	public string[] KeyListGamePad;

	// Token: 0x04000C44 RID: 3140
	public string[] KeyListKeyboardMouse;

	// Token: 0x04000C45 RID: 3141
	public bool[] MouseOnlyKeyList;

	// Token: 0x04000C46 RID: 3142
	public Sprite[] CircleIndicators_gamePad;

	// Token: 0x04000C47 RID: 3143
	public Sprite[] CircleIndicators_keyboard;

	// Token: 0x04000C48 RID: 3144
	public float[] indicatorRotations_keyboard;

	// Token: 0x04000C49 RID: 3145
	public TextMeshProUGUI mouseOnlyText;

	// Token: 0x04000C4A RID: 3146
	private AnimateTransformUI mouseOnlyTextAnimate;

	// Token: 0x04000C4B RID: 3147
	public RectTransform bindListParentTop;

	// Token: 0x04000C4C RID: 3148
	public RectTransform bindListParentBottom;

	// Token: 0x04000C4D RID: 3149
	public TextMeshProUGUI[] bindingListHypens;

	// Token: 0x04000C4E RID: 3150
	public TextMeshProUGUI[] bindingListLabels;

	// Token: 0x04000C4F RID: 3151
	public Image[] bindingListArrows;

	// Token: 0x04000C50 RID: 3152
	public TextMeshProUGUI[] bindingListChoices;

	// Token: 0x04000C51 RID: 3153
	private Vector2 bindListParentTopOriginalPos;

	// Token: 0x04000C52 RID: 3154
	private const int bindListKeys = 4;

	// Token: 0x04000C53 RID: 3155
	private float baseScale;

	// Token: 0x04000C54 RID: 3156
	private string[] keyListGamepad_spaced;

	// Token: 0x04000C55 RID: 3157
	private string[] KeyListKeyboardMouse_spaced;

	// Token: 0x04000C56 RID: 3158
	private AnimateTransformUI animateOnButtonBinded;

	// Token: 0x04000C57 RID: 3159
	private AnimateTransformUI[] animateOnButtonWasAlreadyBinded;

	// Token: 0x04000C58 RID: 3160
	private bool leaveKeyRebind;

	// Token: 0x04000C59 RID: 3161
	private InputControl[] newBinding_gamepad;

	// Token: 0x04000C5A RID: 3162
	private InputControl[] newBinding_keyboardMouse;

	// Token: 0x04000C5B RID: 3163
	private const string onClickSound = "navigateMenu";

	// Token: 0x04000C5C RID: 3164
	private const string onDone = "accept2";

	// Token: 0x04000C5D RID: 3165
	private const string onCancel = "decline2";

	// Token: 0x04000C5E RID: 3166
	private const string onAlreadyUsed = "smallError";

	// Token: 0x04000C5F RID: 3167
	public float fadeTime = 0.1f;

	// Token: 0x04000C60 RID: 3168
	private float timeSinceInteracted = 10000f;

	// Token: 0x04000C61 RID: 3169
	private Color targetColor;

	// Token: 0x04000C62 RID: 3170
	private bool isSelected;

	// Token: 0x04000C63 RID: 3171
	private bool rebindingKeys;

	// Token: 0x04000C64 RID: 3172
	private int rebindKeyIndex;
}
