using System;
using UnityEngine.InputSystem;

// Token: 0x0200014B RID: 331
public static class InputSystemExtensions
{
	// Token: 0x06000B9E RID: 2974 RVA: 0x0006D048 File Offset: 0x0006B248
	public static bool IsUsable_(this Gamepad gamepad)
	{
		if (gamepad == null)
		{
			return false;
		}
		for (int i = 0; i < InputSystem.disconnectedDevices.Count; i++)
		{
			if (gamepad.deviceId == InputSystem.disconnectedDevices[i].deviceId)
			{
				return false;
			}
		}
		return true;
	}
}
