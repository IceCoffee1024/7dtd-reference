using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;

// Token: 0x02000A86 RID: 2694
public static class PlayerSignStore
{
	// Token: 0x0600510C RID: 20748 RVA: 0x001F1ABA File Offset: 0x001EFCBA
	[PublicizedFrom(EAccessModifier.Private)]
	public static string GetStoreDir()
	{
		return GameIO.GetPlayerDataDir();
	}

	// Token: 0x0600510D RID: 20749 RVA: 0x001F1AC1 File Offset: 0x001EFCC1
	[PublicizedFrom(EAccessModifier.Private)]
	public static string GetStorePath(string libraryId)
	{
		return PlayerSignStore.GetStoreDir() + "/" + libraryId + ".signs";
	}

	// Token: 0x0600510E RID: 20750 RVA: 0x001F1AD8 File Offset: 0x001EFCD8
	public unsafe static void BuildImage(IList<byte[]> signBlobs, PooledExpandableMemoryStream image)
	{
		SignStoreIO.BeginImage(image);
		Span<byte> span = new Span<byte>(stackalloc byte[(UIntPtr)4], 4);
		for (int i = 0; i < signBlobs.Count; i++)
		{
			byte[] array = signBlobs[i];
			BinaryPrimitives.WriteInt32LittleEndian(span, array.Length);
			image.Write(span);
			image.Write(array, 0, array.Length);
		}
		SignStoreIO.FinalizeImage(image, 1313297232U, 3, signBlobs.Count, 0);
	}

	// Token: 0x0600510F RID: 20751 RVA: 0x001F1B44 File Offset: 0x001EFD44
	public static void Write(string libraryId, PooledExpandableMemoryStream image)
	{
		string storeDir = PlayerSignStore.GetStoreDir();
		if (!SdDirectory.Exists(storeDir))
		{
			SdDirectory.CreateDirectory(storeDir);
		}
		SignStoreIO.WriteWithBackup(PlayerSignStore.GetStorePath(libraryId), image);
	}

	// Token: 0x06005110 RID: 20752 RVA: 0x001F1B74 File Offset: 0x001EFD74
	public static bool TryLoad(string libraryId, List<byte[]> signBlobs, out int version)
	{
		string storePath = PlayerSignStore.GetStorePath(libraryId);
		List<byte[]> list;
		if (PlayerSignStore.TryReadFile(storePath, out list, out version))
		{
			signBlobs.AddRange(list);
			return true;
		}
		string text = storePath + ".bak";
		if (SdFile.Exists(text))
		{
			Log.Warning(string.Concat(new string[] { "[PlayerSignStore] Could not use '", storePath, "'; falling back to backup '", text, "'." }));
			if (PlayerSignStore.TryReadFile(text, out list, out version))
			{
				signBlobs.AddRange(list);
				return true;
			}
		}
		version = 0;
		return false;
	}

	// Token: 0x06005111 RID: 20753 RVA: 0x001F1BF8 File Offset: 0x001EFDF8
	public static void PreserveUnreadable(string libraryId)
	{
		string storePath = PlayerSignStore.GetStorePath(libraryId);
		PlayerSignStore.PreserveFile(storePath);
		PlayerSignStore.PreserveFile(storePath + ".bak");
	}

	// Token: 0x06005112 RID: 20754 RVA: 0x001F1C18 File Offset: 0x001EFE18
	[PublicizedFrom(EAccessModifier.Private)]
	public static void PreserveFile(string path)
	{
		string text = path + ".loadFailed";
		try
		{
			if (SdFile.Exists(path) && !SdFile.Exists(text))
			{
				SdFile.Copy(path, text, false);
				Log.Warning("[PlayerSignStore] Preserved unreadable store as '" + text + "'.");
			}
		}
		catch (Exception ex)
		{
			Log.Error(string.Format("[PlayerSignStore] Failed to preserve '{0}' as '{1}': {2}", path, text, ex));
		}
	}

	// Token: 0x06005113 RID: 20755 RVA: 0x001F1C88 File Offset: 0x001EFE88
	public static void GetStoredLibraryIds(HashSet<string> results)
	{
		PlayerSignStore.<>c__DisplayClass14_0 CS$<>8__locals1;
		CS$<>8__locals1.results = results;
		CS$<>8__locals1.dir = PlayerSignStore.GetStoreDir();
		if (!SdDirectory.Exists(CS$<>8__locals1.dir))
		{
			return;
		}
		PlayerSignStore.<GetStoredLibraryIds>g__AddMatching|14_0(".signs", ref CS$<>8__locals1);
		PlayerSignStore.<GetStoredLibraryIds>g__AddMatching|14_0(".signs.bak", ref CS$<>8__locals1);
	}

