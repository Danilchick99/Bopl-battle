using System;

// Token: 0x0200014A RID: 330
public class HashMap_int
{
	// Token: 0x06000B95 RID: 2965 RVA: 0x0006CCBC File Offset: 0x0006AEBC
	public void CopyTo(HashMap_int recepient)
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

	// Token: 0x06000B96 RID: 2966 RVA: 0x0006CD58 File Offset: 0x0006AF58
	public HashMap_int(int capacity, int bucketCount)
	{
		this.capacity = capacity;
		this.values = new int[capacity];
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

	// Token: 0x06000B97 RID: 2967 RVA: 0x0006CDD4 File Offset: 0x0006AFD4
	public void Add(int key, int value)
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

	// Token: 0x06000B98 RID: 2968 RVA: 0x0006CE93 File Offset: 0x0006B093
	public bool ContainsKey(int key)
	{
		return this.GetIndex(key) < 0;
	}

	// Token: 0x06000B99 RID: 2969 RVA: 0x0006CEA0 File Offset: 0x0006B0A0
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

	// Token: 0x06000B9A RID: 2970 RVA: 0x0006CEEC File Offset: 0x0006B0EC
	public bool TryGetValue(int key, out int value)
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

	// Token: 0x06000B9B RID: 2971 RVA: 0x0006CF18 File Offset: 0x0006B118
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

	// Token: 0x06000B9C RID: 2972 RVA: 0x0006CFC8 File Offset: 0x0006B1C8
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

	// Token: 0x06000B9D RID: 2973 RVA: 0x0006D044 File Offset: 0x0006B244
	private int HashFun(int key)
	{
		return key;
	}

	// Token: 0x04000E1E RID: 3614
	public int[] values;

	// Token: 0x04000E1F RID: 3615
	public int[] keys;

	// Token: 0x04000E20 RID: 3616
	public int[] next;

	// Token: 0x04000E21 RID: 3617
	public int[] buckets;

	// Token: 0x04000E22 RID: 3618
	public int entryCount;

	// Token: 0x04000E23 RID: 3619
	protected int capacity;

	// Token: 0x04000E24 RID: 3620
	protected int deletedInd = -1;

	// Token: 0x04000E25 RID: 3621
	protected int unfilledEntries;
}
