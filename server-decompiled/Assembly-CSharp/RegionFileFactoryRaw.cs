using System;

// Token: 0x02000BC3 RID: 3011
public class RegionFileFactoryRaw : IRegionFilePlatformFactory
{
	// Token: 0x06005A81 RID: 23169 RVA: 0x0022EFBD File Offset: 0x0022D1BD
	public RegionFileAccessAbstract CreateRegionFileAccess()
	{
		return new RegionFileAccessRaw();
	}

	// Token: 0x06005A82 RID: 23170 RVA: 0x0022EFAE File Offset: 0x0022D1AE
	public IRegionFileChunkSnapshotUtil CreateSnapshotUtil(RegionFileAccessAbstract regionFileAccess)
	{
		return new ChunkSnapshotUtil(regionFileAccess);
	}

	// Token: 0x06005A83 RID: 23171 RVA: 0x0022EFC4 File Offset: 0x0022D1C4
	public IRegionFileDebugUtil CreateDebugUtil()
	{
		return new RegionFileDebugUtilRaw();
	}
}
