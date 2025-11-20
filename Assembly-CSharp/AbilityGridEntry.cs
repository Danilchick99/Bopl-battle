using System;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000ED RID: 237
public class AbilityGridEntry : MonoBehaviour
{
	// Token: 0x060008C4 RID: 2244 RVA: 0x0005914E File Offset: 0x0005734E
	public void Init(AbilityGrid grid, int index, bool isLocked)
	{
		this.index = index;
		this.abilityGrid = grid;
		this.lockRenderer.enabled = isLocked;
	}

	// Token: 0x060008C5 RID: 2245 RVA: 0x0005916A File Offset: 0x0005736A
	public void Select()
	{
		if (this.abilityGrid.csb.UseskeyboardMouse)
		{
			this.abilityGrid.SelectedIcon = this.index;
		}
	}

	// Token: 0x060008C6 RID: 2246 RVA: 0x0005918F File Offset: 0x0005738F
	public void Click()
	{
		if (this.abilityGrid.csb.UseskeyboardMouse)
		{
			this.abilityGrid.SelectedIcon = this.index;
			this.abilityGrid.CloseGrid();
		}
	}

	// Token: 0x060008C7 RID: 2247 RVA: 0x000591BF File Offset: 0x000573BF
	public void SetColor(Color c)
	{
		this.borderRenderer.color = c;
	}

	// Token: 0x060008C8 RID: 2248 RVA: 0x000591CD File Offset: 0x000573CD
	public Color GetColor()
	{
		return this.borderRenderer.color;
	}

	// Token: 0x060008C9 RID: 2249 RVA: 0x000591DA File Offset: 0x000573DA
	private void Awake()
	{
		this.rectTrans = base.GetComponent<RectTransform>();
	}

	// Token: 0x060008CA RID: 2250 RVA: 0x000591E8 File Offset: 0x000573E8
	public void SetSprite(Sprite sprite)
	{
		this.iconRenderer.sprite = sprite;
	}

	// Token: 0x04000AFA RID: 2810
	[HideInInspector]
	public RectTransform rectTrans;

	// Token: 0x04000AFB RID: 2811
	[SerializeField]
	private Image iconRenderer;

	// Token: 0x04000AFC RID: 2812
	[SerializeField]
	private Image borderRenderer;

	// Token: 0x04000AFD RID: 2813
	private AbilityGrid abilityGrid;

	// Token: 0x04000AFE RID: 2814
	private int index;

	// Token: 0x04000AFF RID: 2815
	[SerializeField]
	private Image lockRenderer;
}
