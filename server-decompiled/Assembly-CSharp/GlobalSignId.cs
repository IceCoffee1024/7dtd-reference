using System;

// Token: 0x02000AA6 RID: 2726
public readonly struct GlobalSignId : IEquatable<GlobalSignId>
{
	// Token: 0x060051E0 RID: 20960 RVA: 0x001F5CAC File Offset: 0x001F3EAC
	public GlobalSignId(string libraryId, Guid signGuid)
	{
		if (libraryId == null)
		{
			Log.Error("GlobalSignId has been passed a null libraryId. This is unexpected and may indicate malformed data.");
		}
		this.libraryId = libraryId;
		this.signGuid = signGuid;
	}

	// Token: 0x17000902 RID: 2306
	// (get) Token: 0x060051E1 RID: 20961 RVA: 0x001F5CC9 File Offset: 0x001F3EC9
	public static GlobalSignId InvalidId
	{
		get
		{
			return new GlobalSignId(string.Empty, Guid.Empty);
		}
	}

	// Token: 0x17000903 RID: 2307
	// (get) Token: 0x060051E2 RID: 20962 RVA: 0x001F5CDA File Offset: 0x001F3EDA
	public bool IsValid
	{
		get
		{
			return !string.IsNullOrEmpty(this.libraryId);
		}
	}

	// Token: 0x060051E3 RID: 20963 RVA: 0x001F5CEA File Offset: 0x001F3EEA
	public bool Equals(GlobalSignId other)
	{
		return this.libraryId == other.libraryId && this.signGuid == other.signGuid;
	}

	// Token: 0x060051E4 RID: 20964 RVA: 0x001F5D14 File Offset: 0x001F3F14
	public override bool Equals(object obj)
	{
		if (obj is GlobalSignId)
		{
			GlobalSignId globalSignId = (GlobalSignId)obj;
			return this.Equals(globalSignId);
		}
		return false;
	}

	// Token: 0x060051E5 RID: 20965 RVA: 0x001F5D39 File Offset: 0x001F3F39
	public override int GetHashCode()
	{
		return HashCode.Combine<string, Guid>(this.libraryId, this.signGuid);
	}

	// Token: 0x060051E6 RID: 20966 RVA: 0x001F5D4C File Offset: 0x001F3F4C
	public override string ToString()
	{
		return string.Format("{0}:{1}", this.libraryId ?? "NULL", this.signGuid);
	}

	// Token: 0x060051E7 RID: 20967 RVA: 0x001F5D72 File Offset: 0x001F3F72
	public static bool operator ==(GlobalSignId a, GlobalSignId b)
	{
		return a.Equals(b);
	}

	// Token: 0x060051E8 RID: 20968 RVA: 0x001F5D7C File Offset: 0x001F3F7C
	public static bool operator !=(GlobalSignId a, GlobalSignId b)
	{
		return !a.Equals(b);
	}

	// Token: 0x060051E9 RID: 20969 RVA: 0x001F5D8C File Offset: 0x001F3F8C
	public unsafe static GlobalSignId FromStream(PooledBinaryReader _br)
	{
		string text = _br.ReadString();
		Span<byte> span = new Span<byte>(stackalloc byte[(UIntPtr)16], 16);
		if (_br.Read(span) != 16)
		{
			Log.Error("Invalid Guid data.");
		}
		Guid guid = new Guid(span);
		return new GlobalSignId(text, guid);
	}

	// Token: 0x060051EA RID: 20970 RVA: 0x001F5DD8 File Offset: 0x001F3FD8
	public unsafe void ToStream(PooledBinaryWriter _bw)
	{
		_bw.Write(this.libraryId);
		Span<byte> span = new Span<byte>(stackalloc byte[(UIntPtr)16], 16);
		this.signGuid.TryWriteBytes(span);
		_bw.Write(span);
	}

	// Token: 0x04003F18 RID: 16152
	public readonly string libraryId;

	// Token: 0x04003F19 RID: 16153
	public readonly Guid signGuid;
}
