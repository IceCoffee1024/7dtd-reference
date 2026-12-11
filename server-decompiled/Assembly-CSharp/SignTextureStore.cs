using System;
using System.Collections.Generic;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000AE0 RID: 2784
public sealed class SignTextureStore
{
	// Token: 0x060052E4 RID: 21220 RVA: 0x001FCAB0 File Offset: 0x001FACB0
	public void RebuildPools(IReadOnlyList<SignTextureManager.TierSpec> tiers, Material defaultMat)
	{
		using (SignTextureStore.s_SignTextureManagerRebuildPools.Auto())
		{
			this.Clear();
			this._pools.Clear();
			CommandBuffer commandBuffer = new CommandBuffer
			{
				name = "SignTech_CreateRT"
			};
			long num = 0L;
			for (int i = 0; i < tiers.Count; i++)
			{
				SignTextureManager.TierSpec tierSpec = tiers[i];
				SignTextureStore.Pool pool = new SignTextureStore.Pool();
				pool.Resolution = tierSpec.Resolution;
				this._pools.Add(pool);
				int totalCount = tierSpec.TotalCount;
				for (int j = 0; j < totalCount; j++)
				{
					RenderTexture renderTexture = SignTextureStore.CreateRT(tierSpec.Resolution, tierSpec.Resolution, "SignTech_Pool", commandBuffer, defaultMat);
					this.EnqueueFreeRT(i, renderTexture);
					num += (long)(tierSpec.Resolution * tierSpec.Resolution * 4);
				}
			}
			commandBuffer.Release();
			SignTextureStore.s_TotalTextureMemory.Value = num;
		}
	}

	// Token: 0x060052E5 RID: 21221 RVA: 0x001FCBC0 File Offset: 0x001FADC0
	public void BeginFrameMarkAllNotInUse()
	{
		using (SignTextureStore.s_SignTextureManagerMarkUnused.Auto())
		{
			foreach (KeyValuePair<GlobalSignId, SignTextureStore.Entry> keyValuePair in this._entries)
			{
				keyValuePair.Value.InUse.Clear();
			}
		}
	}

	// Token: 0x060052E6 RID: 21222 RVA: 0x001FCC48 File Offset: 0x001FAE48
	public bool Has(GlobalSignId signId, int tier)
	{
		bool flag;
		using (SignTextureStore.s_SignTextureManagerHas.Auto())
		{
			SignTextureStore.Entry entry;
			if (this._entries.TryGetValue(signId, out entry))
			{
				flag = entry.TierToRT.ContainsKey(tier);
			}
			else
			{
				flag = false;
			}
		}
		return flag;
	}

	// Token: 0x060052E7 RID: 21223 RVA: 0x001FCCA8 File Offset: 0x001FAEA8
	public void MarkInUse(GlobalSignId signId, int tier)
	{
		using (SignTextureStore.s_SignTextureManagerMarkUsed.Auto())
		{
			SignTextureStore.Entry entry;
			if (this._entries.TryGetValue(signId, out entry))
			{
				entry.InUse.Add(tier);
				RenderTexture renderTexture;
				if (entry.TierToRT.TryGetValue(tier, out renderTexture) && !(renderTexture == null))
				{
					if (tier < this._pools.Count)
					{
						this._pools[tier].TryRemove(renderTexture);
					}
				}
			}
		}
	}

	// Token: 0x060052E8 RID: 21224 RVA: 0x001FCD3C File Offset: 0x001FAF3C
	public RenderTexture Get(GlobalSignId signId, int tier)
	{
		RenderTexture renderTexture2;
		using (SignTextureStore.s_SignTextureManagerGet.Auto())
		{
			SignTextureStore.Entry entry;
			RenderTexture renderTexture;
			if (this._entries.TryGetValue(signId, out entry) && entry.TierToRT.TryGetValue(tier, out renderTexture))
			{
				renderTexture2 = renderTexture;
			}
			else
			{
				renderTexture2 = null;
			}
		}
		return renderTexture2;
	}

