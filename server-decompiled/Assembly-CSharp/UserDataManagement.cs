using System;
using System.IO;
using Platform;
using WorldGenerationEngineFinal;

// Token: 0x0200151C RID: 5404
public static class UserDataManagement
{
	// Token: 0x0600A921 RID: 43297 RVA: 0x003F0700 File Offset: 0x003EE900
	[PublicizedFrom(EAccessModifier.Private)]
	public static UserDataManagement.Result MoveWorld(SaveInfoProvider.WorldEntryInfo worldInfo, UserDataStorageType moveToStorageType)
	{
		string worldPath = WorldBuilder.GetWorldPath(moveToStorageType, worldInfo.Name);
		if (SdDirectory.Exists(worldPath))
		{
			Log.Error(string.Concat(new string[]
			{
				"Could not move world from ",
				worldInfo.Location.FullPath,
				" to ",
				worldPath,
				". Directory already exists"
			}));
			return UserDataManagement.Result.TargetAlreadyExists;
		}
		Log.Out(string.Concat(new string[]
		{
			"Moving world ",
			worldInfo.Name,
			" from ",
			worldInfo.Location.FullPath,
			" to ",
			worldPath
		}));
		try
		{
			GameIO.SafeDirectoryMove(worldInfo.Location.FullPath, worldPath);
		}
		catch (Exception ex)
		{
			Log.Exception(ex, "Could not move world: " + ex.Message, "UserDataManagement", new SdtdErrorCodes?(SdtdErrorCodes.WorldMoveError));
			return UserDataManagement.Result.Exception;
		}
		return UserDataManagement.Result.Success;
	}

	// Token: 0x0600A922 RID: 43298 RVA: 0x003F07F4 File Offset: 0x003EE9F4
	[PublicizedFrom(EAccessModifier.Private)]
	public static UserDataManagement.Result MoveSave(string sourceDir, string targetDir)
	{
		if (SdDirectory.Exists(targetDir))
		{
			Log.Error(string.Concat(new string[] { "Could not move save from ", sourceDir, " to ", targetDir, ". Directory already exists" }));
			return UserDataManagement.Result.TargetAlreadyExists;
		}
		Log.Out("Moving save from " + sourceDir + " to " + targetDir);
		try
		{
			GameIO.SafeDirectoryMove(sourceDir, targetDir);
		}
		catch (Exception ex)
		{
			Log.Exception(ex, "Could not move save: " + ex.Message, "UserDataManagement", new SdtdErrorCodes?(SdtdErrorCodes.SaveMoveError));
			return UserDataManagement.Result.Exception;
		}
		return UserDataManagement.Result.Success;
	}

	// Token: 0x0600A923 RID: 43299 RVA: 0x003F0898 File Offset: 0x003EEA98
	[PublicizedFrom(EAccessModifier.Private)]
	public static UserDataManagement.Result CopySave(string sourceDir, string targetDir)
	{
		if (SdDirectory.Exists(targetDir))
		{
			Log.Error(string.Concat(new string[] { "Could not copy save from ", sourceDir, " to ", targetDir, ". Directory already exists" }));
			return UserDataManagement.Result.TargetAlreadyExists;
		}
		Log.Out("Copying save from " + sourceDir + " to " + targetDir);
		try
		{
			GameIO.SafeDirectoryCopy(sourceDir, targetDir);
		}
		catch (Exception ex)
		{
			Log.Exception(ex, "Could not copy save: " + ex.Message, "UserDataManagement", new SdtdErrorCodes?(SdtdErrorCodes.SaveCopyError));
			return UserDataManagement.Result.Exception;
		}
		return UserDataManagement.Result.Success;
	}

	// Token: 0x0600A924 RID: 43300 RVA: 0x003F093C File Offset: 0x003EEB3C
	public static string GetSavePathTarget(SaveInfoProvider.SaveEntryInfo saveInfo, UserDataStorageType storageTarget)
	{
		SaveInfoProvider.WorldEntryInfo worldEntry = saveInfo.WorldEntry;
		if (worldEntry.Type == SaveInfoProvider.RemoteWorldsType)
		{
			return GameIO.GetSaveGameLocalDir(storageTarget, global::System.IO.Path.GetFileName(saveInfo.SaveDir));
		}
		return GameIO.GetSaveGameDir(worldEntry.Name, saveInfo.Name, storageTarget);
	}

