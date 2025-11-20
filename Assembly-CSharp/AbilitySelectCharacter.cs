using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000EF RID: 239
public class AbilitySelectCharacter : MonoBehaviour
{
	// Token: 0x060008D1 RID: 2257 RVA: 0x00059318 File Offset: 0x00057518
	public void Start()
	{
		if (Settings.Get().NumberOfAbilities < 1)
		{
			this.UnSelectedX.SetActive(false);
		}
		if (Settings.Get().NumberOfAbilities < 2)
		{
			this.UnSelectedY.SetActive(false);
		}
		if (Settings.Get().NumberOfAbilities < 3)
		{
			this.UnSelectedZ.SetActive(false);
		}
	}

	// Token: 0x060008D2 RID: 2258 RVA: 0x00059370 File Offset: 0x00057570
	public void SetAbility(AbilitySelectCharacter.AbilityIndicator CircleIndex, Sprite iconSprite)
	{
		Image image;
		GameObject gameObject;
		switch (CircleIndex)
		{
		case AbilitySelectCharacter.AbilityIndicator.X:
			if (Settings.Get().NumberOfAbilities < 1)
			{
				return;
			}
			image = this.IconX;
			gameObject = this.UnSelectedX;
			break;
		case AbilitySelectCharacter.AbilityIndicator.Y:
			if (Settings.Get().NumberOfAbilities < 2)
			{
				return;
			}
			image = this.IconY;
			gameObject = this.UnSelectedY;
			break;
		case AbilitySelectCharacter.AbilityIndicator.Z:
			if (Settings.Get().NumberOfAbilities < 3)
			{
				return;
			}
			image = this.IconZ;
			gameObject = this.UnSelectedZ;
			break;
		default:
			image = this.IconZ;
			gameObject = this.UnSelectedZ;
			break;
		}
		image.sprite = iconSprite;
		image.gameObject.SetActive(true);
		gameObject.SetActive(false);
	}

	// Token: 0x060008D3 RID: 2259 RVA: 0x00059414 File Offset: 0x00057614
	public void ResetAbility(AbilitySelectCharacter.AbilityIndicator CircleIndex)
	{
		Image image;
		GameObject gameObject;
		switch (CircleIndex)
		{
		case AbilitySelectCharacter.AbilityIndicator.X:
			if (Settings.Get().NumberOfAbilities < 1)
			{
				return;
			}
			image = this.IconX;
			gameObject = this.UnSelectedX;
			break;
		case AbilitySelectCharacter.AbilityIndicator.Y:
			if (Settings.Get().NumberOfAbilities < 2)
			{
				return;
			}
			image = this.IconY;
			gameObject = this.UnSelectedY;
			break;
		case AbilitySelectCharacter.AbilityIndicator.Z:
			if (Settings.Get().NumberOfAbilities < 3)
			{
				return;
			}
			image = this.IconZ;
			gameObject = this.UnSelectedZ;
			break;
		default:
			image = this.IconZ;
			gameObject = this.UnSelectedZ;
			break;
		}
		image.gameObject.SetActive(false);
		gameObject.SetActive(true);
	}

	// Token: 0x060008D4 RID: 2260 RVA: 0x000594B0 File Offset: 0x000576B0
	public void ResetAbilites()
	{
		if (Settings.Get().NumberOfAbilities >= 1)
		{
			this.IconX.gameObject.SetActive(false);
			this.UnSelectedX.SetActive(true);
		}
		if (Settings.Get().NumberOfAbilities >= 2)
		{
			this.IconY.gameObject.SetActive(false);
			this.UnSelectedY.SetActive(true);
		}
		if (Settings.Get().NumberOfAbilities >= 3)
		{
			this.IconZ.gameObject.SetActive(false);
			this.UnSelectedZ.SetActive(true);
		}
	}

	// Token: 0x04000B07 RID: 2823
	public Image IconX;

	// Token: 0x04000B08 RID: 2824
	public Image IconY;

	// Token: 0x04000B09 RID: 2825
	public Image IconZ;

	// Token: 0x04000B0A RID: 2826
	public GameObject UnSelectedX;

	// Token: 0x04000B0B RID: 2827
	public GameObject UnSelectedY;

	// Token: 0x04000B0C RID: 2828
	public GameObject UnSelectedZ;

	// Token: 0x020001A1 RID: 417
	public enum AbilityIndicator
	{
		// Token: 0x0400104A RID: 4170
		X,
		// Token: 0x0400104B RID: 4171
		Y,
		// Token: 0x0400104C RID: 4172
		Z
	}
}
