using System;
using System.Collections.Generic;
using UnityEngine;

namespace AssetManagement
{
	// Token: 0x02001B99 RID: 7065
	public class AssetManagerLifetimed : AssetManager
	{
		// Token: 0x17001A9B RID: 6811
		// (get) Token: 0x0600D38B RID: 54155 RVA: 0x004CC4B0 File Offset: 0x004CA6B0
		public override int ActiveAssetCount
		{
			get
			{
				return this.assets.Count;
			}
		}

		// Token: 0x0600D38C RID: 54156 RVA: 0x004CC4C0 File Offset: 0x004CA6C0
		public AssetManagerLifetimed(int softMax, double timeout, int hardMax = 2147483647)
		{
			if (softMax < 0 || timeout < 0.0 || hardMax < 0)
			{
				throw new ArgumentException(string.Format("Arguments for {0} must be non-negative. {1}: {2}, {3}: {4} {5}: {6}", new object[] { "AssetManagerLifetimed", "softMax", softMax, "timeout", timeout, "hardMax", hardMax }));
			}
			if (softMax > hardMax)
			{
				throw new ArgumentException(string.Format("Invalid asset count limits for {0} {1} must be less than or equal to {2}. {3}: {4}, {5}: {6}", new object[] { "AssetManagerLifetimed", "softMax", "hardMax", "softMax", softMax, "hardMax", hardMax }));
			}
			this.softMax = softMax;
			this.timeout = timeout;
			this.hardMax = hardMax;
		}

		// Token: 0x0600D38D RID: 54157 RVA: 0x004CC5B8 File Offset: 0x004CA7B8
		[PublicizedFrom(EAccessModifier.Internal)]
		public override AssetHandle<T> TrackAsset<T>(string uri, LoadManager.AssetRequestTask<T> loadTask)
		{
			LinkedListNode<AssetManagerLifetimed.Entry> linkedListNode;
			if (!this.uriToEntryMap.TryGetValue(uri, out linkedListNode))
			{
				AssetManagerLifetimed.Entry entry = new AssetManagerLifetimed.Entry(uri, loadTask.GetHandle());
				linkedListNode = this.assets.AddLast(entry);
				this.uriToEntryMap.Add(uri, linkedListNode);
			}
			else
			{
				AssetManagerLifetimed.Entry value = linkedListNode.Value;
				value.UsageCount++;
				linkedListNode.Value = value;
			}
			return new AssetHandle<T>(this, uri, loadTask);
		}

		// Token: 0x0600D38E RID: 54158 RVA: 0x004CC624 File Offset: 0x004CA824
		[PublicizedFrom(EAccessModifier.Internal)]
		public override InstanceHandle<T> TrackInstance<T>(string uri, T instance)
		{
			LinkedListNode<AssetManagerLifetimed.Entry> linkedListNode;
			if (!this.uriToEntryMap.TryGetValue(uri, out linkedListNode))
			{
				throw new Exception("Expected uri to be referenced when tracking an instance");
			}
			AssetManagerLifetimed.Entry value = linkedListNode.Value;
			value.UsageCount++;
			linkedListNode.Value = value;
			return new InstanceHandle<T>(this, uri, instance);
		}

		// Token: 0x0600D38F RID: 54159 RVA: 0x004CC670 File Offset: 0x004CA870
		[PublicizedFrom(EAccessModifier.Internal)]
		public override void Release(string uri)
		{
			LinkedListNode<AssetManagerLifetimed.Entry> linkedListNode;
			if (!this.uriToEntryMap.TryGetValue(uri, out linkedListNode))
			{
				return;
			}
			AssetManagerLifetimed.Entry value = linkedListNode.Value;
			value.UsageCount--;
			if (value.UsageCount == 0)
			{
				value.DereferencedTime = Time.timeSinceLevelLoadAsDouble;
				this.assets.Remove(linkedListNode);
				this.assets.AddFirst(linkedListNode);
			}
			linkedListNode.Value = value;
		}

		// Token: 0x0600D390 RID: 54160 RVA: 0x004CC6D4 File Offset: 0x004CA8D4
		public void Update()
		{
			if (this.assets.Count < this.softMax)
			{
				return;
			}
			while (this.assets.Count > this.hardMax)
			{
				AssetManagerLifetimed.Entry value = this.assets.First.Value;
				if (value.UsageCount != 0)
				{
					IL_00C2:
					while (this.assets.Count > this.softMax)
					{
						AssetManagerLifetimed.Entry value2 = this.assets.First.Value;
						if (value2.UsageCount != 0 || Time.timeSinceLevelLoadAsDouble - value2.DereferencedTime < this.timeout)
						{
							break;
						}
						this.uriToEntryMap.Remove(value2.Uri);
						value2.Handle.Release();
						this.assets.RemoveFirst();
					}
					return;
				}
				this.uriToEntryMap.Remove(value.Uri);
				value.Handle.Release();
				this.assets.RemoveFirst();
			}
			goto IL_00C2;
		}

		// Token: 0x0600D391 RID: 54161 RVA: 0x004CC7B8 File Offset: 0x004CA9B8
		public override void Cleanup()
		{
			foreach (AssetManagerLifetimed.Entry entry in this.assets)
			{
				entry.Handle.Release();
			}
			this.assets.Clear();
			this.uriToEntryMap.Clear();
		}

		// Token: 0x0400A10A RID: 41226
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly int softMax;

		// Token: 0x0400A10B RID: 41227
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly int hardMax;

		// Token: 0x0400A10C RID: 41228
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly double timeout;

		// Token: 0x0400A10D RID: 41229
		[PublicizedFrom(EAccessModifier.Private)]
		public LinkedList<AssetManagerLifetimed.Entry> assets = new LinkedList<AssetManagerLifetimed.Entry>();

		// Token: 0x0400A10E RID: 41230
		[PublicizedFrom(EAccessModifier.Private)]
		public Dictionary<string, LinkedListNode<AssetManagerLifetimed.Entry>> uriToEntryMap = new Dictionary<string, LinkedListNode<AssetManagerLifetimed.Entry>>();

		// Token: 0x02001B9A RID: 7066
		[PublicizedFrom(EAccessModifier.Private)]
		public struct Entry
		{
			// Token: 0x0600D392 RID: 54162 RVA: 0x004CC824 File Offset: 0x004CAA24
			public Entry(string uri, LoadManager.IAssetHandle handle)
			{
				this.Uri = uri;
				this.Handle = handle;
				this.UsageCount = 1;
				this.DereferencedTime = 0.0;
			}

			// Token: 0x0400A10F RID: 41231
			public readonly string Uri;

			// Token: 0x0400A110 RID: 41232
			public readonly LoadManager.IAssetHandle Handle;

			// Token: 0x0400A111 RID: 41233
			public int UsageCount;

			// Token: 0x0400A112 RID: 41234
			public double DereferencedTime;
		}
	}
}
