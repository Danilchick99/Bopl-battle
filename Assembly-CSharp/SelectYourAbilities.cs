using System;
using UnityEngine;

// Token: 0x02000128 RID: 296
public class SelectYourAbilities : MonoBehaviour
{
	// Token: 0x06000A69 RID: 2665 RVA: 0x00064D74 File Offset: 0x00062F74
	private void Awake()
	{
		this.pos_bigBlueBox = new Vector2[this.bigBlueBox.Length];
		this.pos_SelectAbilitiesText = this.SelectAbilitiesText.anchoredPosition;
		this.pos_AText = this.AText.anchoredPosition;
		this.pos_UseAbilityText = this.UseAbilityText.anchoredPosition;
		for (int i = 0; i < this.pos_bigBlueBox.Length; i++)
		{
			this.pos_bigBlueBox[i] = this.bigBlueBox[i].anchoredPosition;
		}
		this.SelectAbilitiesText.anchoredPosition += this.StartingYOffset;
		this.AText.anchoredPosition += this.StartingYOffset;
		this.UseAbilityText.anchoredPosition += this.StartingYOffset;
		for (int j = 0; j < this.pos_bigBlueBox.Length; j++)
		{
			this.bigBlueBox[j].anchoredPosition += this.StartingYOffset;
		}
	}

	// Token: 0x06000A6A RID: 2666 RVA: 0x00064E78 File Offset: 0x00063078
	private void Update()
	{
		float num = this.curve.keys[this.curve.length - 1].time + this.serialDelay * 5f;
		float num2 = (Time.timeSinceLevelLoad - this.delay) % (2f * num + (this.timeVisible + this.timeInvisible));
		if (num2 < 0f)
		{
			num2 = 0f;
		}
		else if (num2 >= 2f * num + this.timeVisible)
		{
			num2 = 0f;
		}
		else if (num2 >= num)
		{
			num2 = Mathf.Max(num + this.timeVisible - num2, 0f);
		}
		this.AText.anchoredPosition = this.pos_AText + this.StartingYOffset * this.curve.Evaluate(num2 - this.serialDelay);
		for (int i = 0; i < this.pos_bigBlueBox.Length; i++)
		{
			this.bigBlueBox[i].anchoredPosition = this.pos_bigBlueBox[i] + this.StartingYOffset * this.curve.Evaluate(num2 - this.serialDelay * 2f);
		}
		float num3 = Time.timeSinceLevelLoad - this.selectAbilitiesTextDelay;
		if (num3 < 0f)
		{
			num3 = 0f;
		}
		else if (num3 >= 2f * num + this.selectAbilitiesTextLifeSpan)
		{
			num3 = 0f;
		}
		else if (num3 >= num)
		{
			num3 = Mathf.Max(num + this.selectAbilitiesTextLifeSpan - num3, 0f);
		}
		this.SelectAbilitiesText.anchoredPosition = this.pos_SelectAbilitiesText + this.StartingYOffset * this.curve.Evaluate(num3);
	}

	// Token: 0x04000D05 RID: 3333
	[SerializeField]
	private RectTransform SelectAbilitiesText;

	// Token: 0x04000D06 RID: 3334
	[SerializeField]
	private RectTransform AText;

	// Token: 0x04000D07 RID: 3335
	[SerializeField]
	private RectTransform UseAbilityText;

	// Token: 0x04000D08 RID: 3336
	[SerializeField]
	private RectTransform[] bigBlueBox;

	// Token: 0x04000D09 RID: 3337
	private Vector2 selectAbilitiesPos;

	// Token: 0x04000D0A RID: 3338
	private Vector2 pos_SelectAbilitiesText;

	// Token: 0x04000D0B RID: 3339
	private Vector2 pos_AText;

	// Token: 0x04000D0C RID: 3340
	private Vector2 pos_UseAbilityText;

	// Token: 0x04000D0D RID: 3341
	private Vector2[] pos_bigBlueBox;

	// Token: 0x04000D0E RID: 3342
	[SerializeField]
	private Vector2 StartingYOffset = Vector3.up * 100f;

	// Token: 0x04000D0F RID: 3343
	[SerializeField]
	private AnimationCurve curve;

	// Token: 0x04000D10 RID: 3344
	[SerializeField]
	private float delay = 0.5f;

	// Token: 0x04000D11 RID: 3345
	[SerializeField]
	private float selectAbilitiesTextDelay = 0.2f;

	// Token: 0x04000D12 RID: 3346
	[SerializeField]
	private float selectAbilitiesTextLifeSpan = 3f;

	// Token: 0x04000D13 RID: 3347
	[SerializeField]
	private float serialDelay = 0.3f;

	// Token: 0x04000D14 RID: 3348
	[SerializeField]
	private float timeVisible = 5f;

	// Token: 0x04000D15 RID: 3349
	[SerializeField]
	private float timeInvisible = 7f;
}
