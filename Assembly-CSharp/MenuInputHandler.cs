using System;

// Token: 0x02000019 RID: 25
public class MenuInputHandler
{
	// Token: 0x060000B5 RID: 181 RVA: 0x00008F75 File Offset: 0x00007175
	public static void Init()
	{
		if (MenuInputHandler.instance == null)
		{
			MenuInputHandler.instance = new MenuControls();
		}
		MenuInputHandler.instance.Enable();
	}

	// Token: 0x060000B6 RID: 182 RVA: 0x00008F92 File Offset: 0x00007192
	public static void Disable()
	{
		MenuInputHandler.instance.Disable();
	}

	// Token: 0x060000B7 RID: 183 RVA: 0x00008F9E File Offset: 0x0000719E
	public static void Enable()
	{
		MenuInputHandler.instance.Enable();
	}

	// Token: 0x1700000B RID: 11
	// (get) Token: 0x060000B8 RID: 184 RVA: 0x00008FAA File Offset: 0x000071AA
	public static MenuControls Instance
	{
		get
		{
			if (MenuInputHandler.instance == null)
			{
				MenuInputHandler.Init();
			}
			return MenuInputHandler.instance;
		}
	}

	// Token: 0x0400011F RID: 287
	private static MenuControls instance;
}