	// Token: 0x0600A925 RID: 43301 RVA: 0x003F0988 File Offset: 0x003EEB88
	public static void SetSaveArchived(string saveDir, bool shouldArchive)
	{
		try
		{
			string text = global::System.IO.Path.Combine(saveDir, "archived.flag");
			if (SdFile.Exists(text))
			{
				if (!shouldArchive)
				{
					Log.Out("Unarchiving save by deleting: " + text);
					SdFile.Delete(text);
				}
			}
			else if (shouldArchive)
			{
				Log.Out("Archiving save by creating: " + text);
				using (SdFile.Create(text))
				{
				}
			}
		}
		catch (Exception ex)
		{
			Log.Exception(ex, string.Format("Failed to set archived to {0} for save at {1}", shouldArchive, saveDir), "UserDataManagement", new SdtdErrorCodes?(SdtdErrorCodes.ArchiveSaveError));
		}
	}

	// Token: 0x0600A926 RID: 43302 RVA: 0x003F0A34 File Offset: 0x003EEC34
	public static void SetSaveDataLimit(string saveDir, long reservedBytes)
	{
		try
		{
			string text = global::System.IO.Path.Combine(saveDir, "main.ttw");
			WorldState worldState = new WorldState();
			if (!worldState.Load(text, false, false, false))
			{
				Log.Error(string.Format("Could not update save data limit for {0} to {1}B. WorldState failed to load", saveDir, reservedBytes));
			}
			else if (worldState.saveDataLimit != reservedBytes)
			{
				Log.Out(string.Format("Updating reserved bytes for {0} to {1}", saveDir, reservedBytes));
				worldState.saveDataLimit = reservedBytes;
				if (!worldState.Save(text))
				{
					Log.Error(string.Format("Could not update save data limit for {0} to {1}B. WorldState failed to save", saveDir, reservedBytes));
				}
			}
		}
		catch (Exception ex)
		{
			Log.Exception(ex, string.Format("Failed to set data limit to {0} for save at {1}", reservedBytes, saveDir), "UserDataManagement", new SdtdErrorCodes?(SdtdErrorCodes.SaveDataLimitError));
		}
	}

	// Token: 0x0200151D RID: 5405
	public enum Result
	{
		// Token: 0x04007D8A RID: 32138
		Success,
		// Token: 0x04007D8B RID: 32139
		TargetAlreadyExists,
		// Token: 0x04007D8C RID: 32140
		Exception,
		// Token: 0x04007D8D RID: 32141
		FailedToMoveSaves
	}

	// Token: 0x0200151E RID: 5406
	public struct SaveMoveResultInfo
	{
		// Token: 0x04007D8E RID: 32142
		public UserDataManagement.Result Result;

		// Token: 0x04007D8F RID: 32143
		public string NewSaveDir;
	}

	// Token: 0x0200151F RID: 5407
	public struct SaveCopyResultInfo
	{
		// Token: 0x04007D90 RID: 32144
		public UserDataManagement.Result Result;

		// Token: 0x04007D91 RID: 32145
		public string NewSaveDir;
	}

	// Token: 0x02001520 RID: 5408
	public struct WorldMove
	{
		// Token: 0x17001400 RID: 5120
		// (get) Token: 0x0600A927 RID: 43303 RVA: 0x003F0AF8 File Offset: 0x003EECF8
		public bool IsReady
		{
			get
			{
				return this.worldInfo != null;
			}
		}

		// Token: 0x0600A928 RID: 43304 RVA: 0x003F0B03 File Offset: 0x003EED03
		public WorldMove(SaveInfoProvider.WorldEntryInfo worldInfo, UserDataStorageType moveToStorageType)
		{
			if (!worldInfo.Moveable)
			{
				throw new Exception("Cannot create world move op for non-moveable world");
			}
			this.worldInfo = worldInfo;
			this.moveToStorageType = moveToStorageType;
		}

		// Token: 0x17001401 RID: 5121
		// (get) Token: 0x0600A929 RID: 43305 RVA: 0x003F0B28 File Offset: 0x003EED28
		public int CountOfAssociatedSavesInSameStorage
		{
			get
			{
				int num = 0;
				foreach (SaveInfoProvider.SaveEntryInfo saveEntryInfo in SaveInfoProvider.Instance.SaveEntryInfos)
				{
					if (saveEntryInfo.WorldEntry == this.worldInfo && saveEntryInfo.StorageType == this.worldInfo.Location.StorageType)
					{
						num++;
					}
				}
				return num;
			}
		}

