using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Token: 0x02000122 RID: 290
public class ResolutionSelector : MonoBehaviour, IMenuItem
{
	// Token: 0x170000D4 RID: 212
	// (get) Token: 0x06000A48 RID: 2632 RVA: 0x00063AD1 File Offset: 0x00061CD1
	// (set) Token: 0x06000A49 RID: 2633 RVA: 0x00063AD9 File Offset: 0x00061CD9
	public bool InputActive
	{
		get
		{
			return this.inputActive;
		}
		set
		{
			this.inputActive = value;
		}
	}

	// Token: 0x06000A4A RID: 2634 RVA: 0x00063AE2 File Offset: 0x00061CE2
	private void Awake()
	{
		this.Init();
	}

	// Token: 0x06000A4B RID: 2635 RVA: 0x00063AEC File Offset: 0x00061CEC
	public void Init()
	{
		this.resolutions = new List<Resolution>(Screen.resolutions.Length);
		for (int i = 0; i < Screen.resolutions.Length; i++)
		{
			bool flag = false;
			for (int j = 0; j < this.resolutions.Count; j++)
			{
				if (Screen.resolutions[i].width == this.resolutions[j].width && Screen.resolutions[i].height == this.resolutions[j].height)
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				this.resolutions.Add(Screen.resolutions[i]);
			}
		}
		int num = 0;
		for (int k = 0; k < this.resolutions.Count; k++)
		{
			if (this.resolutions[k].width == this.settings.ResolutionWidth && this.resolutions[k].height == this.settings.ResolutionHeight)
			{
				num = k;
				break;
			}
		}
		this.optionIndex = num;
		this.InputArrows = base.GetComponentsInChildren<BindInputAxisToButton>();
	}

	// Token: 0x06000A4C RID: 2636 RVA: 0x00063C20 File Offset: 0x00061E20
	private void Update()
	{
		this.widthTextMesh.text = this.resolutions[this.optionIndex].width.ToString();
		this.HeightTextMesh.text = this.resolutions[this.optionIndex].height.ToString();
		for (int i = 0; i < this.InputArrows.Length; i++)
		{
			this.InputArrows[i].enabled = this.InputActive;
		}
	}

	// Token: 0x06000A4D RID: 2637 RVA: 0x00063CAC File Offset: 0x00061EAC
	public void Next()
	{
		this.optionIndex = (this.optionIndex + 1) % this.resolutions.Count;
		this.settings.ResolutionWidth = this.resolutions[this.optionIndex].width;
		this.settings.ResolutionHeight = this.resolutions[this.optionIndex].height;
		this.Update();
	}

	// Token: 0x06000A4E RID: 2638 RVA: 0x00063D24 File Offset: 0x00061F24
	public void Previous()
	{
		this.optionIndex = (this.optionIndex - 1 + this.resolutions.Count) % this.resolutions.Count;
		this.settings.ResolutionWidth = this.resolutions[this.optionIndex].width;
		this.settings.ResolutionHeight = this.resolutions[this.optionIndex].height;
		this.Update();
	}

	// Token: 0x04000CD5 RID: 3285
	private int optionIndex;

	// Token: 0x04000CD6 RID: 3286
	public Settings settings;

	// Token: 0x04000CD7 RID: 3287
	public TextMeshProUGUI widthTextMesh;

	// Token: 0x04000CD8 RID: 3288
	public TextMeshProUGUI HeightTextMesh;

	// Token: 0x04000CD9 RID: 3289
	private bool inputActive;

	// Token: 0x04000CDA RID: 3290
	private BindInputAxisToButton[] InputArrows;

	// Token: 0x04000CDB RID: 3291
	private List<Resolution> resolutions;
}