	// Token: 0x060052E9 RID: 21225 RVA: 0x001FCDA4 File Offset: 0x001FAFA4
	public RenderTexture GetBestUpToTier(GlobalSignId signId, int maxTier)
	{
		RenderTexture renderTexture;
		using (SignTextureStore.s_SignTextureManagerGetBestUpToTier.Auto())
		{
			SignTextureStore.Entry entry;
			if (!this._entries.TryGetValue(signId, out entry))
			{
				renderTexture = null;
			}
			else
			{
				int num = -1;
				RenderTexture renderTexture2 = null;
				foreach (KeyValuePair<int, RenderTexture> keyValuePair in entry.TierToRT)
				{
					int key = keyValuePair.Key;
					if (key <= maxTier && key > num)
					{
						num = key;
						renderTexture2 = keyValuePair.Value;
					}
				}
				renderTexture = renderTexture2;
			}
		}
		return renderTexture;
	}

	// Token: 0x060052EA RID: 21226 RVA: 0x001FCE5C File Offset: 0x001FB05C
	public RenderTexture AcquireForBake(int tier)
	{
		RenderTexture renderTexture;
		using (SignTextureStore.s_SignTextureManagerAcquireForBake.Auto())
		{
			RenderTexture renderTexture2;
			if (tier >= this._pools.Count)
			{
				renderTexture = null;
			}
			else if (!this._pools[tier].TryUnpool(out renderTexture2))
			{
				renderTexture = null;
			}
			else
			{
				SignTextureStore.RtOwner rtOwner;
				if (this._ownerByRT.TryGetValue(renderTexture2, out rtOwner))
				{
					SignTextureStore.Entry entry;
					RenderTexture renderTexture3;
					if (this._entries.TryGetValue(rtOwner.SignId, out entry) && entry.TierToRT.TryGetValue(rtOwner.Tier, out renderTexture3) && renderTexture3 == renderTexture2)
					{
						entry.TierToRT.Remove(rtOwner.Tier);
					}
					this._ownerByRT.Remove(renderTexture2);
				}
				renderTexture = renderTexture2;
			}
		}
		return renderTexture;
	}

	// Token: 0x060052EB RID: 21227 RVA: 0x001FCF2C File Offset: 0x001FB12C
	public void SetBaked(GlobalSignId signId, int tier, RenderTexture rt)
	{
		using (SignTextureStore.s_SignTextureManagerSetBaked.Auto())
		{
			if (!(rt == null))
			{
				SignTextureStore.Entry entry;
				if (!this._entries.TryGetValue(signId, out entry))
				{
					entry = new SignTextureStore.Entry();
					this._entries.Add(signId, entry);
				}
				entry.TierToRT[tier] = rt;
				entry.InUse.Add(tier);
				this._ownerByRT[rt] = new SignTextureStore.RtOwner(signId, tier);
			}
		}
	}

	// Token: 0x060052EC RID: 21228 RVA: 0x001FCFC4 File Offset: 0x001FB1C4
	public void InvalidateSign(GlobalSignId signId)
	{
		using (SignTextureStore.s_SignTextureManagerInvalidateSign.Auto())
		{
			SignTextureStore.Entry entry;
			if (this._entries.TryGetValue(signId, out entry))
			{
				foreach (KeyValuePair<int, RenderTexture> keyValuePair in entry.TierToRT)
				{
					int key = keyValuePair.Key;
					RenderTexture value = keyValuePair.Value;
					if (!(value == null))
					{
						if (key < this._pools.Count)
						{
							this._pools[key].TryRemove(value);
						}
						this._ownerByRT.Remove(value);
						this.EnqueueFreeRT(key, value);
					}
				}
				this._entries.Remove(signId);
			}
		}
	}

