using System;
using UnityEngine.EventSystems;

// Token: 0x02000152 RID: 338
public class MultiEventSystem : EventSystem
{
	// Token: 0x06000BD6 RID: 3030 RVA: 0x0006DEE0 File Offset: 0x0006C0E0
	protected override void OnEnable()
	{
		base.OnEnable();
	}

	// Token: 0x06000BD7 RID: 3031 RVA: 0x0006DEE8 File Offset: 0x0006C0E8
	protected override void Update()
	{
		EventSystem current = EventSystem.current;
		EventSystem.current = this;
		base.Update();
		EventSystem.current = current;
	}
}
