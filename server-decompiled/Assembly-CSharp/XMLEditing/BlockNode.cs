using System;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

namespace XMLEditing
{
	// Token: 0x02001699 RID: 5785
	public class BlockNode
	{
		// Token: 0x170015E8 RID: 5608
		// (get) Token: 0x0600B520 RID: 46368 RVA: 0x0043CB7A File Offset: 0x0043AD7A
		// (set) Token: 0x0600B521 RID: 46369 RVA: 0x0043CB82 File Offset: 0x0043AD82
		public string Name { get; set; }

		// Token: 0x170015E9 RID: 5609
		// (get) Token: 0x0600B522 RID: 46370 RVA: 0x0043CB8B File Offset: 0x0043AD8B
		// (set) Token: 0x0600B523 RID: 46371 RVA: 0x0043CB93 File Offset: 0x0043AD93
		public XElement Element { get; set; }

		// Token: 0x170015EA RID: 5610
		// (get) Token: 0x0600B524 RID: 46372 RVA: 0x0043CB9C File Offset: 0x0043AD9C
		// (set) Token: 0x0600B525 RID: 46373 RVA: 0x0043CBA4 File Offset: 0x0043ADA4
		public BlockNode Parent { get; set; }

		// Token: 0x170015EB RID: 5611
		// (get) Token: 0x0600B526 RID: 46374 RVA: 0x0043CBAD File Offset: 0x0043ADAD
		public List<BlockNode> Children { get; } = new List<BlockNode>();

		// Token: 0x170015EC RID: 5612
		// (get) Token: 0x0600B527 RID: 46375 RVA: 0x0043CBB5 File Offset: 0x0043ADB5
		// (set) Token: 0x0600B528 RID: 46376 RVA: 0x0043CBBD File Offset: 0x0043ADBD
		public Dictionary<string, BlockNode.ElementInfo> ElementInfos
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = new Dictionary<string, BlockNode.ElementInfo>();

		// Token: 0x0600B529 RID: 46377 RVA: 0x0043CBC6 File Offset: 0x0043ADC6
		public void AddChild(BlockNode child)
		{
			child.Parent = this;
			this.Children.Add(child);
		}

		// Token: 0x0600B52A RID: 46378 RVA: 0x0043CBDC File Offset: 0x0043ADDC
		public bool TryGetPropertyParent(string targetPropertyName, out BlockNode propertyParentBlockNode, out BlockNode.ElementInfo propertyElementInfo, out int depth)
		{
			depth = 0;
			BlockNode blockNode = this;
			while (blockNode != null)
			{
				if (depth >= 100)
				{
					Debug.LogError("Max recursion depth exceeded!");
					break;
				}
				BlockNode.ElementInfo elementInfo;
				if (blockNode.ElementInfos.TryGetValue(targetPropertyName, out elementInfo))
				{
					if (elementInfo.Element != null)
					{
						propertyParentBlockNode = blockNode;
						propertyElementInfo = elementInfo;
						return true;
					}
					if (!elementInfo.CanInherit)
					{
						propertyParentBlockNode = null;
						propertyElementInfo = null;
						return false;
					}
				}
				blockNode = blockNode.Parent;
				depth++;
			}
			propertyParentBlockNode = null;
			propertyElementInfo = null;
			return false;
		}