		// Token: 0x0600A92A RID: 43306 RVA: 0x003F0BA0 File Offset: 0x003EEDA0
		public UserDataManagement.Result PerformMove()
		{
			UserDataManagement.Result result = UserDataManagement.MoveWorld(this.worldInfo, this.moveToStorageType);
			if (result == UserDataManagement.Result.Success && !this.moveToStorageType.UsesDataLimit())
			{
				bool flag = true;
				foreach (SaveInfoProvider.SaveEntryInfo saveEntryInfo in SaveInfoProvider.Instance.SaveEntryInfos)
				{
					if (saveEntryInfo.WorldEntry == this.worldInfo && saveEntryInfo.StorageType != this.moveToStorageType)
					{
						string saveGameDir = GameIO.GetSaveGameDir(this.worldInfo.Name, saveEntryInfo.Name, this.moveToStorageType);
						UserDataManagement.Result result2 = UserDataManagement.MoveSave(saveEntryInfo.SaveDir, saveGameDir);
						if (result2 == UserDataManagement.Result.Success)
						{
							UserDataManagement.SetSaveArchived(saveGameDir, false);
						}
						flag &= result2 == UserDataManagement.Result.Success;
					}
				}
				if (!flag)
				{
					result = UserDataManagement.Result.FailedToMoveSaves;
				}
			}
			PathAbstractions.WorldsSearchPaths.InvalidateCache();
			SaveInfoProvider.Instance.SetDirty();
			return result;
		}

		// Token: 0x04007D92 RID: 32146
		public readonly SaveInfoProvider.WorldEntryInfo worldInfo;

		// Token: 0x04007D93 RID: 32147
		public readonly UserDataStorageType moveToStorageType;
	}

	// Token: 0x02001521 RID: 5409
	public struct GameSaveMove
	{
		// Token: 0x17001402 RID: 5122
		// (get) Token: 0x0600A92B RID: 43307 RVA: 0x003F0C8C File Offset: 0x003EEE8C
		public bool IsReady
		{
			get
			{
				return this.saveInfo != null;
			}
		}

		// Token: 0x17001403 RID: 5123
		// (get) Token: 0x0600A92C RID: 43308 RVA: 0x003F0C97 File Offset: 0x003EEE97
		public bool WorldRequiresMoving
		{
			get
			{
				return this.worldInfo.ShouldBeMovedWithSave(this.moveToStorageType);
			}
		}

		// Token: 0x0600A92D RID: 43309 RVA: 0x003F0CAA File Offset: 0x003EEEAA
		public GameSaveMove(SaveInfoProvider.SaveEntryInfo saveInfo, UserDataStorageType moveToStorageType)
		{
			this = new UserDataManagement.GameSaveMove(saveInfo, saveInfo.Name, moveToStorageType);
		}

		// Token: 0x0600A92E RID: 43310 RVA: 0x003F0CBC File Offset: 0x003EEEBC
		public GameSaveMove(SaveInfoProvider.SaveEntryInfo saveInfo, string targetName, UserDataStorageType moveToStorageType)
		{
			if (saveInfo.WorldEntry.Type == SaveInfoProvider.RemoteWorldsType && targetName != saveInfo.Name)
			{
				throw new ArgumentException("Cannot rename remote world saves");
			}
			this.saveInfo = saveInfo;
			this.worldInfo = saveInfo.WorldEntry;
			this.targetName = targetName;
			this.moveToStorageType = moveToStorageType;
		}

