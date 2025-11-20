using System;
using UnityEngine;

// Token: 0x02000159 RID: 345
public class RingBuffer<T> where T : Component
{
	// Token: 0x06000BF1 RID: 3057 RVA: 0x0006E56E File Offset: 0x0006C76E
	public RingBuffer(int bufferSize, bool reBalance = true)
	{
		this.size = bufferSize;
		this.reBalance = reBalance;
		this.array = new T[bufferSize];
	}

	// Token: 0x06000BF2 RID: 3058 RVA: 0x0006E590 File Offset: 0x0006C790
	public T Current()
	{
		return this.array[this.current];
	}

	// Token: 0x170000EA RID: 234
	// (get) Token: 0x06000BF3 RID: 3059 RVA: 0x0006E5A3 File Offset: 0x0006C7A3
	public int Length
	{
		get
		{
			return this.size;
		}
	}

	// Token: 0x170000EB RID: 235
	public T this[int i]
	{
		get
		{
			return this.array[i];
		}
		set
		{
			this.array[i] = value;
		}
	}

	// Token: 0x06000BF6 RID: 3062 RVA: 0x0006E5C8 File Offset: 0x0006C7C8
	public void Add(T newObj)
	{
		if (this.array[this.current] != null && this.reBalance)
		{
			int num = this.current;
			for (int i = 0; i < this.array.Length; i++)
			{
				num = (this.current + i) % this.size;
				if (this.array[num] == null)
				{
					for (int j = 0; j < i; j++)
					{
						this.array[(num - j + this.size) % this.size] = this.array[(num - j - 1 + this.size) % this.size];
					}
					this.array[this.current] = default(T);
					break;
				}
			}
		}
		if (this.array[this.current] != null)
		{
			Updater.DestroyFix(this.array[this.current].gameObject);
		}
		this.array[this.current] = newObj;
		this.current = (this.current + 1) % this.size;
	}

	// Token: 0x04000E64 RID: 3684
	private int size;

	// Token: 0x04000E65 RID: 3685
	private int current;

	// Token: 0x04000E66 RID: 3686
	private bool reBalance;

	// Token: 0x04000E67 RID: 3687
	private T[] array;
}
