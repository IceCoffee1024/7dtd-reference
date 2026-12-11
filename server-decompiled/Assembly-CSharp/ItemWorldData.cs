using System;

// Token: 0x0200058C RID: 1420
public class ItemWorldData
{
	// Token: 0x06002EB3 RID: 11955 RVA: 0x00127B2E File Offset: 0x00125D2E
	public ItemWorldData(IGameManager _gm, ItemValue _itemValue, EntityItem _entityItem, int _belongsEntityId)
	{
		this.gameManager = _gm;
		this.world = _entityItem.world;
		this.entityItem = _entityItem;
		this.belongsEntityId = _belongsEntityId;
	}

	// Token: 0x0400240A RID: 9226
	public IGameManager gameManager;

	// Token: 0x0400240B RID: 9227
	public WorldBase world;

	// Token: 0x0400240C RID: 9228
	public EntityItem entityItem;

	// Token: 0x0400240D RID: 9229
	public int belongsEntityId;
}