		// Token: 0x0600B52B RID: 46379 RVA: 0x0043CC50 File Offset: 0x0043AE50
		public bool TryGetModelOffset(out Vector3 modelOffset, out int depth, out BlockNode.ModelOffsetType modelOffsetType)
		{
			BlockNode blockNode;
			BlockNode.ElementInfo elementInfo;
			if (this.TryGetPropertyParent("ModelOffset", out blockNode, out elementInfo, out depth))
			{
				modelOffsetType = BlockNode.ModelOffsetType.Explicit;
				modelOffset = StringParsers.ParseVector3(elementInfo.Element.GetAttribute(XNames.value), 0, -1);
				return true;
			}
			BlockNode.ElementInfo elementInfo2;
			if (!this.TryGetPropertyParent("Shape", out blockNode, out elementInfo2, out depth))
			{
				depth = 0;
				BlockNode blockNode2 = this;
				while (blockNode2.Parent != null)
				{
					blockNode2 = blockNode2.Parent;
					depth++;
				}
				modelOffsetType = BlockNode.ModelOffsetType.DefaultShapeNew;
				modelOffset = new Vector3(1f, 0f, 1f);
				return true;
			}
			string text = elementInfo2.Element.GetAttribute(XNames.value).Trim();
			Type typeWithPrefix = ReflectionHelpers.GetTypeWithPrefix("BlockShape", text);
			if (typeWithPrefix == null)
			{
				modelOffsetType = BlockNode.ModelOffsetType.None;
				Debug.LogError("Failed to create shape type \"BlockShape" + text + "\" for block: " + this.Name);
				modelOffset = Vector3.zero;
				return false;
			}
			if (typeof(BlockShapeNew).IsAssignableFrom(typeWithPrefix))
			{
				modelOffsetType = BlockNode.ModelOffsetType.ShapeNew;
				modelOffset = new Vector3(1f, 0f, 1f);
				return true;
			}
			if (typeof(BlockShapeModelEntity).IsAssignableFrom(typeWithPrefix))
			{
				modelOffsetType = BlockNode.ModelOffsetType.ShapeModelEntity;
				modelOffset = new Vector3(0f, 0.5f, 0f);
				return true;
			}
			modelOffsetType = BlockNode.ModelOffsetType.None;
			modelOffset = Vector3.zero;
			return false;
		}

		// Token: 0x0600B52C RID: 46380 RVA: 0x0043CDB0 File Offset: 0x0043AFB0
		public bool ShapeSupportsModelOffset()
		{
			BlockNode blockNode;
			BlockNode.ElementInfo elementInfo;
			int num;
			if (this.TryGetPropertyParent("Shape", out blockNode, out elementInfo, out num))
			{
				string text = elementInfo.Element.GetAttribute(XNames.value).Trim();
				Type typeWithPrefix = ReflectionHelpers.GetTypeWithPrefix("BlockShape", text);
				if (typeWithPrefix == null)
				{
					Debug.LogError("Failed to create shape type \"BlockShape" + text + "\" for block: " + this.Name);
					return false;
				}
				if (!typeof(BlockShapeNew).IsAssignableFrom(typeWithPrefix) && !typeof(BlockShapeModelEntity).IsAssignableFrom(typeWithPrefix))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0200169A RID: 5786
		public enum ModelOffsetType
		{
			// Token: 0x040087B7 RID: 34743
			None,
			// Token: 0x040087B8 RID: 34744
			Explicit,
			// Token: 0x040087B9 RID: 34745
			ShapeNew,
			// Token: 0x040087BA RID: 34746
			ShapeModelEntity,
			// Token: 0x040087BB RID: 34747
			ShapeExt3dModel,
			// Token: 0x040087BC RID: 34748
			ShapeOther,
			// Token: 0x040087BD RID: 34749
			DefaultShapeNew
		}

		// Token: 0x0200169B RID: 5787
		public class ElementInfo
		{
			// Token: 0x170015ED RID: 5613
			// (get) Token: 0x0600B52E RID: 46382 RVA: 0x0043CE61 File Offset: 0x0043B061
			// (set) Token: 0x0600B52F RID: 46383 RVA: 0x0043CE69 File Offset: 0x0043B069
			public bool CanInherit { get; set; } = true;

			// Token: 0x170015EE RID: 5614
			// (get) Token: 0x0600B530 RID: 46384 RVA: 0x0043CE72 File Offset: 0x0043B072
			// (set) Token: 0x0600B531 RID: 46385 RVA: 0x0043CE7A File Offset: 0x0043B07A
			public bool IsClass { get; set; } = true;

			// Token: 0x170015EF RID: 5615
			// (get) Token: 0x0600B532 RID: 46386 RVA: 0x0043CE83 File Offset: 0x0043B083
			// (set) Token: 0x0600B533 RID: 46387 RVA: 0x0043CE8B File Offset: 0x0043B08B
			public XElement Element { get; set; }
		}
	}
}
