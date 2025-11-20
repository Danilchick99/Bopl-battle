using System;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000127 RID: 295
public class SelectionBorder : MonoBehaviour
{
	// Token: 0x06000A66 RID: 2662 RVA: 0x00064B5A File Offset: 0x00062D5A
	private void Awake()
	{
		this.Border = base.GetComponent<Image>();
		this.ParentMenuItem = base.GetComponentInParent<IMenuItem>();
	}

	// Token: 0x06000A67 RID: 2663 RVA: 0x00064B74 File Offset: 0x00062D74
	private void Update()
	{
		bool flag = !SteamManager.instance.dlc.HasDLC();
		Color color = (this.overrideColorIfDemo && flag) ? this.demoOnlyBorderColor : this.UnSelectedBorderColor;
		Color color2 = (this.overrideColorIfDemo && flag) ? this.demoOnlyBorderColor : this.SelectedBorderColor;
		Color color3 = (this.overrideColorIfDemo && flag) ? this.demoOnlyTextColor : this.UnselectedTextColor;
		Color color4 = (this.overrideColorIfDemo && flag) ? this.demoOnlyTextColor : this.SelectedTextColor;
		if (this.overrideAlphaIfNotOnSteam && !SteamClient.IsValid)
		{
			color3.a = 0.5f;
			color.a = 0.5f;
			color2.a = 0.5f;
			color4.a = 0.5f;
		}
		if (this.ParentMenuItem.InputActive)
		{
			if (this.Border != null)
			{
				this.Border.color = color2;
			}
			if (this.texts != null)
			{
				for (int i = 0; i < this.texts.Length; i++)
				{
					this.texts[i].color = color4;
				}
			}
			if (this.ButtonsWithTextColors != null)
			{
				for (int j = 0; j < this.ButtonsWithTextColors.Length; j++)
				{
					ColorBlock colors = this.ButtonsWithTextColors[j].colors;
					colors.normalColor = color2;
					this.ButtonsWithTextColors[j].colors = colors;
				}
				return;
			}
		}
		else
		{
			if (this.Border != null)
			{
				this.Border.color = color;
			}
			if (this.texts != null)
			{
				for (int k = 0; k < this.texts.Length; k++)
				{
					this.texts[k].color = color3;
				}
			}
			if (this.ButtonsWithTextColors != null)
			{
				for (int l = 0; l < this.ButtonsWithTextColors.Length; l++)
				{
					ColorBlock colors2 = this.ButtonsWithTextColors[l].colors;
					colors2.normalColor = color3;
					this.ButtonsWithTextColors[l].colors = colors2;
				}
			}
		}
	}

	// Token: 0x04000CF9 RID: 3321
	public Color SelectedBorderColor;

	// Token: 0x04000CFA RID: 3322
	public Color UnSelectedBorderColor;

	// Token: 0x04000CFB RID: 3323
	public Color SelectedTextColor;

	// Token: 0x04000CFC RID: 3324
	public Color UnselectedTextColor;

	// Token: 0x04000CFD RID: 3325
	private Image Border;

	// Token: 0x04000CFE RID: 3326
	public TextMeshProUGUI[] texts;

	// Token: 0x04000CFF RID: 3327
	public Button[] ButtonsWithTextColors;

	// Token: 0x04000D00 RID: 3328
	private IMenuItem ParentMenuItem;

	// Token: 0x04000D01 RID: 3329
	public bool overrideColorIfDemo;

	// Token: 0x04000D02 RID: 3330
	public bool overrideAlphaIfNotOnSteam;

	// Token: 0x04000D03 RID: 3331
	public Color demoOnlyBorderColor;

	// Token: 0x04000D04 RID: 3332
	public Color demoOnlyTextColor;
}
