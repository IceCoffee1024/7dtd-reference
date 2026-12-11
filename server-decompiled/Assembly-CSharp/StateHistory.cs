using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

// Token: 0x020014E2 RID: 5346
public sealed class StateHistory<T> : IEnumerable<T>, IEnumerable
{
	// Token: 0x0600A72C RID: 42796 RVA: 0x003E4F1C File Offset: 0x003E311C
	public StateHistory(int max, bool preventConsecutiveDuplicates = false, bool preventDuplicates = false)
	{
		this.m_states = new T[max];
		this.m_statesSet = (preventDuplicates ? new HashSet<T>() : null);
		this.m_preventConsecutiveDuplicates = preventConsecutiveDuplicates;
		this.m_preventDuplicates = preventDuplicates;
		this.m_index = -1;
		this.m_size = 0;
	}

	// Token: 0x170013DC RID: 5084
	// (get) Token: 0x0600A72D RID: 42797 RVA: 0x003E4F68 File Offset: 0x003E3168
	public T Current
	{
		get
		{
			if (this.m_size <= 0)
			{
				return default(T);
			}
			return this.m_states[this.m_index];
		}
	}

	// Token: 0x170013DD RID: 5085
	// (get) Token: 0x0600A72E RID: 42798 RVA: 0x003E4F99 File Offset: 0x003E3199
	public int Length
	{
		get
		{
			return this.m_size;
		}
	}

	// Token: 0x0600A72F RID: 42799 RVA: 0x003E4FA4 File Offset: 0x003E31A4
	public void Add(T state)
	{
		if (this.m_preventDuplicates && this.m_statesSet.Contains(state))
		{
			return;
		}
		if (this.m_preventConsecutiveDuplicates && this.m_size > 0 && EqualityComparer<T>.Default.Equals(this.m_states[this.m_index], state))
		{
			return;
		}
		if (this.m_size < this.m_states.Length)
		{
			this.m_size++;
		}
		this.m_index++;
		if (this.m_index >= this.m_size)
		{
			this.m_index = 0;
		}
		HashSet<T> statesSet = this.m_statesSet;
		if (statesSet != null)
		{
			statesSet.Remove(this.m_states[this.m_index]);
		}
		this.m_states[this.m_index] = state;
		HashSet<T> statesSet2 = this.m_statesSet;
		if (statesSet2 == null)
		{
			return;
		}
		statesSet2.Add(state);
	}

	// Token: 0x0600A730 RID: 42800 RVA: 0x003E5080 File Offset: 0x003E3280
	public void Clear()
	{
		for (int i = 0; i < this.m_states.Length; i++)
		{
			this.m_states[i] = default(T);
		}
		HashSet<T> statesSet = this.m_statesSet;
		if (statesSet != null)
		{
			statesSet.Clear();
		}
		this.m_index = -1;
		this.m_size = 0;
	}

	// Token: 0x0600A731 RID: 42801 RVA: 0x003E50D4 File Offset: 0x003E32D4
	public IEnumerator<T> GetEnumerator()
	{
		int num2;
		for (int i = 0; i < this.m_size; i = num2 + 1)
		{
			int num = this.m_index - i;
			if (num < 0)
			{
				num += this.m_size;
			}
			yield return this.m_states[num];
			num2 = i;
		}
		yield break;
	}

	// Token: 0x0600A732 RID: 42802 RVA: 0x003E50E3 File Offset: 0x003E32E3
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator System.Collections.IEnumerable.GetEnumerator()
	{
		return this.GetEnumerator();
	}

	// Token: 0x0600A733 RID: 42803 RVA: 0x003E50EC File Offset: 0x003E32EC
	public override string ToString()
	{
		if (this.m_size <= 0)
		{
			return "No State History";
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (T t in this)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(" < ");
			}
			stringBuilder.Append(t);
		}
		return stringBuilder.ToString();
	}

	// Token: 0x04007C76 RID: 31862
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly T[] m_states;

	// Token: 0x04007C77 RID: 31863
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly HashSet<T> m_statesSet;

	// Token: 0x04007C78 RID: 31864
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly bool m_preventConsecutiveDuplicates;

	// Token: 0x04007C79 RID: 31865
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly bool m_preventDuplicates;

	// Token: 0x04007C7A RID: 31866
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_index;

	// Token: 0x04007C7B RID: 31867
	[PublicizedFrom(EAccessModifier.Private)]
	public int m_size;
}
