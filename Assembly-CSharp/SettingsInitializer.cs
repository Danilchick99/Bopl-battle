using System;
using UnityEngine;

// Token: 0x020000E0 RID: 224
public class SettingsInitializer : MonoBehaviour
{
	// Token: 0x06000834 RID: 2100 RVA: 0x00053BEC File Offset: 0x00051DEC
	private void Awake()
	{
		if (SettingsInitializer.hasBeenInitialized)
		{
			return;
		}
		this.settings.Init();
		this.settings.hideFlags = HideFlags.DontUnloadUnusedAsset;
		if (this.localizationTable != null)
		{
			this.localizationTable.hideFlags = HideFlags.None;
		}
		LocalizedText.localizationTable = this.localizationTable;
		SettingsInitializer.UpdateQualityLevelBasedOnResolution((float)Screen.currentResolution.height);
		SettingsInitializer.hasBeenInitialized = true;
		Host.PrepareReplaySaving();
	}

	// Token: 0x06000835 RID: 2101 RVA: 0x00053C5C File Offset: 0x00051E5C
	public static void UpdateQualityLevelBasedOnResolution(float screenHeight)
	{
		if (screenHeight >= 1550f)
		{
			QualitySettings.SetQualityLevel(2);
			return;
		}
		if (screenHeight >= 1000f)
		{
			QualitySettings.SetQualityLevel(1);
			return;
		}
		QualitySettings.SetQualityLevel(0);
	}

	// Token: 0x04000A59 RID: 2649
	public Settings settings;

	// Token: 0x04000A5A RID: 2650
	public LocalizationTable localizationTable;

	// Token: 0x04000A5B RID: 2651
	private static bool hasBeenInitialized;
}
