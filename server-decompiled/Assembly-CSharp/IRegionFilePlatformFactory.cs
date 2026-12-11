using System;

// Token: 0x02000BC0 RID: 3008
public interface IRegionFilePlatformFactory
{
	// Token: 0x06005A79 RID: 23161
	RegionFileAccessAbstract CreateRegionFileAccess();

	// Token: 0x06005A7A RID: 23162
	IRegionFileChunkSnapshotUtil CreateSnapshotUtil(RegionFileAccessAbstract regionFileAccess);

	// Token: 0x06005A7B RID: 23163
	IRegionFileDebugUtil CreateDebugUtil();
}
