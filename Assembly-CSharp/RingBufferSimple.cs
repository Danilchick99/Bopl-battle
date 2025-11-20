using System;

// Token: 0x02000158 RID: 344
public class RingBufferSimple<T>
{
	// Token: 0x06000BEB RID: 3051 RVA: 0x0006E4F2 File Offset: 0x0006C6F2
	public RingBufferSimple(int bufferSize)
	{
		this.size = bufferSize;
		this.array = new T[bufferSize];
	}

	// Token: 0x06000BEC RID: 3052 RVA: 0x0006E50D File Offset: 0x0006C70D
	public T Current()
	{
		return this.array[this.current];
	}

	// Token: 0x170000E8 RID: 232
	// (get) Token: 0x06000BED RID: 3053 RVA: 0x0006E520 File Offset: 0x0006C720
	public int Length
	{
		get
		{
			return this.size;
		}
	}

	// Token: 0x170000E9 RID: 233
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

	// Token: 0x06000BF0 RID: 3056 RVA: 0x0006E545 File Offset: 0x0006C745
	public void Add(T newObj)
	{
		this.array[this.current] = newObj;
		this.current = (this.current + 1) % this.size;
	}

	// Token: 0x04000E61 RID: 3681
	private int size;

	// Token: 0x04000E62 RID: 3682
	private int current;

	// Token: 0x04000E63 RID: 3683
	public T[] array;
}
