using System;
using TMPro;
using UnityEngine;

// Token: 0x02000161 RID: 353
[CreateAssetMenu(fileName = "LocalizationTable", menuName = "Dynaslimes/Localization", order = 1)]
public class LocalizationTable : ScriptableObject
{
	// Token: 0x06000C26 RID: 3110 RVA: 0x0006F288 File Offset: 0x0006D488
	public TMP_FontAsset GetFont(Language lang, bool useFontWithStroke)
	{
		if (useFontWithStroke)
		{
			switch (lang)
			{
			case Language.EN:
				return this.enFontAsset_stroke;
			case Language.DE:
				return this.enFontAsset_stroke;
			case Language.ES:
				return this.enFontAsset_stroke;
			case Language.FR:
				return this.enFontAsset_stroke;
			case Language.IT:
				return this.enFontAsset_stroke;
			case Language.JP:
				return this.jpFontAsset_stroke;
			case Language.KO:
				return this.chinese_koreanAsset_stroke;
			case Language.PL:
				return this.plFontAsset_stroke;
			case Language.PTBR:
				return this.plFontAsset_stroke;
			case Language.RU:
				return this.russian_Asset_stroke;
			case Language.SE:
				return this.enFontAsset_stroke;
			case Language.TR:
				return this.plFontAsset_stroke;
			case Language.ZHCN:
				return this.chinese_koreanAsset_stroke;
			case Language.ZHTW:
				return this.chinese_koreanAsset_stroke;
			default:
				return this.enFontAsset_stroke;
			}
		}
		else
		{
			switch (lang)
			{
			case Language.EN:
				return this.enFontAsset;
			case Language.DE:
				return this.enFontAsset;
			case Language.ES:
				return this.enFontAsset;
			case Language.FR:
				return this.enFontAsset;
			case Language.IT:
				return this.enFontAsset;
			case Language.JP:
				return this.jpFontAsset;
			case Language.KO:
				return this.chinese_koreanAsset;
			case Language.PL:
				return this.plFontAsset;
			case Language.PTBR:
				return this.plFontAsset;
			case Language.RU:
				return this.russian_Asset;
			case Language.SE:
				return this.enFontAsset;
			case Language.TR:
				return this.plFontAsset;
			case Language.ZHCN:
				return this.chinese_koreanAsset;
			case Language.ZHTW:
				return this.chinese_koreanAsset;
			default:
				return this.enFontAsset;
			}
		}
	}

	// Token: 0x06000C27 RID: 3111 RVA: 0x0006F3EC File Offset: 0x0006D5EC
	public string GetText(string enText, Language lang)
	{
		switch (lang)
		{
		case Language.EN:
			return enText;
		case Language.DE:
			return this.getText(enText, this.de);
		case Language.ES:
			return this.getText(enText, this.es);
		case Language.FR:
			return this.getText(enText, this.fr);
		case Language.IT:
			return this.getText(enText, this.it);
		case Language.JP:
			return this.getText(enText, this.jp);
		case Language.KO:
			return this.getText(enText, this.ko);
		case Language.PL:
			return this.getText(enText, this.pl);
		case Language.PTBR:
			return this.getText(enText, this.ptbr);
		case Language.RU:
			return this.getText(enText, this.ru);
		case Language.SE:
			return this.getText(enText, this.se);
		case Language.TR:
			return this.getText(enText, this.tr);
		case Language.ZHCN:
			return this.getText(enText, this.zhcn);
		case Language.ZHTW:
			return this.getText(enText, this.zhtw);
		default:
			return enText;
		}
	}

	// Token: 0x06000C28 RID: 3112 RVA: 0x0006F4F8 File Offset: 0x0006D6F8
	private string getText(string enText, string[] languageArray)
	{
		for (int i = 0; i < languageArray.Length; i++)
		{
			if (enText.Equals(this.en[i]))
			{
				return languageArray[i];
			}
		}
		Debug.LogWarning("no translation found for text: " + enText);
		return enText;
	}

	// Token: 0x04000E8C RID: 3724
	public string[] en;

	// Token: 0x04000E8D RID: 3725
	public string[] jp;

	// Token: 0x04000E8E RID: 3726
	public string[] ko;

	// Token: 0x04000E8F RID: 3727
	public string[] fr;

	// Token: 0x04000E90 RID: 3728
	public string[] it;

	// Token: 0x04000E91 RID: 3729
	public string[] de;

	// Token: 0x04000E92 RID: 3730
	public string[] es;

	// Token: 0x04000E93 RID: 3731
	public string[] ptbr;

	// Token: 0x04000E94 RID: 3732
	public string[] ru;

	// Token: 0x04000E95 RID: 3733
	public string[] tr;

	// Token: 0x04000E96 RID: 3734
	public string[] se;

	// Token: 0x04000E97 RID: 3735
	public string[] zhcn;

	// Token: 0x04000E98 RID: 3736
	public string[] zhtw;

	// Token: 0x04000E99 RID: 3737
	public string[] pl;

	// Token: 0x04000E9A RID: 3738
	public TMP_FontAsset jpFontAsset;

	// Token: 0x04000E9B RID: 3739
	public TMP_FontAsset jpFontAsset_stroke;

	// Token: 0x04000E9C RID: 3740
	public TMP_FontAsset enFontAsset;

	// Token: 0x04000E9D RID: 3741
	public TMP_FontAsset enFontAsset_stroke;

	// Token: 0x04000E9E RID: 3742
	public TMP_FontAsset plFontAsset;

	// Token: 0x04000E9F RID: 3743
	public TMP_FontAsset plFontAsset_stroke;

	// Token: 0x04000EA0 RID: 3744
	public TMP_FontAsset chinese_koreanAsset;

	// Token: 0x04000EA1 RID: 3745
	public TMP_FontAsset chinese_koreanAsset_stroke;

	// Token: 0x04000EA2 RID: 3746
	public TMP_FontAsset russian_Asset;

	// Token: 0x04000EA3 RID: 3747
	public TMP_FontAsset russian_Asset_stroke;
}
