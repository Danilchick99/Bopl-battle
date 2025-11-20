using System;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Token: 0x020000EC RID: 236
public class AbilityGrid : MonoBehaviour
{
	// Token: 0x060008BA RID: 2234 RVA: 0x000588F4 File Offset: 0x00056AF4
	public void Init(bool usesKeyboardAndMouse, Gamepad gamepad, int startSelection)
	{
		base.enabled = true;
		this.usesKeyboardAndMouse = usesKeyboardAndMouse;
		this.gamepad = gamepad;
		this.notAvailableInDemo.enabled = false;
		this.animateUI.AnimateIn();
		this.SelectedIcon = startSelection - 1;
		this.text.text = LocalizedText.localizationTable.GetText(this.abilityIcons.sprites[this.SelectedIcon + 1].name, Settings.Get().Language);
		AudioManager.Get().Play("accept");
		this.borderImage.transform.SetAsLastSibling();
	}

	// Token: 0x060008BB RID: 2235 RVA: 0x00058991 File Offset: 0x00056B91
	public void CloseGrid()
	{
		this.csb.CloseAbilityGrid(this.SelectedIcon + 1);
	}

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x060008BC RID: 2236 RVA: 0x000589A6 File Offset: 0x00056BA6
	// (set) Token: 0x060008BD RID: 2237 RVA: 0x000589BC File Offset: 0x00056BBC
	public int SelectedIcon
	{
		get
		{
			return this.x + this.y * this.columns;
		}
		set
		{
			this.y = value / this.columns;
			this.x = value % this.columns;
		}
	}

	// Token: 0x060008BE RID: 2238 RVA: 0x000589DC File Offset: 0x00056BDC
	private int columnsAtRow(int row)
	{
		int num = this.grid.Length - this.columns * row;
		if (num > this.columns)
		{
			return this.columns;
		}
		return num % (this.columns + 1);
	}

	// Token: 0x060008BF RID: 2239 RVA: 0x00058A15 File Offset: 0x00056C15
	private int rowsAtColumn(int column)
	{
		if (this.columnsAtRow(this.rows - 1) > column)
		{
			return this.rows;
		}
		return this.rows - 1;
	}

	// Token: 0x060008C0 RID: 2240 RVA: 0x00058A37 File Offset: 0x00056C37
	public void DeInit()
	{
		base.enabled = false;
		this.animateUI.AnimateOut();
	}

	// Token: 0x060008C1 RID: 2241 RVA: 0x00058A4C File Offset: 0x00056C4C
	private void Awake()
	{
		base.enabled = false;
		this.recTrans = base.GetComponent<RectTransform>();
		this.animateUI = base.GetComponent<AnimateInOutUI>();
		int num = this.abilityIcons.sprites.Count - 1;
		this.grid = new AbilityGridEntry[num];
		this.rows = Mathf.CeilToInt((float)num / (float)this.columns);
		float num2 = this.recTrans.rect.height * 0.9f;
		Vector2 a = new Vector2(126f, -122f);
		float num3 = this.recTrans.rect.width * num2;
		this.entrySize = Mathf.Sqrt(num3 / (float)(this.columns * this.rows));
		int num4 = 0;
		for (int i = 0; i <= this.rows; i++)
		{
			int num5 = 0;
			while (num5 < this.columns && num4 < this.grid.Length)
			{
				AbilityGridEntry abilityGridEntry = UnityEngine.Object.Instantiate<AbilityGridEntry>(this.entryPrefab, base.transform);
				abilityGridEntry.SetSprite(this.abilityIcons.sprites[num4 + 1].sprite);
				abilityGridEntry.rectTrans.anchoredPosition = a + new Vector2((float)num5 * this.entrySize - this.recTrans.rect.width / 2f, (float)(-(float)i) * this.entrySize + this.recTrans.rect.height / 2f);
				abilityGridEntry.rectTrans.localScale = this.nonSelectedScale * new Vector3(this.entrySize / abilityGridEntry.rectTrans.rect.width, this.entrySize / abilityGridEntry.rectTrans.rect.height, 1f);
				this.grid[num4] = abilityGridEntry;
				num4++;
				num5++;
			}
		}
		NamedSpriteList namedSpriteList = SteamManager.instance.dlc.HasDLC() ? this.abilityIcons : this.abilityIcons_demo;
		for (int j = 0; j < this.grid.Length; j++)
		{
			bool isLocked = j >= namedSpriteList.sprites.Count - 1;
			this.grid[j].SetSprite(this.abilityIcons.sprites[j + 1].sprite);
			this.grid[j].Init(this, j, isLocked);
		}
		this.text.font = LocalizedText.localizationTable.GetFont(Settings.Get().Language, false);
	}

