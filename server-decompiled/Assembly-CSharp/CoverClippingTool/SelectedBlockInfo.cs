using System;
using System.Collections.Generic;
using UnityEngine;

namespace CoverClippingTool
{
	// Token: 0x020016AA RID: 5802
	[Serializable]
	public struct SelectedBlockInfo
	{
		// Token: 0x170015FC RID: 5628
		// (get) Token: 0x0600B576 RID: 46454 RVA: 0x0043E986 File Offset: 0x0043CB86
		// (set) Token: 0x0600B577 RID: 46455 RVA: 0x0043E990 File Offset: 0x0043CB90
		public BlockShapeInfo shapeInfo
		{
			get
			{
				return this._shapeInfo;
			}
			set
			{
				this._shapeInfo = value;
				BlockShapeInfo shapeInfo = this._shapeInfo;
				this._savedShapeReference.Name = ((shapeInfo != null) ? shapeInfo.Name : null);
				this._savedShapeReference.Source = ((this._shapeInfo != null) ? this._shapeInfo.Source : DataSource.Block);
			}
		}

		// Token: 0x170015FD RID: 5629
		// (get) Token: 0x0600B578 RID: 46456 RVA: 0x0043E9E2 File Offset: 0x0043CBE2
		public ShapeReference savedShapeReference
		{
			get
			{
				return this._savedShapeReference;
			}
		}

		// Token: 0x0600B579 RID: 46457 RVA: 0x0043E9EA File Offset: 0x0043CBEA
		public SelectedBlockInfo(int thisIsDumb)
		{
			this._shapeInfo = null;
			this._savedShapeReference = default(ShapeReference);
			this.renderables = new List<Renderable>();
		}

		// Token: 0x040087E4 RID: 34788
		[PublicizedFrom(EAccessModifier.Private)]
		[NonSerialized]
		public BlockShapeInfo _shapeInfo;

		// Token: 0x040087E5 RID: 34789
		[SerializeField]
		[PublicizedFrom(EAccessModifier.Private)]
		public ShapeReference _savedShapeReference;

		// Token: 0x040087E6 RID: 34790
		public readonly List<Renderable> renderables;
	}
}
