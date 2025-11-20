using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

// Token: 0x020000FD RID: 253
public class CallOnHover : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerClickHandler, IPointerExitHandler
{
	// Token: 0x06000927 RID: 2343 RVA: 0x0005B7E5 File Offset: 0x000599E5
	public void OnPointerClick(PointerEventData eventData)
	{
		UnityEvent unityEvent = this.onClick;
		if (unityEvent == null)
		{
			return;
		}
		unityEvent.Invoke();
	}

	// Token: 0x06000928 RID: 2344 RVA: 0x0005B7F7 File Offset: 0x000599F7
	public void OnPointerEnter(PointerEventData eventData)
	{
		UnityEvent unityEvent = this.onHover;
		if (unityEvent == null)
		{
			return;
		}
		unityEvent.Invoke();
	}

	// Token: 0x06000929 RID: 2345 RVA: 0x0005B809 File Offset: 0x00059A09
	public void OnPointerExit(PointerEventData eventData)
	{
		UnityEvent unityEvent = this.onExitHover;
		if (unityEvent == null)
		{
			return;
		}
		unityEvent.Invoke();
	}

	// Token: 0x04000B6F RID: 2927
	public UnityEvent onHover;

	// Token: 0x04000B70 RID: 2928
	public UnityEvent onClick;

	// Token: 0x04000B71 RID: 2929
	public UnityEvent onExitHover;
}
