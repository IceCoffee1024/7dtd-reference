using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x02000A81 RID: 2689
public class DeletedSignStore
{
	// Token: 0x170008DB RID: 2267
	// (get) Token: 0x060050EC RID: 20716 RVA: 0x001F0F5B File Offset: 0x001EF15B
	public bool Overflowed
	{
		get
		{
			return this.overflowed;
		}
	}

	// Token: 0x170008DC RID: 2268
	// (get) Token: 0x060050ED RID: 20717 RVA: 0x001F0F63 File Offset: 0x001EF163
	public int Count
	{
		get
		{
			return this.deletedSignIds.Count;
		}
	}

	// Token: 0x060050EE RID: 20718 RVA: 0x001F0F70 File Offset: 0x001EF170
	[PublicizedFrom(EAccessModifier.Private)]
	public static string GetStorePath()
	{
		return GameIO.GetSaveGameDir() + "/deletedSigns.dat";
	}

	// Token: 0x060050EF RID: 20719 RVA: 0x001F0F81 File Offset: 0x001EF181
	public bool IsDeleted(GlobalSignId signId)
	{
		if (this.overflowed)
		{
			return SignDataManager.IsPlayerLibraryId(signId.libraryId);
		}
		return this.deletedSignIds.Contains(signId);
	}

	// Token: 0x060050F0 RID: 20720 RVA: 0x001F0FA4 File Offset: 0x001EF1A4
	public void Add(GlobalSignId signId)
	{
		if (this.overflowed)
		{
			return;
		}
		if (!this.deletedSignIds.Add(signId))
		{
			return;
		}
		this.dirty = true;
		if (this.deletedSignIds.Count >= 10000)
		{
			this.overflowed = true;
			this.deletedSignIds.Clear();
			Log.Warning(string.Format("[DeletedSignStore] Reached the cap of {0} deleted sign records. From now on any missing player-made ", 10000) + "signs will be treated as deliberately deleted and silently replaced with the default sign instead of logging an error.");
		}
	}

	// Token: 0x060050F1 RID: 20721 RVA: 0x001F1017 File Offset: 0x001EF217
	public void Remove(GlobalSignId signId)
	{
		if (this.deletedSignIds.Remove(signId))
		{
			this.dirty = true;
		}
	}

