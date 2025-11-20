using System;

// Token: 0x02000149 RID: 329
public class HashMap_short
{
	// Token: 0x06000B8C RID: 2956 RVA: 0x0006C930 File Offset: 0x0006AB30
	public void CopyTo(HashMap_short recepient)
	{
		recepient.capacity = this.capacity;
		recepient.deletedInd = this.deletedInd;
		recepient.unfilledEntries = this.unfilledEntries;
		recepient.entryCount = this.entryCount;
		Array.Copy(this.buckets, recepient.buckets, this.buckets.Length);
		Array.Copy(this.values, recepient.values, this.capacity);
		Array.Copy(this.keys, recepient.keys, this.capacity);
		Array.Copy(this.next, recepient.next, this.capacity);
	}

	// Token: 0x06000B8D RID: 2957 RVA: 0x0006C9CC File Offset: 0x0006ABCC
	public HashMap_short(int capacity, int bucketCount)
	{
		this.capacity = capacity;
		this.values = new short[capacity];
		this.keys = new int[capacity];
		this.next = new int[capacity];
		for (int i = 0; i < capacity; i++)
		{
			this.next[i] = -1;
		}
		this.buckets = new int[bucketCount];
		for (int j = 0; j < bucketCount; j++)
		{
			this.buckets[j] = -1;
		}
	}

	// Token: 0x06000B8E RID: 2958 RVA: 0x0006CA48 File Offset: 0x0006AC48
	public void Add(int key, short value)
	{
		int num = (this.HashFun(key) & int.MaxValue) % this.buckets.Length;
		int num2 = this.buckets[num];
		for (int i = num2; i >= 0; i = this.next[i])
		{
			if (key == this.keys[i])
			{
				this.values[i] = value;
				return;
			}
		}
		int num3;
		if (this.unfilledEntries > 0)
		{
			num3 = this.deletedInd;
			this.deletedInd = this.next[this.deletedInd];
			this.unfilledEntries--;
		}
		else
		{
			num3 = this.entryCount;
			this.entryCount++;
		}
		this.next[num3] = num2;
		this.keys[num3] = key;
		this.values[num3] = value;
		this.buckets[num] = num3;
	}

	// Token: 0x06000B8F RID: 2959 RVA: 0x0006CB07 File Offset: 0x0006AD07
	public bool ContainsKey(int key)
	{
		return this.GetIndex(key) < 0;
	}

	// Token: 0x06000B90 RID: 2960 RVA: 0x0006CB14 File Offset: 0x0006AD14
	public int GetIndex(int key)
	{
		int num = this.HashFun(key);
		num = (num & int.MaxValue) % this.buckets.Length;
		for (int i = this.buckets[num]; i >= 0; i = this.next[i])
		{
			if (key == this.keys[i])
			{
				return i;
			}
		}
		return -1;
	}

	// Token: 0x06000B91 RID: 2961 RVA: 0x0006CB60 File Offset: 0x0006AD60
	public bool TryGetValue(int key, out short value)
	{
		int index = this.GetIndex(key);
		value = -1;
		if (index < 0)
		{
			return false;
		}
		value = this.values[index];
		return true;
	}

	// Token: 0x06000B92 RID: 2962 RVA: 0x0006CB8C File Offset: 0x0006AD8C
	public bool Remove(int key)
	{
		int num = this.HashFun(key);
		num = (num & int.MaxValue) % this.buckets.Length;
		int num2 = this.buckets[num];
		int num3 = -1;
		for (int i = num2; i >= 0; i = this.next[i])
		{
			if (key == this.keys[num2])
			{
				if (num3 < 0)
				{
					this.buckets[num] = this.next[i];
				}
				else
				{
					this.next[num3] = this.next[i];
				}
				this.next[i] = this.deletedInd;
				this.keys[i] = 0;
				this.values[i] = 0;
				this.deletedInd = i;
				this.unfilledEntries++;
				return true;
			}
			num3 = i;
		}
		return false;
	}

	// Token: 0x06000B93 RID: 2963 RVA: 0x0006CC3C File Offset: 0x0006AE3C
	public void Clear()
	{
		Array.Clear(this.keys, 0, this.entryCount);
		Array.Clear(this.values, 0, this.entryCount);
		this.deletedInd = -1;
		this.unfilledEntries = 0;
		this.entryCount = 0;
		for (int i = 0; i < this.capacity; i++)
		{
			this.next[i] = -1;
		}
		for (int j = 0; j < this.buckets.Length; j++)
		{
			this.buckets[j] = -1;
		}
	}

	// Token: 0x06000B94 RID: 2964 RVA: 0x0006CCB8 File Offset: 0x0006AEB8
	private int HashFun(int key)
	{
		return key;
	}

	// Token: 0x04000E16 RID: 3606
	public short[] values;

	// Token: 0x04000E17 RID: 3607
	public int[] keys;

	// Token: 0x04000E18 RID: 3608
	public int[] next;

	// Token: 0x04000E19 RID: 3609
	public int[] buckets;

	// Token: 0x04000E1A RID: 3610
	public int entryCount;

	// Token: 0x04000E1B RID: 3611
	protected int capacity;

	// Token: 0x04000E1C RID: 3612
	protected int deletedInd = -1;

	// Token: 0x04000E1D RID: 3613
	protected int unfilledEntries;
}
