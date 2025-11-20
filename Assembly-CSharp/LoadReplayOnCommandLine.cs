using System;
using UnityEngine;

// Token: 0x0200001D RID: 29
public class LoadReplayOnCommandLine : MonoBehaviour
{
	// Token: 0x060000CE RID: 206 RVA: 0x00009667 File Offset: 0x00007867
	private void Start()
	{
	}

	// Token: 0x060000CF RID: 207 RVA: 0x0000966C File Offset: 0x0000786C
	public static bool ShouldStartAReplayInstead()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		for (int i = 0; i < commandLineArgs.Length; i++)
		{
			if (commandLineArgs[i].EndsWith(".rep"))
			{
				MonoBehaviour.print("commandLineArugmentReplayUsed!");
			}
		}
		return true;
	}

	// Token: 0x060000D0 RID: 208 RVA: 0x000096A7 File Offset: 0x000078A7
	private void Update()
	{
	}
}