	// Token: 0x060050F2 RID: 20722 RVA: 0x001F1030 File Offset: 0x001EF230
	public void PruneExistingSigns(SignDataManager manager)
	{
		List<GlobalSignId> list = null;
		foreach (GlobalSignId globalSignId in this.deletedSignIds)
		{
			SignData signData;
			if (manager.TryGetSignData(globalSignId, out signData))
			{
				if (list == null)
				{
					list = new List<GlobalSignId>();
				}
				list.Add(globalSignId);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (GlobalSignId globalSignId2 in list)
		{
			this.deletedSignIds.Remove(globalSignId2);
			this.dirty = true;
			Log.Warning(string.Format("[DeletedSignStore] Dropped a stale deletion record for sign '{0}'; the sign exists.", globalSignId2));
		}
	}

	// Token: 0x060050F3 RID: 20723 RVA: 0x001F1100 File Offset: 0x001EF300
	public void Load()
	{
		this.deletedSignIds.Clear();
		this.overflowed = false;
		this.dirty = false;
		string storePath = DeletedSignStore.GetStorePath();
		if (this.TryReadFile(storePath))
		{
			return;
		}
		string text = storePath + ".bak";
		if (SdFile.Exists(text))
		{
			Log.Warning(string.Concat(new string[] { "[DeletedSignStore] Could not use '", storePath, "'; falling back to backup '", text, "'." }));
			if (this.TryReadFile(text))
			{
				this.dirty = true;
				return;
			}
		}
	}

	// Token: 0x060050F4 RID: 20724 RVA: 0x001F118B File Offset: 0x001EF38B
	public void Update()
	{
		this.CheckCompletedWrite();
		if (this.dirty && this.writeTask == null)
		{
			this.BeginWrite(false);
		}
	}

	// Token: 0x060050F5 RID: 20725 RVA: 0x001F11AA File Offset: 0x001EF3AA
	public void Flush()
	{
		if (this.writeTask != null)
		{
			this.writeTask.WaitForEnd();
			ThreadManager.ReleaseTaskInfo(this.writeTask);
			this.writeTask = null;
		}
		if (this.dirty)
		{
			this.BeginWrite(true);
		}
	}

	// Token: 0x060050F6 RID: 20726 RVA: 0x001F11E0 File Offset: 0x001EF3E0
	[PublicizedFrom(EAccessModifier.Private)]
	public void CheckCompletedWrite()
	{
		if (this.writeTask == null)
		{
			return;
		}
		if (this.writeTask.evStopped == null || this.writeTask.evStopped.WaitOne(0))
		{
			ThreadManager.ReleaseTaskInfo(this.writeTask);
			this.writeTask = null;
		}
	}

	// Token: 0x060050F7 RID: 20727 RVA: 0x001F1220 File Offset: 0x001EF420
	[PublicizedFrom(EAccessModifier.Private)]
	public void BeginWrite(bool waitForCompletion)
	{
		this.dirty = false;
		PooledExpandableMemoryStream pooledExpandableMemoryStream = MemoryPools.poolMemoryStream.AllocSync(true);
		try
		{
			this.BuildImage(pooledExpandableMemoryStream);
		}
		catch (Exception ex)
		{
			Log.Error(string.Format("[DeletedSignStore] Failed to build store image: {0}", ex));
			MemoryPools.poolMemoryStream.FreeSync(pooledExpandableMemoryStream);
			return;
		}
		if (waitForCompletion)
		{
			DeletedSignStore.WriteImage(pooledExpandableMemoryStream);
			return;
		}
		this.writeTask = ThreadManager.AddSingleTask(delegate(ThreadManager.TaskInfo _taskInfo)
		{
			DeletedSignStore.WriteImage((PooledExpandableMemoryStream)_taskInfo.parameter);
		}, pooledExpandableMemoryStream, null, true);
	}

	// Token: 0x060050F8 RID: 20728 RVA: 0x001F12B0 File Offset: 0x001EF4B0
	[PublicizedFrom(EAccessModifier.Private)]
	public void BuildImage(PooledExpandableMemoryStream image)
	{
		SignStoreIO.BeginImage(image);
		using (PooledBinaryWriter pooledBinaryWriter = MemoryPools.poolBinaryWriter.AllocSync(false))
		{
			pooledBinaryWriter.SetBaseStream(image);
			foreach (GlobalSignId globalSignId in this.deletedSignIds)
			{
				globalSignId.ToStream(pooledBinaryWriter);
			}
		}
		SignStoreIO.FinalizeImage(image, 1313297220U, 1, this.deletedSignIds.Count, this.overflowed ? 1 : 0);
	}

	// Token: 0x060050F9 RID: 20729 RVA: 0x001F1358 File Offset: 0x001EF558
	[PublicizedFrom(EAccessModifier.Private)]
	public static void WriteImage(PooledExpandableMemoryStream image)
	{
		try
		{
			SignStoreIO.WriteWithBackup(DeletedSignStore.GetStorePath(), image);
		}
		catch (Exception ex)
		{
			Log.Error(string.Format("[DeletedSignStore] Failed to write store: {0}", ex));
		}
		finally
		{
			MemoryPools.poolMemoryStream.FreeSync(image);
		}
	}

	// Token: 0x060050FA RID: 20730 RVA: 0x001F13B0 File Offset: 0x001EF5B0
	[PublicizedFrom(EAccessModifier.Private)]
	public bool TryReadFile(string path)
	{
		byte[] array;
		if (!SignStoreIO.TryReadAllBytes("[DeletedSignStore]", path, out array))
		{
			return false;
		}
		if (!this.TryParseImage(path, array))
		{
			this.deletedSignIds.Clear();
			this.overflowed = false;
			return false;
		}
		return true;
	}

	// Token: 0x060050FB RID: 20731 RVA: 0x001F13F0 File Offset: 0x001EF5F0
	[PublicizedFrom(EAccessModifier.Private)]
	public bool TryParseImage(string path, byte[] image)
	{
		int num;
		int num2;
		byte b;
		if (!SignStoreIO.TryValidateHeader("[DeletedSignStore]", path, image, 1313297220U, 1, 1, out num, out num2, out b))
		{
			return false;
		}
		try
		{
			using (PooledBinaryReader pooledBinaryReader = MemoryPools.poolBinaryReader.AllocSync(false))
			{
				using (MemoryStream memoryStream = new MemoryStream(image))
				{
					memoryStream.Position = 32L;
					pooledBinaryReader.SetBaseStream(memoryStream);
					for (int i = 0; i < num2; i++)
					{
						this.deletedSignIds.Add(GlobalSignId.FromStream(pooledBinaryReader));
					}
					if (memoryStream.Position != (long)image.Length)
					{
						Log.Warning(string.Format("{0} Ignoring '{1}': {2} trailing byte(s) after {3} record(s).", new object[]
						{
							"[DeletedSignStore]",
							path,
							(long)image.Length - memoryStream.Position,
							num2
						}));
						return false;
					}
				}
			}
		}
		catch (Exception ex)
		{
			Log.Warning("[DeletedSignStore] Ignoring '" + path + "': " + ex.Message);
			return false;
		}
		this.overflowed = (b & 1) > 0;
		if (this.overflowed && this.deletedSignIds.Count > 0)
		{
			Log.Warning("[DeletedSignStore] Unexpected case whilst parsing '" + path + "': overflowed flag has been set but the store still contains entries. Clearing entries now.");
			this.deletedSignIds.Clear();
		}
		return true;
	}

	// Token: 0x04003E64 RID: 15972
	[PublicizedFrom(EAccessModifier.Private)]
	public const uint kMagic = 1313297220U;

	// Token: 0x04003E65 RID: 15973
	[PublicizedFrom(EAccessModifier.Private)]
	public const byte kFlagOverflowed = 1;

	// Token: 0x04003E66 RID: 15974
	[PublicizedFrom(EAccessModifier.Private)]
	public const string cLogTag = "[DeletedSignStore]";

	// Token: 0x04003E67 RID: 15975
	public const int CurrentVersion = 1;

	// Token: 0x04003E68 RID: 15976
	public const int MinReadableVersion = 1;

	// Token: 0x04003E69 RID: 15977
	public const int cMaxDeletedSigns = 10000;

	// Token: 0x04003E6A RID: 15978
	[PublicizedFrom(EAccessModifier.Private)]
	public const string cFileName = "deletedSigns.dat";

	// Token: 0x04003E6B RID: 15979
	[PublicizedFrom(EAccessModifier.Private)]
	public const string cBackupExt = ".bak";

	// Token: 0x04003E6C RID: 15980
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly HashSet<GlobalSignId> deletedSignIds = new HashSet<GlobalSignId>();

	// Token: 0x04003E6D RID: 15981
	[PublicizedFrom(EAccessModifier.Private)]
	public bool overflowed;

	// Token: 0x04003E6E RID: 15982
	[PublicizedFrom(EAccessModifier.Private)]
	public bool dirty;

	// Token: 0x04003E6F RID: 15983
	[PublicizedFrom(EAccessModifier.Private)]
	public ThreadManager.TaskInfo writeTask;
}