	// Token: 0x060052ED RID: 21229 RVA: 0x001FD0B8 File Offset: 0x001FB2B8
	public void EvictUnused()
	{
		using (SignTextureStore.s_SignTextureManagerEvictUnused.Auto())
		{
			foreach (KeyValuePair<GlobalSignId, SignTextureStore.Entry> keyValuePair in this._entries)
			{
				SignTextureStore.Entry value = keyValuePair.Value;
				foreach (KeyValuePair<int, RenderTexture> keyValuePair2 in value.TierToRT)
				{
					int key = keyValuePair2.Key;
					RenderTexture value2 = keyValuePair2.Value;
					if (value2 != null && !value.InUse.Contains(key))
					{
						this.EnqueueFreeRT(key, value2);
					}
				}
			}
		}
	}

	// Token: 0x060052EE RID: 21230 RVA: 0x001FD1AC File Offset: 0x001FB3AC
	public void Clear()
	{
		using (SignTextureStore.s_SignTextureManagerClear.Auto())
		{
			foreach (KeyValuePair<GlobalSignId, SignTextureStore.Entry> keyValuePair in this._entries)
			{
				foreach (KeyValuePair<int, RenderTexture> keyValuePair2 in keyValuePair.Value.TierToRT)
				{
					this.ReleaseToPool(keyValuePair2.Key, keyValuePair2.Value);
				}
			}
			this._entries.Clear();
			this._ownerByRT.Clear();
			for (int i = 0; i < this._pools.Count; i++)
			{
				this._pools[i].DestroyTexturesAndClear();
			}
			this._pools.Clear();
			this._tiersToRemove.Clear();
			this._signsToRemove.Clear();
			this._bestTierScratch.Clear();
			SignTextureStore.s_TotalTextureMemory.Value = 0L;
		}
	}

	// Token: 0x060052EF RID: 21231 RVA: 0x001FD2F4 File Offset: 0x001FB4F4
	[PublicizedFrom(EAccessModifier.Private)]
	public void ReleaseToPool(int tier, RenderTexture rt)
	{
		using (SignTextureStore.s_SignTextureManagerReleaseToPool.Auto())
		{
			if (!(rt == null))
			{
				if (tier >= this._pools.Count)
				{
					rt.Release();
					global::UnityEngine.Object.DestroyImmediate(rt);
				}
				else
				{
					this.EnqueueFreeRT(tier, rt);
				}
			}
		}
	}

	// Token: 0x060052F0 RID: 21232 RVA: 0x001FD360 File Offset: 0x001FB560
	[PublicizedFrom(EAccessModifier.Private)]
	public void EnqueueFreeRT(int tier, RenderTexture rt)
	{
		using (SignTextureStore.s_SignTextureManagerEnqueueFreeRT.Auto())
		{
			if (!(rt == null))
			{
				if (tier >= this._pools.Count)
				{
					rt.Release();
					global::UnityEngine.Object.DestroyImmediate(rt);
				}
				else
				{
					this._pools[tier].Add(rt);
				}
			}
		}
	}

