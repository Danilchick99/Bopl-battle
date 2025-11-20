using System;
using UnityEngine;

// Token: 0x02000092 RID: 146
[CreateAssetMenu(fileName = "BeamColors", menuName = "Dynaslimes/BeamColors", order = 1)]
public class BeamColorList : ScriptableObject
{
	// Token: 0x1700006A RID: 106
	public DetPhysics.BeamColors this[int key]
	{
		get
		{
			return this.beamColors[key];
		}
		set
		{
			this.beamColors[key] = value;
		}
	}

	// Token: 0x1700006B RID: 107
	// (get) Token: 0x060005B0 RID: 1456 RVA: 0x0004031E File Offset: 0x0003E51E
	public int Length
	{
		get
		{
			return this.beamColors.Length;
		}
	}

	// Token: 0x04000720 RID: 1824
	public DetPhysics.BeamColors[] beamColors;
}
