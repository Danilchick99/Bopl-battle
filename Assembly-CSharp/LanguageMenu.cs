using System;
using UnityEngine;

// Token: 0x02000114 RID: 276
public class LanguageMenu : MonoBehaviour
{
	// Token: 0x060009E9 RID: 2537 RVA: 0x00061583 File Offset: 0x0005F783
	public void SetLanguage(int language)
	{
		PlayerPrefs.SetInt("Language", language);
		this.settings.Language = (Language)language;
		this.localizationText.UpdateText();
		this.MainMenu.EnableAll();
		this.languageMenu.DisableAll();
	}

	// Token: 0x04000C65 RID: 3173
	public Settings settings;

	// Token: 0x04000C66 RID: 3174
	public MainMenu MainMenu;

	// Token: 0x04000C67 RID: 3175
	public MainMenu languageMenu;

	// Token: 0x04000C68 RID: 3176
	public LocalizedText localizationText;
}