		// Token: 0x0600A92F RID: 43311 RVA: 0x003F0D1C File Offset: 0x003EEF1C
		public UserDataManagement.SaveMoveResultInfo PerformMove()
		{
			UserDataManagement.SaveMoveResultInfo saveMoveResultInfo;
			if (this.WorldRequiresMoving)
			{
				UserDataManagement.Result result = UserDataManagement.MoveWorld(this.worldInfo, this.moveToStorageType);
				if (result != UserDataManagement.Result.Success)
				{
					saveMoveResultInfo = new UserDataManagement.SaveMoveResultInfo
					{
						Result = result
					};
					return saveMoveResultInfo;
				}
				PathAbstractions.WorldsSearchPaths.InvalidateCache();
				SaveInfoProvider.Instance.SetDirty();
			}
			string text = ((this.targetName != this.saveInfo.Name) ? GameIO.GetSaveGameDir(this.worldInfo.Name, this.targetName, this.moveToStorageType) : UserDataManagement.GetSavePathTarget(this.saveInfo, this.moveToStorageType));
			UserDataManagement.Result result2 = UserDataManagement.MoveSave(this.saveInfo.SaveDir, text);
			SaveInfoProvider.Instance.SetDirty();
			saveMoveResultInfo = new UserDataManagement.SaveMoveResultInfo
			{
				Result = result2,
				NewSaveDir = ((result2 == UserDataManagement.Result.Success) ? text : null)
			};
			return saveMoveResultInfo;
		}

		// Token: 0x04007D94 RID: 32148
		public readonly SaveInfoProvider.SaveEntryInfo saveInfo;

		// Token: 0x04007D95 RID: 32149
		public readonly SaveInfoProvider.WorldEntryInfo worldInfo;

		// Token: 0x04007D96 RID: 32150
		public readonly string targetName;

		// Token: 0x04007D97 RID: 32151
		public readonly UserDataStorageType moveToStorageType;
	}

	// Token: 0x02001522 RID: 5410
	public struct GameSaveCopy
	{
		// Token: 0x17001404 RID: 5124
		// (get) Token: 0x0600A930 RID: 43312 RVA: 0x003F0DEF File Offset: 0x003EEFEF
		public bool IsReady
		{
			get
			{
				return this.saveInfo != null;
			}
		}

		// Token: 0x17001405 RID: 5125
		// (get) Token: 0x0600A931 RID: 43313 RVA: 0x003F0DFA File Offset: 0x003EEFFA
		public bool WorldRequiresMoving
		{
			get
			{
				return this.worldInfo.ShouldBeMovedWithSave(this.storageTarget);
			}
		}

		// Token: 0x0600A932 RID: 43314 RVA: 0x003F0E10 File Offset: 0x003EF010
		public GameSaveCopy(SaveInfoProvider.SaveEntryInfo saveInfo, string targetName, UserDataStorageType moveToStorageType)
		{
			this.saveInfo = saveInfo;
			if (saveInfo.WorldEntry.Type == SaveInfoProvider.RemoteWorldsType)
			{
				throw new Exception("Copy not permitted for remote world saves");
			}
			this.worldInfo = saveInfo.WorldEntry;
			this.targetName = targetName;
			this.storageTarget = moveToStorageType;
		}

		// Token: 0x0600A933 RID: 43315 RVA: 0x003F0E60 File Offset: 0x003EF060
		public UserDataManagement.SaveCopyResultInfo PerformCopy()
		{
			UserDataManagement.SaveCopyResultInfo saveCopyResultInfo;
			if (this.WorldRequiresMoving)
			{
				UserDataManagement.Result result = UserDataManagement.MoveWorld(this.worldInfo, this.storageTarget);
				if (result != UserDataManagement.Result.Success)
				{
					saveCopyResultInfo = new UserDataManagement.SaveCopyResultInfo
					{
						Result = result
					};
					return saveCopyResultInfo;
				}
				PathAbstractions.WorldsSearchPaths.InvalidateCache();
				SaveInfoProvider.Instance.SetDirty();
			}
			string saveGameDir = GameIO.GetSaveGameDir(this.worldInfo.Name, this.targetName, this.storageTarget);
			UserDataManagement.Result result2 = UserDataManagement.CopySave(this.saveInfo.SaveDir, saveGameDir);
			SaveInfoProvider.Instance.SetDirty();
			saveCopyResultInfo = new UserDataManagement.SaveCopyResultInfo
			{
				Result = result2,
				NewSaveDir = ((result2 == UserDataManagement.Result.Success) ? saveGameDir : null)
			};
			return saveCopyResultInfo;
		}

		// Token: 0x04007D98 RID: 32152
		public readonly SaveInfoProvider.SaveEntryInfo saveInfo;

		// Token: 0x04007D99 RID: 32153
		public readonly SaveInfoProvider.WorldEntryInfo worldInfo;

		// Token: 0x04007D9A RID: 32154
		public readonly string targetName;

		// Token: 0x04007D9B RID: 32155
		public readonly UserDataStorageType storageTarget;
	}
}
