using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Token: 0x0200013F RID: 319
public class BindInputAxisToButton : MonoBehaviour
{
	// Token: 0x06000B22 RID: 2850 RVA: 0x0006A851 File Offset: 0x00068A51
	public void SetInputUpdate(InputUpdater inputUpdater)
	{
		this.inputUpdater = inputUpdater;
	}

	// Token: 0x06000B23 RID: 2851 RVA: 0x0006A85C File Offset: 0x00068A5C
	private void Awake()
	{
		this.button = base.GetComponent<Button>();
		if (this.ControlledByAllPlayers)
		{
			MenuInputHandler.Instance.MenuMap.Move0.performed -= this.OnMove;
			MenuInputHandler.Instance.MenuMap.Move0.performed += this.OnMove;
			MenuInputHandler.Instance.MenuMap.Move1.performed -= this.OnMove;
			MenuInputHandler.Instance.MenuMap.Move1.performed += this.OnMove;
			MenuInputHandler.Instance.MenuMap.Move2.performed -= this.OnMove;
			MenuInputHandler.Instance.MenuMap.Move2.performed += this.OnMove;
			MenuInputHandler.Instance.MenuMap.Move3.performed -= this.OnMove;
			MenuInputHandler.Instance.MenuMap.Move3.performed += this.OnMove;
			MenuInputHandler.Instance.MenuMap.Move4.performed -= this.OnMove;
			MenuInputHandler.Instance.MenuMap.Move4.performed += this.OnMove;
		}
	}

	// Token: 0x06000B24 RID: 2852 RVA: 0x0006A9E0 File Offset: 0x00068BE0
	private void OnDestroy()
	{
		if (this.ControlledByAllPlayers)
		{
			MenuInputHandler.Instance.MenuMap.Move0.performed -= this.OnMove;
			MenuInputHandler.Instance.MenuMap.Move1.performed -= this.OnMove;
			MenuInputHandler.Instance.MenuMap.Move2.performed -= this.OnMove;
			MenuInputHandler.Instance.MenuMap.Move3.performed -= this.OnMove;
			MenuInputHandler.Instance.MenuMap.Move4.performed -= this.OnMove;
		}
	}

	// Token: 0x06000B25 RID: 2853 RVA: 0x0006AAA8 File Offset: 0x00068CA8
	private void OnMove(InputAction.CallbackContext context)
	{
		if (!base.enabled)
		{
			return;
		}
		float num = (float)(this.reverseDirection ? -1 : 1);
		Vector2 vector = context.ReadValue<Vector2>();
		float num2 = this.horizontal ? vector.x : vector.y;
		if (Mathf.Abs(this.horizontal ? vector.y : vector.x) > (float)Constants.DEADZONE)
		{
			return;
		}
		if (num2 * num > (float)Constants.DEADZONE)
		{
			ExecuteEvents.Execute<ISubmitHandler>(this.button.gameObject, new BaseEventData(this.eventSystem), ExecuteEvents.submitHandler);
			if (this.playSound)
			{
				AudioManager.Get().Play("navigateMenu");
			}
		}
	}

	// Token: 0x06000B26 RID: 2854 RVA: 0x0006AB5C File Offset: 0x00068D5C
	private void Update()
	{
		if (!this.ControlledByAllPlayers && this.inputUpdater != null)
		{
			if (!base.enabled)
			{
				return;
			}
			float num = (float)(this.reverseDirection ? -1 : 1);
			Vector2 vector = this.inputUpdater.ControllerMoveVector();
			float num2 = this.horizontal ? vector.x : vector.y;
			if (Mathf.Abs(this.horizontal ? vector.y : vector.x) > (float)Constants.DEADZONE)
			{
				return;
			}
			bool flag = num2 * num > (float)Constants.DEADZONE;
			if (flag && !this.clickedPrev)
			{
				ExecuteEvents.Execute<ISubmitHandler>(this.button.gameObject, new BaseEventData(this.eventSystem), ExecuteEvents.submitHandler);
				if (this.playSound)
				{
					AudioManager.Get().Play("navigateMenu");
				}
			}
			this.clickedPrev = flag;
		}
	}

	// Token: 0x04000DEB RID: 3563
	public bool horizontal = true;

	// Token: 0x04000DEC RID: 3564
	public bool reverseDirection;

	// Token: 0x04000DED RID: 3565
	public bool playSound = true;

	// Token: 0x04000DEE RID: 3566
	[SerializeField]
	private bool ControlledByAllPlayers = true;

	// Token: 0x04000DEF RID: 3567
	private InputUpdater inputUpdater;

	// Token: 0x04000DF0 RID: 3568
	public EventSystem eventSystem;

	// Token: 0x04000DF1 RID: 3569
	private Button button;

	// Token: 0x04000DF2 RID: 3570
	private bool clickedPrev;
}
