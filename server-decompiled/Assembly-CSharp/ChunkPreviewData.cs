using System;

// Token: 0x0200035D RID: 861
public class ChunkPreviewData
{
	// Token: 0x170002E6 RID: 742
	// (get) Token: 0x060018D3 RID: 6355 RVA: 0x0008C585 File Offset: 0x0008A785
	// (set) Token: 0x060018D4 RID: 6356 RVA: 0x0008C58D File Offset: 0x0008A78D
	public Vector3i WorldPosition { get; set; }

	// Token: 0x170002E7 RID: 743
	// (get) Token: 0x060018D5 RID: 6357 RVA: 0x0008C596 File Offset: 0x0008A796
	// (set) Token: 0x060018D6 RID: 6358 RVA: 0x0008C59E File Offset: 0x0008A79E
	public Prefab PrefabData { get; set; }

	// Token: 0x170002E8 RID: 744
	// (get) Token: 0x060018D7 RID: 6359 RVA: 0x0008C5A7 File Offset: 0x0008A7A7
	// (set) Token: 0x060018D8 RID: 6360 RVA: 0x0008C5AF File Offset: 0x0008A7AF
	public PrefabInstance PrefabInstance { get; set; }
}
