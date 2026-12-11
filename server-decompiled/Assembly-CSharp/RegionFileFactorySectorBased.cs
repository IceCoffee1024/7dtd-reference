using System;

// Token: 0x02000BC2 RID: 3010
public class RegionFileFactorySectorBased : IRegionFilePlatformFactory
{
	// Token: 0x06005A7D RID: 23165 RVA: 0x0022EFA7 File Offset: 0x0022D1A7
	public RegionFileAccessAbstract CreateRegionFileAccess()
	{
		return new RegionFileAccessSectorBased();
	}

	// Token: 0x06005A7E RID: 23166 RVA: 0x0022EFAE File Offset: 0x0022D1AE
	public IRegionFileChunkSnapshotUtil CreateSnapshotUtil(RegionFileAccessAbstract regionFileAccess)
	{
		return new ChunkSnapshotUtil(regionFileAccess);
	}

	// Token: 0x06005A7F RID: 23167 RVA: 0x0022EFB6 File Offset: 0x0022D1B6
	public IRegionFileDebugUtil CreateDebugUtil()
	{
		return new RegionFileDebugUtilSectorBased();
	}
}
