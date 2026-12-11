using System;
using Platform;
using UnityEngine.Scripting;

// Token: 0x02000902 RID: 2306
[Preserve]
public class PlayerData
{
	// Token: 0x0600422F RID: 16943 RVA: 0x0019F774 File Offset: 0x0019D974
	public PlayerData(PlatformUserIdentifierAbs _primaryId, PlatformUserIdentifierAbs _nativeId, AuthoredText _playerName, EPlayGroup _playGroup)
	{
		this.PrimaryId = _primaryId;
		this.NativeId = _nativeId;
		this.PlayGroup = _playGroup;
		this.PlayerName = _playerName;
		this.PlatformData = PlatformUserManager.GetOrCreate(_primaryId);
		this.PlatformData.NativeId = _nativeId;
	}

	// Token: 0x06004230 RID: 16944 RVA: 0x0019F7B4 File Offset: 0x0019D9B4
	public static PlayerData Read(PooledBinaryReader _reader)
	{
		PlatformUserIdentifierAbs platformUserIdentifierAbs = PlatformUserIdentifierAbs.FromStream(_reader, false, false);
		PlatformUserIdentifierAbs platformUserIdentifierAbs2 = PlatformUserIdentifierAbs.FromStream(_reader, false, false);
		AuthoredText authoredText = AuthoredText.FromStream(_reader);
		EPlayGroup eplayGroup = (EPlayGroup)_reader.ReadByte();
		GeneratedTextManager.PrefilterText(authoredText, GeneratedTextManager.TextFilteringMode.Filter);
		return new PlayerData(platformUserIdentifierAbs, platformUserIdentifierAbs2, authoredText, eplayGroup);
	}

	// Token: 0x06004231 RID: 16945 RVA: 0x0019F7EF File Offset: 0x0019D9EF
	public void Write(PooledBinaryWriter _writer)
	{
		this.PrimaryId.ToStream(_writer, false);
		this.NativeId.ToStream(_writer, false);
		AuthoredText.ToStream(this.PlayerName, _writer);
		_writer.Write((byte)this.PlayGroup);
	}

	// Token: 0x040035E5 RID: 13797
	public readonly IPlatformUserData PlatformData;

	// Token: 0x040035E6 RID: 13798
	public readonly PlatformUserIdentifierAbs PrimaryId;

	// Token: 0x040035E7 RID: 13799
	public readonly PlatformUserIdentifierAbs NativeId;

	// Token: 0x040035E8 RID: 13800
	public readonly EPlayGroup PlayGroup;

	// Token: 0x040035E9 RID: 13801
	public readonly AuthoredText PlayerName;
}