	// Token: 0x060008C2 RID: 2242 RVA: 0x00058CF8 File Offset: 0x00056EF8
	private void Update()
	{
		int num = this.columnsAtRow(this.y);
		int num2 = this.rowsAtColumn(this.x);
		int num3 = this.x;
		int num4 = this.y;
		if (this.usesKeyboardAndMouse)
		{
			Keyboard current = Keyboard.current;
			if (current.dKey.wasPressedThisFrame || current.rightArrowKey.wasPressedThisFrame)
			{
				this.x = (this.x + 1) % num;
			}
			else if (current.aKey.wasPressedThisFrame || current.leftArrowKey.wasPressedThisFrame)
			{
				this.x = (this.x - 1 + num) % num;
			}
			else if (current.wKey.wasPressedThisFrame || current.upArrowKey.wasPressedThisFrame)
			{
				this.y = (this.y - 1 + num2) % num2;
			}
			else if (current.sKey.wasPressedThisFrame || current.downArrowKey.wasPressedThisFrame)
			{
				this.y = (this.y + 1) % num2;
			}
		}
		else if (this.gamepad != null)
		{
			if (this.gamepad.dpad.right.wasPressedThisFrame || this.gamepad.leftStick.right.wasPressedThisFrame)
			{
				this.x = (this.x + 1) % num;
			}
			else if (this.gamepad.dpad.left.wasPressedThisFrame || this.gamepad.leftStick.left.wasPressedThisFrame)
			{
				this.x = (this.x - 1 + num) % num;
			}
			else if (this.gamepad.dpad.up.wasPressedThisFrame || this.gamepad.leftStick.up.wasPressedThisFrame)
			{
				this.y = (this.y - 1 + num2) % num2;
			}
			else if (this.gamepad.dpad.down.wasPressedThisFrame || this.gamepad.leftStick.down.wasPressedThisFrame)
			{
				this.y = (this.y + 1) % num2;
			}
		}
		if (this.x != num3 || this.y != num4)
		{
			AudioManager.Get().Play("navigateMenu");
		}
		this.text.text = LocalizedText.localizationTable.GetText(this.abilityIcons.sprites[this.SelectedIcon + 1].name.ToLower(), Settings.Get().Language);
		if (this.grid[0].GetColor() != this.borderImage.color)
		{
			for (int i = 0; i < this.grid.Length; i++)
			{
				this.grid[i].SetColor(this.borderImage.color);
			}
		}
		for (int j = 0; j < this.grid.Length; j++)
		{
			this.grid[j].rectTrans.localScale = this.nonSelectedScale * new Vector3(this.entrySize / this.grid[j].rectTrans.rect.width, this.entrySize / this.grid[j].rectTrans.rect.height, 1f);
		}
		this.grid[this.SelectedIcon].rectTrans.localScale = this.selectedScale * new Vector3(this.entrySize / this.grid[this.SelectedIcon].rectTrans.rect.width, this.entrySize / this.grid[this.SelectedIcon].rectTrans.rect.height, 1f);
		this.selectionCircle.anchoredPosition = this.grid[this.SelectedIcon].rectTrans.anchoredPosition;
		this.notAvailableInDemo.enabled = (this.SelectedIcon > this.abilityIcons_demo.sprites.Count - 2 && !SteamManager.instance.dlc.HasDLC());
	}

	// Token: 0x04000AE3 RID: 2787
	public AbilityGridEntry entryPrefab;

	// Token: 0x04000AE4 RID: 2788
	public NamedSpriteList abilityIcons;

	// Token: 0x04000AE5 RID: 2789
	public NamedSpriteList abilityIcons_demo;

	// Token: 0x04000AE6 RID: 2790
	private NamedSpriteList selectedList;

	// Token: 0x04000AE7 RID: 2791
	private RectTransform recTrans;

	// Token: 0x04000AE8 RID: 2792
	public int columns = 4;

	// Token: 0x04000AE9 RID: 2793
	private AbilityGridEntry[] grid;

	// Token: 0x04000AEA RID: 2794
	[HideInInspector]
	public AnimateInOutUI animateUI;

	// Token: 0x04000AEB RID: 2795
	private bool usesKeyboardAndMouse;

	// Token: 0x04000AEC RID: 2796
	private Gamepad gamepad;

	// Token: 0x04000AED RID: 2797
	public RectTransform selectionCircle;

	// Token: 0x04000AEE RID: 2798
	public CharacterSelectBox csb;

	// Token: 0x04000AEF RID: 2799
	public TextMeshProUGUI text;

	// Token: 0x04000AF0 RID: 2800
	public Image borderImage;

	// Token: 0x04000AF1 RID: 2801
	public Sprite LockSprite;

	// Token: 0x04000AF2 RID: 2802
	public TextMeshProUGUI notAvailableInDemo;

	// Token: 0x04000AF3 RID: 2803
	private bool isActive;

	// Token: 0x04000AF4 RID: 2804
	private int x;

	// Token: 0x04000AF5 RID: 2805
	private int y;

	// Token: 0x04000AF6 RID: 2806
	public float nonSelectedScale = 1f;

	// Token: 0x04000AF7 RID: 2807
	public float selectedScale = 1.3f;

	// Token: 0x04000AF8 RID: 2808
	private int rows;

	// Token: 0x04000AF9 RID: 2809
	private float entrySize;
}
