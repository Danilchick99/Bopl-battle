using System;
using System.Collections.Generic;
using BoplFixedMath;

// Token: 0x0200015A RID: 346
public class RoutineQueue
{
	// Token: 0x06000BF7 RID: 3063 RVA: 0x0006E714 File Offset: 0x0006C914
	public void Delay(Fix delay)
	{
		this.queue.Enqueue(new RoutineQueue.Routine
		{
			type = RoutineQueue.RoutineType.Delay,
			Delay = delay
		});
	}

	// Token: 0x06000BF8 RID: 3064 RVA: 0x0006E748 File Offset: 0x0006C948
	public void Function(Action function)
	{
		this.queue.Enqueue(new RoutineQueue.Routine
		{
			type = RoutineQueue.RoutineType.Function,
			function = function
		});
	}

	// Token: 0x06000BF9 RID: 3065 RVA: 0x0006E77C File Offset: 0x0006C97C
	public void Delay1Update()
	{
		this.queue.Enqueue(new RoutineQueue.Routine
		{
			type = RoutineQueue.RoutineType.Delay1Update
		});
	}

	// Token: 0x06000BFA RID: 3066 RVA: 0x0006E7A8 File Offset: 0x0006C9A8
	public void WhileLoop(Func<Fix, bool> func)
	{
		this.queue.Enqueue(new RoutineQueue.Routine
		{
			type = RoutineQueue.RoutineType.Loop,
			loop = func
		});
	}

	// Token: 0x06000BFB RID: 3067 RVA: 0x0006E7D9 File Offset: 0x0006C9D9
	public void Clear()
	{
		this.queue.Clear();
	}

	// Token: 0x06000BFC RID: 3068 RVA: 0x0006E7E8 File Offset: 0x0006C9E8
	public void Update(Fix deltaTime)
	{
		if (this.queue.Count == 0)
		{
			return;
		}
		RoutineQueue.Routine routine = this.queue.Peek();
		switch (routine.type)
		{
		case RoutineQueue.RoutineType.Delay:
			this.TimeDelayed += deltaTime;
			if (this.TimeDelayed > routine.Delay)
			{
				this.TimeDelayed = Fix.Zero;
				this.queue.Dequeue();
				return;
			}
			break;
		case RoutineQueue.RoutineType.Delay1Update:
			this.queue.Dequeue();
			return;
		case RoutineQueue.RoutineType.Function:
			this.queue.Dequeue().function();
			return;
		case RoutineQueue.RoutineType.Loop:
			if (!routine.loop(deltaTime))
			{
				this.queue.Dequeue();
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x04000E68 RID: 3688
	private Queue<RoutineQueue.Routine> queue = new Queue<RoutineQueue.Routine>();

	// Token: 0x04000E69 RID: 3689
	private Fix TimeDelayed;

	// Token: 0x020001B1 RID: 433
	public enum RoutineType
	{
		// Token: 0x040010AE RID: 4270
		Delay,
		// Token: 0x040010AF RID: 4271
		Delay1Update,
		// Token: 0x040010B0 RID: 4272
		Function,
		// Token: 0x040010B1 RID: 4273
		Loop
	}

	// Token: 0x020001B2 RID: 434
	public struct Routine
	{
		// Token: 0x040010B2 RID: 4274
		public RoutineQueue.RoutineType type;

		// Token: 0x040010B3 RID: 4275
		public Action function;

		// Token: 0x040010B4 RID: 4276
		public Fix Delay;

		// Token: 0x040010B5 RID: 4277
		public Func<Fix, bool> loop;
	}
}
