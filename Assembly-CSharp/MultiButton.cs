using System;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Token: 0x02000151 RID: 337
public class MultiButton : Button
{
	// Token: 0x06000BD3 RID: 3027 RVA: 0x0006DE70 File Offset: 0x0006C070
	public override void OnPointerDown(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Left)
		{
			return;
		}
		if (this.IsInteractable() && base.navigation.mode != Navigation.Mode.None)
		{
			this.eventSystem.SetSelectedGameObject(base.gameObject, eventData);
		}
		base.OnPointerDown(eventData);
	}

	// Token: 0x06000BD4 RID: 3028 RVA: 0x0006DEB7 File Offset: 0x0006C0B7
	public override void Select()
	{
		if (this.eventSystem.alreadySelecting)
		{
			return;
		}
		this.eventSystem.SetSelectedGameObject(base.gameObject);
	}

	// Token: 0x04000E49 RID: 3657
	public EventSystem eventSystem;
}
