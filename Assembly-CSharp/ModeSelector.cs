using System;
using UnityEngine;

// Token: 0x0200011A RID: 282
public class ModeSelector : MonoBehaviour, IMenuItem
{
	// Token: 0x170000D0 RID: 208
	// (get) Token: 0x06000A14 RID: 2580 RVA: 0x00062B2D File Offset: 0x00060D2D
	// (set) Token: 0x06000A15 RID: 2581 RVA: 0x00062B35 File Offset: 0x00060D35
	public bool InputActive { get; set; }

	// Token: 0x06000A16 RID: 2582 RVA: 0x00062B3E File Offset: 0x00060D3E
	private void Awake()
	{
	}

	// Token: 0x06000A17 RID: 2583 RVA: 0x00062B40 File Offset: 0x00060D40
	private void Update()
	{
	}

	// Token: 0x06000A18 RID: 2584 RVA: 0x00062B42 File Offset: 0x00060D42
	public void Init()
	{
	}

	// Token: 0x04000C9C RID: 3228
	public MainMenu languageMenu;
}
