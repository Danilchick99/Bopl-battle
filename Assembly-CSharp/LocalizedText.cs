using System;
using TMPro;
using UnityEngine;

// Token: 0x02000116 RID: 278
public class LocalizedText : MonoBehaviour
{
	// Token: 0x060009EF RID: 2543 RVA: 0x000615F8 File Offset: 0x0005F7F8
	private void Awake()
	{
		this.textToLocalize = base.GetComponent<TextMeshProUGUI>();
		this.textToLocalize2 = base.GetComponent<TextMesh>();
		if (this.textToLocalize)
		{
			this.enText = this.textToLocalize.text.ToLower();
		}
		if (this.textToLocalize2)
		{
			this.enText = this.textToLocalize2.text.ToLower();
		}
	}

	// Token: 0x060009F0 RID: 2544 RVA: 0x00061664 File Offset: 0x0005F864
	public void UpdateText()
	{
		TMP_FontAsset font = LocalizedText.localizationTable.GetFont(Settings.Get().Language, this.useFontWithStroke);
		this.currentLanguage = Settings.Get().Language;
		if (this.textToLocalize != null && !this.useFontWithStroke && (this.currentLanguage == Language.ZHCN || this.currentLanguage == Language.ZHTW || this.currentLanguage == Language.JP))
		{
			this.textToLocalize.fontStyle = FontStyles.Normal;
		}
		else if (this.textToLocalize != null)
		{
			this.textToLocalize.fontStyle = FontStyles.Bold;
		}
		if (this.textToLocalize != null)
		{
			this.textToLocalize.text = LocalizedText.localizationTable.GetText(this.enText, Settings.Get().Language);
		}
		else
		{
			this.textToLocalize2.text = LocalizedText.localizationTable.GetText(this.enText, Settings.Get().Language);
		}
		if (!this.ignoreFontChange && this.textToLocalize != null && this.textToLocalize.font != font)
		{
			this.textToLocalize.font = font;
		}
	}

	// Token: 0x060009F1 RID: 2545 RVA: 0x00061786 File Offset: 0x0005F986
	private void Start()
	{
		this.UpdateText();
	}

	// Token: 0x060009F2 RID: 2546 RVA: 0x0006178E File Offset: 0x0005F98E
	private void Update()
	{
		if (this.currentLanguage != Settings.Get().Language)
		{
			this.UpdateText();
		}
	}

	// Token: 0x04000C6A RID: 3178
	private string enText;

	// Token: 0x04000C6B RID: 3179
	private Language currentLanguage;

	// Token: 0x04000C6C RID: 3180
	private TextMeshProUGUI textToLocalize;

	// Token: 0x04000C6D RID: 3181
	private TextMesh textToLocalize2;

	// Token: 0x04000C6E RID: 3182
	public static LocalizationTable localizationTable;

	// Token: 0x04000C6F RID: 3183
	public bool useFontWithStroke;

	// Token: 0x04000C70 RID: 3184
	public bool ignoreFontChange;
}