	// Token: 0x06005114 RID: 20756 RVA: 0x001F1CCF File Offset: 0x001EFECF
	public static void DeleteAll(string libraryId)
	{
		string storePath = PlayerSignStore.GetStorePath(libraryId);
		PlayerSignStore.<DeleteAll>g__DeleteIfPresent|15_0(storePath);
		PlayerSignStore.<DeleteAll>g__DeleteIfPresent|15_0(storePath + ".bak");
	}

	// Token: 0x06005115 RID: 20757 RVA: 0x001F1CEC File Offset: 0x001EFEEC
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool TryReadFile(string path, out List<byte[]> signBlobs, out int version)
	{
		signBlobs = null;
		version = 0;
		byte[] array;
		if (!SignStoreIO.TryReadAllBytes("[PlayerSignStore]", path, out array))
		{
			return false;
		}
		if (!PlayerSignStore.TryParseImage(path, array, out signBlobs, out version))
		{
			PlayerSignStore.PreserveFile(path);
			return false;
		}
		return true;
	}

	// Token: 0x06005116 RID: 20758 RVA: 0x001F1D24 File Offset: 0x001EFF24
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool TryParseImage(string path, byte[] image, out List<byte[]> signBlobs, out int version)
	{
		signBlobs = null;
		int num;
		byte b;
		if (!SignStoreIO.TryValidateHeader("[PlayerSignStore]", path, image, 1313297232U, 3, 3, out version, out num, out b))
		{
			return false;
		}
		List<byte[]> list = new List<byte[]>(num);
		int num2 = 32;
		for (int i = 0; i < num; i++)
		{
			if (num2 + 4 > image.Length)
			{
				Log.Warning(string.Format("{0} Ignoring '{1}': Ran out of payload reading length of sign {2} of {3}.", new object[] { "[PlayerSignStore]", path, i, num }));
				return false;
			}
			int num3 = BinaryPrimitives.ReadInt32LittleEndian(new ReadOnlySpan<byte>(image, num2, 4));
			num2 += 4;
			if (num3 < 0 || num2 + num3 > image.Length)
			{
				Log.Warning(string.Format("{0} Ignoring '{1}': sign {2} of {3} declares {4} bytes with {5} remaining.", new object[]
				{
					"[PlayerSignStore]",
					path,
					i,
					num,
					num3,
					image.Length - num2
				}));
				return false;
			}
			byte[] array = new byte[num3];
			Buffer.BlockCopy(image, num2, array, 0, num3);
			num2 += num3;
			list.Add(array);
		}
		if (num2 != image.Length)
		{
			Log.Warning(string.Format("{0} Ignoring '{1}': {2} trailing byte(s) after {3} sign(s).", new object[]
			{
				"[PlayerSignStore]",
				path,
				image.Length - num2,
				num
			}));
			return false;
		}
		signBlobs = list;
		return true;
	}

	// Token: 0x06005117 RID: 20759 RVA: 0x001F1E84 File Offset: 0x001F0084
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static void <GetStoredLibraryIds>g__AddMatching|14_0(string suffix, ref PlayerSignStore.<>c__DisplayClass14_0 A_1)
	{
		string[] files = SdDirectory.GetFiles(A_1.dir, "*" + suffix);
		for (int i = 0; i < files.Length; i++)
		{
			string fileName = Path.GetFileName(files[i]);
			if (fileName.Length > suffix.Length && fileName.EndsWith(suffix, StringComparison.Ordinal))
			{
				A_1.results.Add(fileName.Substring(0, fileName.Length - suffix.Length));
			}
		}
	}

	// Token: 0x06005118 RID: 20760 RVA: 0x001F1EF7 File Offset: 0x001F00F7
	[CompilerGenerated]
	[PublicizedFrom(EAccessModifier.Internal)]
	public static void <DeleteAll>g__DeleteIfPresent|15_0(string filePath)
	{
		if (SdFile.Exists(filePath))
		{
			SdFile.Delete(filePath);
		}
	}

	// Token: 0x04003E80 RID: 16000
	[PublicizedFrom(EAccessModifier.Private)]
	public const uint kMagic = 1313297232U;

	// Token: 0x04003E81 RID: 16001
	[PublicizedFrom(EAccessModifier.Private)]
	public const string cLogTag = "[PlayerSignStore]";

	// Token: 0x04003E82 RID: 16002
	public const int CurrentVersion = 3;

	// Token: 0x04003E83 RID: 16003
	public const int MinReadableVersion = 3;

	// Token: 0x04003E84 RID: 16004
	[PublicizedFrom(EAccessModifier.Private)]
	public const string cStoreExt = ".signs";

	// Token: 0x04003E85 RID: 16005
	[PublicizedFrom(EAccessModifier.Private)]
	public const string cBackupExt = ".bak";

	// Token: 0x04003E86 RID: 16006
	[PublicizedFrom(EAccessModifier.Private)]
	public const string cLoadFailedExt = ".loadFailed";
}
