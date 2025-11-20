using System;
using UnityEngine;
using UnityEngine.InputSystem;

// Token: 0x0200010D RID: 269
public class ExitButton : MonoBehaviour, IMenuItem
{
	// Token: 0x170000CC RID: 204
	// (get) Token: 0x060009A7 RID: 2471 RVA: 0x0005FB9A File Offset: 0x0005DD9A
	// (set) Token: 0x060009A8 RID: 2472 RVA: 0x0005FBA2 File Offset: 0x0005DDA2
	public bool InputActive { get; set; }

	// Token: 0x060009A9 RID: 2473 RVA: 0x0005FBAB File Offset: 0x0005DDAB
	public void Init()
	{
	}

	// Token: 0x060009AA RID: 2474 RVA: 0x0005FBB0 File Offset: 0x0005DDB0
	private void Awake()
	{
		MenuInputHandler.Instance.MenuMap.Accept.performed -= this.OnClick;
		MenuInputHandler.Instance.MenuMap.Accept.performed += this.OnClick;
	}

	// Token: 0x060009AB RID: 2475 RVA: 0x0005FC04 File Offset: 0x0005DE04
	private void OnDestroy()
	{
		MenuInputHandler.Instance.MenuMap.Accept.performed -= this.OnClick;
	}

	// Token: 0x060009AC RID: 2476 RVA: 0x0005FC34 File Offset: 0x0005DE34
	private void OnClick(InputAction.CallbackContext context)
	{
		this.Click();
	}

	// Token: 0x060009AD RID: 2477 RVA: 0x0005FC3C File Offset: 0x0005DE3C
	public void Click()
	{
		if (!this.InputActive || !base.isActiveAndEnabled)
		{
			return;
		}
		Application.Quit();
	}
}
