using System;
using UnityEngine.InputSystem;

// Token: 0x020000FE RID: 254
public struct PlayerInit
{
	// Token: 0x04000B72 RID: 2930
	public int team;

	// Token: 0x04000B73 RID: 2931
	public int ability0;

	// Token: 0x04000B74 RID: 2932
	public int ability1;

	// Token: 0x04000B75 RID: 2933
	public int ability2;

	// Token: 0x04000B76 RID: 2934
	public int color;

	// Token: 0x04000B77 RID: 2935
	public InputDevice inputDevice;

	// Token: 0x04000B78 RID: 2936
	public bool usesKeyboardMouse;

	// Token: 0x04000B79 RID: 2937
	public InputControl[] keybindOverride;
}