	// Token: 0x060052F1 RID: 21233 RVA: 0x001FD3D4 File Offset: 0x001FB5D4
	[PublicizedFrom(EAccessModifier.Private)]
	public static RenderTexture CreateRT(int w, int h, string name, CommandBuffer cmd, Material mat)
	{
		RenderTexture renderTexture2;
		using (SignTextureStore.s_SignTextureManagerCreateRT.Auto())
		{
			RenderTexture renderTexture = new RenderTexture(w, h, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
			{
				name = name,
				useMipMap = false,
				autoGenerateMips = false,
				wrapMode = TextureWrapMode.Clamp,
				filterMode = FilterMode.Bilinear,
				antiAliasing = 1
			};
			renderTexture.Create();
			RenderTargetIdentifier renderTargetIdentifier = new RenderTargetIdentifier(renderTexture);
			cmd.Clear();
			cmd.SetRenderTarget(renderTargetIdentifier);
			cmd.ClearRenderTarget(true, true, Color.clear);
			cmd.Blit(BuiltinRenderTextureType.None, renderTargetIdentifier, mat, 0);
			Graphics.ExecuteCommandBuffer(cmd);
			renderTexture2 = renderTexture;
		}
		return renderTexture2;
	}

	// Token: 0x060052F2 RID: 21234 RVA: 0x001FD488 File Offset: 0x001FB688
	public void WriteTextureStoreInfo(StringBuilder sb)
	{
		sb.AppendLine("**************************************************");
		sb.AppendLine(string.Format("TextureStore: Pools ({0})", this._pools.Count));
		sb.AppendLine("**************************************************");
		if (this._pools.Count > 0)
		{
			for (int i = 0; i < this._pools.Count; i++)
			{
				sb.AppendLine();
				sb.AppendLine(string.Format("Pool Tier {0}", i));
				SignTextureStore.Pool pool = this._pools[i];
				if (pool == null)
				{
					sb.AppendLine("\tNULL");
				}
				else
				{
					sb.AppendLine(string.Format("\tResolution: {0}", pool.Resolution));
					sb.AppendLine(string.Format("\tFree Count: {0}", pool.Count));
				}
			}
		}
		else
		{
			sb.AppendLine();
			sb.AppendLine("\tNONE");
		}
		sb.AppendLine();
		sb.AppendLine("**************************************************");
		sb.AppendLine(string.Format("TextureStore: Entries ({0})", this._entries.Count));
		sb.AppendLine("**************************************************");
		Dictionary<int, List<GlobalSignId>> dictionary = new Dictionary<int, List<GlobalSignId>>();
		Dictionary<int, List<GlobalSignId>> dictionary2 = new Dictionary<int, List<GlobalSignId>>();
		foreach (KeyValuePair<GlobalSignId, SignTextureStore.Entry> keyValuePair in this._entries)
		{
			SignTextureStore.Entry value = keyValuePair.Value;
			sb.AppendLine();
			sb.AppendLine(string.Format("{0}", keyValuePair.Key));
			bool flag = false;
			for (int j = 0; j < this._pools.Count; j++)
			{
				if (value.TierToRT.ContainsKey(j))
				{
					flag = true;
					if (value.InUse.Contains(j))
					{
						sb.AppendLine(string.Format("\t{0} (in use)", j));
						List<GlobalSignId> list;
						if (!dictionary.TryGetValue(j, out list))
						{
							list = new List<GlobalSignId>();
							dictionary[j] = list;
						}
						list.Add(keyValuePair.Key);
					}
					else
					{
						sb.AppendLine(string.Format("\t{0} (in reserve)", j));
						List<GlobalSignId> list2;
						if (!dictionary2.TryGetValue(j, out list2))
						{
							list2 = new List<GlobalSignId>();
							dictionary2[j] = list2;
						}
						list2.Add(keyValuePair.Key);
					}
				}
			}
			if (!flag)
			{
				sb.AppendLine("\tNONE");
			}
		}
		sb.AppendLine();
		sb.AppendLine("**************************************************");
		sb.AppendLine("TextureStore: IDs By Tier");
		sb.AppendLine("**************************************************");
		for (int k = 0; k < this._pools.Count; k++)
		{
			sb.AppendLine();
			sb.AppendLine(string.Format("Tier {0}:", k));
			List<GlobalSignId> list3;
			if (!dictionary.TryGetValue(k, out list3))
			{
				sb.AppendLine("\t--- In-Use (Count: 0) ---");
				sb.AppendLine("\tNONE");
			}
			else
			{
				sb.AppendLine(string.Format("\t--- In-Use (Count: {0}) ---", list3.Count));
				foreach (GlobalSignId globalSignId in list3)
				{
					sb.AppendLine(string.Format("\t{0}", globalSignId));
				}
			}
			sb.AppendLine();
			List<GlobalSignId> list4;
			if (!dictionary2.TryGetValue(k, out list4))
			{
				sb.AppendLine("\t--- Pooled (Count: 0) ---");
				sb.AppendLine("\tNONE");
			}
			else
			{
				sb.AppendLine(string.Format("\t--- Pooled (Count: {0}) ---", list4.Count));
				foreach (GlobalSignId globalSignId2 in list4)
				{
					sb.AppendLine(string.Format("\t{0}", globalSignId2));
				}
			}
		}
		sb.AppendLine();
	}

	// Token: 0x04004093 RID: 16531
	public static readonly ProfilerMarker s_SignTextureManagerRebuildPools = new ProfilerMarker("SignTextureManager.SignTextureStore.RebuildPools");

	// Token: 0x04004094 RID: 16532
	public static readonly ProfilerMarker s_SignTextureManagerMarkUnused = new ProfilerMarker("SignTextureManager.SignTextureStore.MarkUnused");

	// Token: 0x04004095 RID: 16533
	public static readonly ProfilerMarker s_SignTextureManagerMarkUsed = new ProfilerMarker("SignTextureManager.SignTextureStore.MarkUsed");

	// Token: 0x04004096 RID: 16534
	public static readonly ProfilerMarker s_SignTextureManagerHas = new ProfilerMarker("SignTextureManager.SignTextureStore.Has");

	// Token: 0x04004097 RID: 16535
	public static readonly ProfilerMarker s_SignTextureManagerGet = new ProfilerMarker("SignTextureManager.SignTextureStore.Get");

	// Token: 0x04004098 RID: 16536
	public static readonly ProfilerMarker s_SignTextureManagerGetBestUpToTier = new ProfilerMarker("SignTextureManager.SignTextureStore.GetBestUpToTier");

	// Token: 0x04004099 RID: 16537
	public static readonly ProfilerMarker s_SignTextureManagerAcquireForBake = new ProfilerMarker("SignTextureManager.SignTextureStore.AcquireForBake");

	// Token: 0x0400409A RID: 16538
	public static readonly ProfilerMarker s_SignTextureManagerSetBaked = new ProfilerMarker("SignTextureManager.SignTextureStore.SetBaked");

	// Token: 0x0400409B RID: 16539
	public static readonly ProfilerMarker s_SignTextureManagerInvalidateSign = new ProfilerMarker("SignTextureManager.SignTextureStore.InvalidateSign");

	// Token: 0x0400409C RID: 16540
	public static readonly ProfilerMarker s_SignTextureManagerEvictUnused = new ProfilerMarker("SignTextureManager.SignTextureStore.EvictUnused");

	// Token: 0x0400409D RID: 16541
	public static readonly ProfilerMarker s_SignTextureManagerClear = new ProfilerMarker("SignTextureManager.SignTextureStore.Clear");

	// Token: 0x0400409E RID: 16542
	public static readonly ProfilerMarker s_SignTextureManagerReleaseToPool = new ProfilerMarker("SignTextureManager.SignTextureStore.ReleaseToPool");

	// Token: 0x0400409F RID: 16543
	public static readonly ProfilerMarker s_SignTextureManagerEnqueueFreeRT = new ProfilerMarker("SignTextureManager.SignTextureStore.EnqueueFreeRT");

	// Token: 0x040040A0 RID: 16544
	public static readonly ProfilerMarker s_SignTextureManagerCreateRT = new ProfilerMarker("SignTextureManager.SignTextureStore.CreateRT");

	// Token: 0x040040A1 RID: 16545
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly ProfilerCounterValue<long> s_TotalTextureMemory = new ProfilerCounterValue<long>(ProfilerCategory.Scripts, "STM Texture Memory", ProfilerMarkerDataUnit.Bytes, ProfilerCounterOptions.FlushOnEndOfFrame);

	// Token: 0x040040A2 RID: 16546
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<SignTextureStore.Pool> _pools = new List<SignTextureStore.Pool>(8);

	// Token: 0x040040A3 RID: 16547
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<GlobalSignId, SignTextureStore.Entry> _entries = new Dictionary<GlobalSignId, SignTextureStore.Entry>(256);

	// Token: 0x040040A4 RID: 16548
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<RenderTexture, SignTextureStore.RtOwner> _ownerByRT = new Dictionary<RenderTexture, SignTextureStore.RtOwner>(512);

	// Token: 0x040040A5 RID: 16549
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<int> _tiersToRemove = new List<int>(8);

	// Token: 0x040040A6 RID: 16550
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<GlobalSignId> _signsToRemove = new List<GlobalSignId>(16);

	// Token: 0x040040A7 RID: 16551
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<int> _bestTierScratch = new List<int>(8);

	// Token: 0x02000AE1 RID: 2785
	[PublicizedFrom(EAccessModifier.Private)]
	public sealed class Pool
	{
		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x060052F5 RID: 21237 RVA: 0x001FDA41 File Offset: 0x001FBC41
		public int Count
		{
			get
			{
				return this.FreeNodes.Count;
			}
		}

		// Token: 0x060052F6 RID: 21238 RVA: 0x001FDA50 File Offset: 0x001FBC50
		public void DestroyTexturesAndClear()
		{
			for (LinkedListNode<RenderTexture> linkedListNode = this.Free.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
			{
				RenderTexture value = linkedListNode.Value;
				if (value != null)
				{
					value.Release();
					global::UnityEngine.Object.DestroyImmediate(value);
				}
			}
			this.Free.Clear();
			this.FreeNodes.Clear();
		}

		// Token: 0x060052F7 RID: 21239 RVA: 0x001FDAA8 File Offset: 0x001FBCA8
		public bool TryRemove(RenderTexture rt)
		{
			LinkedListNode<RenderTexture> linkedListNode;
			if (this.FreeNodes.TryGetValue(rt, out linkedListNode))
			{
				this.Free.Remove(linkedListNode);
				this.FreeNodes.Remove(rt);
				return true;
			}
			return false;
		}

		// Token: 0x060052F8 RID: 21240 RVA: 0x001FDAE4 File Offset: 0x001FBCE4
		public void Add(RenderTexture rt)
		{
			if (this.FreeNodes.ContainsKey(rt))
			{
				return;
			}
			LinkedListNode<RenderTexture> linkedListNode = this.Free.AddLast(rt);
			this.FreeNodes.Add(rt, linkedListNode);
		}

		// Token: 0x060052F9 RID: 21241 RVA: 0x001FDB1C File Offset: 0x001FBD1C
		public bool TryUnpool(out RenderTexture rt)
		{
			LinkedListNode<RenderTexture> first = this.Free.First;
			if (first == null)
			{
				rt = null;
				return false;
			}
			rt = first.Value;
			this.TryRemove(rt);
			return true;
		}

		// Token: 0x040040A8 RID: 16552
		public int Resolution;

		// Token: 0x040040A9 RID: 16553
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly LinkedList<RenderTexture> Free = new LinkedList<RenderTexture>();

		// Token: 0x040040AA RID: 16554
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly Dictionary<RenderTexture, LinkedListNode<RenderTexture>> FreeNodes = new Dictionary<RenderTexture, LinkedListNode<RenderTexture>>(128);
	}

	// Token: 0x02000AE2 RID: 2786
	[PublicizedFrom(EAccessModifier.Private)]
	public sealed class Entry
	{
		// Token: 0x040040AB RID: 16555
		public readonly Dictionary<int, RenderTexture> TierToRT = new Dictionary<int, RenderTexture>(8);

		// Token: 0x040040AC RID: 16556
		public readonly HashSet<int> InUse = new HashSet<int>();
	}

	// Token: 0x02000AE3 RID: 2787
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly struct RtOwner
	{
		// Token: 0x060052FC RID: 21244 RVA: 0x001FDB91 File Offset: 0x001FBD91
		public RtOwner(GlobalSignId signId, int tier)
		{
			this.SignId = signId;
			this.Tier = tier;
		}

		// Token: 0x040040AD RID: 16557
		public readonly GlobalSignId SignId;

		// Token: 0x040040AE RID: 16558
		public readonly int Tier;
	}
}
