using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x02000098 RID: 152
public class DeviceJoiner : MonoBehaviour
{
	// Token: 0x060005D2 RID: 1490 RVA: 0x0004145C File Offset: 0x0003F65C
	private void Awake()
	{
		this.manager = base.GetComponent<PlayerInputManager>();
		this.InputDevices = new List<InputUpdater>();
		InputUpdater[] array = UnityEngine.Object.FindObjectsOfType<InputUpdater>();
		for (int i = 0; i < array.Length; i++)
		{
			UnityEngine.Object.Destroy(array[i].gameObject);
		}
	}

	// Token: 0x060005D3 RID: 1491 RVA: 0x000414A1 File Offset: 0x0003F6A1
	public void OnPlayerJoined(PlayerInput playerInput)
	{
		this.InputDevices.Add(playerInput.GetComponent<InputUpdater>());
	}

	// Token: 0x060005D4 RID: 1492 RVA: 0x000414B4 File Offset: 0x0003F6B4
	public void InitClaimedInputDevices()
	{
		for (int i = 0; i < this.InputDevices.Count; i++)
		{
			if (this.InputDevices[i].HasBeenClaimed())
			{
				this.InputDevices[i].Init(this.InputDevices[i].GetClaimerId());
			}
		}
	}

	// Token: 0x060005D5 RID: 1493 RVA: 0x0004150C File Offset: 0x0003F70C
	public void OnPlayerLeft(PlayerInput playerInput)
	{
		this.InputDevices.Remove(playerInput.GetComponent<InputUpdater>());
	}

	// Token: 0x060005D6 RID: 1494 RVA: 0x00041520 File Offset: 0x0003F720
	public InputUpdater GetInputDeviceWithId(int id)
	{
		for (int i = 0; i < this.InputDevices.Count; i++)
		{
			if (this.InputDevices[i].GetClaimerId() == id)
			{
				return this.InputDevices[i];
			}
		}
		return null;
	}

	// Token: 0x0400076D RID: 1901
	private PlayerInputManager manager;

	// Token: 0x0400076E RID: 1902
	[HideInInspector]
	public List<InputUpdater> InputDevices;

	// Token: 0x0400076F RID: 1903
	private int inputDeviceIds;
}
