using System;
using System.Collections.Generic;

// Token: 0x02001467 RID: 5223
public class LongSetGroups
{
	// Token: 0x17001363 RID: 4963
	// (get) Token: 0x0600A397 RID: 41879 RVA: 0x003D6217 File Offset: 0x003D4417
	public IReadOnlyCollection<LongSetGroups.Group> Groups
	{
		get
		{
			return this.groups;
		}
	}

	// Token: 0x17001364 RID: 4964
	// (get) Token: 0x0600A398 RID: 41880 RVA: 0x003D621F File Offset: 0x003D441F
	public int Count
	{
		get
		{
			return this.groups.Count;
		}
	}

	// Token: 0x17001365 RID: 4965
	// (get) Token: 0x0600A399 RID: 41881 RVA: 0x003D622C File Offset: 0x003D442C
	public int GroupedLongsCount
	{
		get
		{
			return this.groupsByLongKey.Count;
		}
	}

	// Token: 0x0600A39A RID: 41882 RVA: 0x003D623C File Offset: 0x003D443C
	public LongSetGroups.Group MergeOrCreateGroup(HashSetLong longsToGroup)
	{
		LongSetGroups.Group group = null;
		foreach (long num in longsToGroup)
		{
			LongSetGroups.Group group2;
			if (this.groupsByLongKey.TryGetValue(num, out group2))
			{
				if (group == null)
				{
					group = group2;
				}
				else if (group != group2)
				{
					group.MergeFrom(group2);
					this.groups.Remove(group2);
					foreach (long num2 in group2.Keys)
					{
						this.groupsByLongKey[num2] = group;
					}
				}
			}
		}
		if (group == null)
		{
			group = new LongSetGroups.Group();
			group.AddSet(new HashSetLong(longsToGroup));
			this.groups.Add(group);
		}
		else
		{
			group.AddSet(new HashSetLong(longsToGroup));
		}
		foreach (long num3 in longsToGroup)
		{
			this.groupsByLongKey[num3] = group;
		}
		return group;
	}

	// Token: 0x0600A39B RID: 41883 RVA: 0x003D6374 File Offset: 0x003D4574
	public void RemoveGroupedKeys(HashSetLong keys)
	{
		List<HashSetLong> list = new List<HashSetLong>();
		for (int i = this.groups.Count - 1; i >= 0; i--)
		{
			LongSetGroups.Group group = this.groups[i];
			if (group.RemoveSet(keys, list))
			{
				foreach (long num in keys)
				{
					if (!group.Contains(num))
					{
						this.groupsByLongKey.Remove(num);
					}
				}
				foreach (HashSetLong hashSetLong in list)
				{
					foreach (long num2 in hashSetLong)
					{
						this.groupsByLongKey.Remove(num2);
					}
				}
				if (group.Count == 0)
				{
					this.groups.RemoveAt(i);
				}
			}
		}
		foreach (HashSetLong hashSetLong2 in list)
		{
			this.MergeOrCreateGroup(hashSetLong2);
		}
	}

	// Token: 0x0600A39C RID: 41884 RVA: 0x003D64E4 File Offset: 0x003D46E4
	public bool TryGetGroup(long key, out LongSetGroups.Group group)
	{
		return this.groupsByLongKey.TryGetValue(key, out group);
	}

	// Token: 0x0600A39D RID: 41885 RVA: 0x003D64F3 File Offset: 0x003D46F3
	public void Clear()
	{
		this.groupsByLongKey.Clear();
		this.groups.Clear();
	}

	// Token: 0x04007ACF RID: 31439
	[PublicizedFrom(EAccessModifier.Private)]
	public List<LongSetGroups.Group> groups = new List<LongSetGroups.Group>();

	// Token: 0x04007AD0 RID: 31440
	[PublicizedFrom(EAccessModifier.Private)]
	public Dictionary<long, LongSetGroups.Group> groupsByLongKey = new Dictionary<long, LongSetGroups.Group>();

	// Token: 0x02001468 RID: 5224
	public class Group
	{
		// Token: 0x17001366 RID: 4966
		// (get) Token: 0x0600A39F RID: 41887 RVA: 0x003D6529 File Offset: 0x003D4729
		public IEnumerable<long> Keys
		{
			get
			{
				return this.keys;
			}
		}

		// Token: 0x17001367 RID: 4967
		// (get) Token: 0x0600A3A0 RID: 41888 RVA: 0x003D6531 File Offset: 0x003D4731
		public IEnumerable<HashSetLong> Sets
		{
			get
			{
				return this.sets;
			}
		}

		// Token: 0x17001368 RID: 4968
		// (get) Token: 0x0600A3A1 RID: 41889 RVA: 0x003D6539 File Offset: 0x003D4739
		public int Count
		{
			get
			{
				return this.keys.Count;
			}
		}

		// Token: 0x0600A3A2 RID: 41890 RVA: 0x003D6546 File Offset: 0x003D4746
		public void AddSet(HashSetLong addSet)
		{
			this.sets.Add(addSet);
			this.keys.UnionWith(addSet);
		}

		// Token: 0x0600A3A3 RID: 41891 RVA: 0x003D6560 File Offset: 0x003D4760
		public bool RemoveSet(HashSetLong removeSet, List<HashSetLong> orphanedSets)
		{
			bool flag = false;
			for (int i = this.sets.Count - 1; i >= 0; i--)
			{
				if (this.sets[i].SetEquals(removeSet))
				{
					this.sets.RemoveAt(i);
					flag = true;
					break;
				}
			}
			if (flag)
			{
				if (this.sets.Count > 1)
				{
					HashSetLong hashSetLong = this.sets[this.sets.Count - 1];
					for (int j = this.sets.Count - 2; j >= 0; j--)
					{
						HashSetLong hashSetLong2 = this.sets[j];
						if (!hashSetLong.Overlaps(hashSetLong2))
						{
							orphanedSets.Add(hashSetLong2);
							this.sets.RemoveAt(j);
						}
					}
				}
				this.keys.Clear();
				foreach (HashSetLong hashSetLong3 in this.sets)
				{
					this.keys.UnionWith(hashSetLong3);
				}
			}
			return flag;
		}

		// Token: 0x0600A3A4 RID: 41892 RVA: 0x003D6678 File Offset: 0x003D4878
		public bool Contains(long key)
		{
			return this.keys.Contains(key);
		}

		// Token: 0x0600A3A5 RID: 41893 RVA: 0x003D6688 File Offset: 0x003D4888
		public void MergeFrom(LongSetGroups.Group other)
		{
			foreach (HashSetLong hashSetLong in other.sets)
			{
				bool flag = false;
				using (List<HashSetLong>.Enumerator enumerator2 = this.sets.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.SetEquals(hashSetLong))
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					this.sets.Add(hashSetLong);
					this.keys.UnionWith(hashSetLong);
				}
			}
		}

		// Token: 0x04007AD1 RID: 31441
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly HashSetLong keys = new HashSetLong();

		// Token: 0x04007AD2 RID: 31442
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly List<HashSetLong> sets = new List<HashSetLong>();
	}
}
