using System;
using UnityEngine;
using UnityEngine.Events;

// Token: 0x0200012E RID: 302
public class SettingSelector : MonoBehaviour, IMenuItem
{
	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x06000A8B RID: 2699 RVA: 0x0006556A File Offset: 0x0006376A
	// (set) Token: 0x06000A8C RID: 2700 RVA: 0x00065572 File Offset: 0x00063772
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

	// Token: 0x06000A8D RID: 2701 RVA: 0x0006557B File Offset: 0x0006377B
	private void Awake()
	{
		this.Init();
	}

	// Token: 0x06000A8E RID: 2702 RVA: 0x00065584 File Offset: 0x00063784
	public void Init()
	{
		if (this.settings != null)
		{
			object value = this.settings.GetType().GetProperty(this.setting).GetValue(this.settings);
			int num;
			if (value.GetType() == typeof(bool))
			{
				num = (((bool)value) ? 0 : 1);
			}
			else
			{
				num = (int)value + this.optionIndexAdd_HACK;
			}
			this.optionIndex = num;
		}
		else
		{
			this.optionIndex = 0;
		}
		this.InputArrows = base.GetComponentsInChildren<BindInputAxisToButton>();
	}

	// Token: 0x06000A8F RID: 2703 RVA: 0x00065614 File Offset: 0x00063814
	private void Update()
	{
		for (int i = 0; i < this.Images.Length; i++)
		{
			if (this.optionIndex == i)
			{
				this.Images[i].SetActive(true);
			}
			else
			{
				this.Images[i].SetActive(false);
			}
		}
		for (int j = 0; j < this.InputArrows.Length; j++)
		{
			this.InputArrows[j].enabled = this.InputActive;
		}
	}

	// Token: 0x06000A90 RID: 2704 RVA: 0x00065681 File Offset: 0x00063881
	public void Next()
	{
		this.optionIndex = (this.optionIndex + 1) % this.Images.Length;
		this.SetSetting[this.optionIndex].Invoke();
		this.Update();
	}

	// Token: 0x06000A91 RID: 2705 RVA: 0x000656B2 File Offset: 0x000638B2
	public void Previous()
	{
		this.optionIndex = (this.optionIndex - 1 + this.Images.Length) % this.Images.Length;
		this.SetSetting[this.optionIndex].Invoke();
		this.Update();
	}

	// Token: 0x04000D3F RID: 3391
	private int optionIndex;

	// Token: 0x04000D40 RID: 3392
	public Settings settings;

	// Token: 0x04000D41 RID: 3393
	public GameObject[] Images;

	// Token: 0x04000D42 RID: 3394
	private bool inputActive;

	// Token: 0x04000D43 RID: 3395
	public string setting;

	// Token: 0x04000D44 RID: 3396
	public int optionIndexAdd_HACK;

	// Token: 0x04000D45 RID: 3397
	private BindInputAxisToButton[] InputArrows;

	// Token: 0x04000D46 RID: 3398
	public UnityEvent[] SetSetting;
}
