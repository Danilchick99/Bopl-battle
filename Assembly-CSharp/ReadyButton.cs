using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Token: 0x02000121 RID: 289
public class ReadyButton : SelectableMonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerClickHandler, IPointerExitHandler
{
	// Token: 0x06000A3C RID: 2620 RVA: 0x00063780 File Offset: 0x00061980
	private void Awake()
	{
		this.baseScale = base.transform.localScale.x;
		this.baseColor = this.buttonImage.color;
		this.targetColor = this.baseColor;
		this.text.font = LocalizedText.localizationTable.GetFont(Settings.Get().Language, false);
	}

	// Token: 0x06000A3D RID: 2621 RVA: 0x000637E0 File Offset: 0x000619E0
	public void SetBaseColor(Color color)
	{
		this.baseColor = color;
		this.targetColor = color;
	}

	// Token: 0x06000A3E RID: 2622 RVA: 0x000637F0 File Offset: 0x000619F0
	private void Update()
	{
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
		if ((this.charSelectBox.UseskeyboardMouse && current.enterKey.wasPressedThisFrame && this.isSelected) || (currentGamePad != null && (currentGamePad.startButton.wasPressedThisFrame || (currentGamePad.aButton.wasPressedThisFrame && this.isSelected))))
		{
			this.OnClick();
		}
	}

	// Token: 0x06000A3F RID: 2623 RVA: 0x00063961 File Offset: 0x00061B61
	public override void Activate()
	{
		this.Select(0);
	}

	// Token: 0x06000A40 RID: 2624 RVA: 0x0006396A File Offset: 0x00061B6A
	public override void DeActivate()
	{
		this.DeSelect();
	}

	// Token: 0x06000A41 RID: 2625 RVA: 0x00063972 File Offset: 0x00061B72
	private void DeSelect()
	{
		this.timeSinceInteracted = 0f;
		this.isSelected = false;
		this.targetColor = this.baseColor;
		this.FakeArrows.SetActive(false);
	}

	// Token: 0x06000A42 RID: 2626 RVA: 0x000639A0 File Offset: 0x00061BA0
	public override void Select(int index)
	{
		this.timeSinceInteracted = 0f;
		this.isSelected = true;
		this.text.text = LocalizedText.localizationTable.GetText("ready!", Settings.Get().Language);
		this.targetColor = this.baseColor + this.hoverColorAddition;
		this.FakeArrows.SetActive(true);
	}

	// Token: 0x06000A43 RID: 2627 RVA: 0x00063A06 File Offset: 0x00061C06
	private void OnClick()
	{
		this.timeSinceInteracted = 0f;
		this.targetColor = this.baseColor + this.clickColorAddition;
		this.charSelectBox.OnEnterReady();
		AudioManager.Get().Play("accept");
	}

	// Token: 0x06000A44 RID: 2628 RVA: 0x00063A44 File Offset: 0x00061C44
	public void OnPointerClick(PointerEventData eventData)
	{
		if (this.charSelectBox.menuState == CharSelectMenu.select && this.charSelectBox.UseskeyboardMouse)
		{
			this.OnClick();
		}
	}

	// Token: 0x06000A45 RID: 2629 RVA: 0x00063A67 File Offset: 0x00061C67
	public void OnPointerEnter(PointerEventData eventData)
	{
		if (this.charSelectBox.menuState == CharSelectMenu.select && this.charSelectBox.UseskeyboardMouse)
		{
			this.charSelectBox.SetSelected(6);
		}
	}

	// Token: 0x06000A46 RID: 2630 RVA: 0x00063A90 File Offset: 0x00061C90
	public void OnPointerExit(PointerEventData eventData)
	{
		if (this.charSelectBox.menuState == CharSelectMenu.select && this.charSelectBox.UseskeyboardMouse)
		{
			this.DeSelect();
		}
	}

	// Token: 0x04000CC9 RID: 3273
	public CharacterSelectBox charSelectBox;

	// Token: 0x04000CCA RID: 3274
	public Image buttonImage;

	// Token: 0x04000CCB RID: 3275
	public Color hoverColorAddition;

	// Token: 0x04000CCC RID: 3276
	public Color clickColorAddition;

	// Token: 0x04000CCD RID: 3277
	private Color baseColor;

	// Token: 0x04000CCE RID: 3278
	public GameObject FakeArrows;

	// Token: 0x04000CCF RID: 3279
	public AnimationCurve HoverScaleAnim;

	// Token: 0x04000CD0 RID: 3280
	private float baseScale;

	// Token: 0x04000CD1 RID: 3281
	public float fadeTime = 0.1f;

	// Token: 0x04000CD2 RID: 3282
	private float timeSinceInteracted = 10000f;

	// Token: 0x04000CD3 RID: 3283
	private Color targetColor;

	// Token: 0x04000CD4 RID: 3284
	private bool isSelected;
}
