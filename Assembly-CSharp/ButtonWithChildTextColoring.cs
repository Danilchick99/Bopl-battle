using System;
using TMPro;
using UnityEngine;

// Token: 0x020000FC RID: 252
public class ButtonWithChildTextColoring : MonoBehaviour
{
	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x06000920 RID: 2336 RVA: 0x0005B716 File Offset: 0x00059916
	// (set) Token: 0x06000921 RID: 2337 RVA: 0x0005B71E File Offset: 0x0005991E
	public SelectionState currentSelectionState { get; set; }

	// Token: 0x170000CA RID: 202
	// (get) Token: 0x06000922 RID: 2338 RVA: 0x0005B727 File Offset: 0x00059927
	// (set) Token: 0x06000923 RID: 2339 RVA: 0x0005B72F File Offset: 0x0005992F
	public bool interactable { get; set; }

	// Token: 0x06000924 RID: 2340 RVA: 0x0005B738 File Offset: 0x00059938
	private void Start()
	{
		this.text = base.GetComponentInChildren<TextMeshProUGUI>();
		this.interactable = true;
		this.text.color = this.normalColor;
	}

	// Token: 0x06000925 RID: 2341 RVA: 0x0005B760 File Offset: 0x00059960
	private void Update()
	{
		if (!this.interactable)
		{
			this.text.color = this.DisabledColor;
			return;
		}
		Color color;
		switch (this.currentSelectionState)
		{
		case SelectionState.Highlighted:
			color = this.highlightedColor;
			break;
		case SelectionState.Normal:
			color = this.normalColor;
			break;
		case SelectionState.Pressed:
			color = this.PressedColor;
			break;
		case SelectionState.Disabled:
			color = this.DisabledColor;
			break;
		default:
			color = this.DefaultColor;
			break;
		}
		this.text.color = color;
	}

	// Token: 0x04000B67 RID: 2919
	private TextMeshProUGUI text;

	// Token: 0x04000B69 RID: 2921
	public Color normalColor;

	// Token: 0x04000B6A RID: 2922
	public Color highlightedColor;

	// Token: 0x04000B6B RID: 2923
	public Color PressedColor;

	// Token: 0x04000B6C RID: 2924
	public Color DisabledColor;

	// Token: 0x04000B6D RID: 2925
	public Color DefaultColor;
}
