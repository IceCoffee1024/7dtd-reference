using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x020003E0 RID: 992
[Preserve]
public class BlockEntityData
{
	// Token: 0x06001DFB RID: 7675 RVA: 0x0000640C File Offset: 0x0000460C
	public BlockEntityData()
	{
	}

	// Token: 0x06001DFC RID: 7676 RVA: 0x000B658C File Offset: 0x000B478C
	public BlockEntityData(BlockValue _blockValue, Vector3i _pos)
	{
		this.pos = _pos;
		this.blockValue = _blockValue;
	}

	// Token: 0x06001DFD RID: 7677 RVA: 0x000B65A4 File Offset: 0x000B47A4
	[PublicizedFrom(EAccessModifier.Private)]
	public void getRenderers()
	{
		if (this.matPropBlock == null)
		{
			this.matPropBlock = new MaterialPropertyBlock();
		}
		if (this.renderers != null)
		{
			this.renderers.Clear();
		}
		else
		{
			this.renderers = new List<Renderer>();
		}
		this.transform.GetComponentsInChildren<Renderer>(true, this.renderers);
	}

	// Token: 0x06001DFE RID: 7678 RVA: 0x000B65F6 File Offset: 0x000B47F6
	public List<Renderer> GetRenderers()
	{
		return this.renderers;
	}

	// Token: 0x06001DFF RID: 7679 RVA: 0x000B65FE File Offset: 0x000B47FE
	public void Cleanup()
	{
		if (this.renderers != null)
		{
			this.renderers.Clear();
		}
	}

	// Token: 0x06001E00 RID: 7680 RVA: 0x000B6614 File Offset: 0x000B4814
	public void SetMaterialColor(string name, Color value)
	{
		this.getRenderers();
		if (this.renderers == null)
		{
			return;
		}
		if (GameManager.IsDedicatedServer)
		{
			return;
		}
		for (int i = 0; i < this.renderers.Count; i++)
		{
			if (this.renderers[i] != null)
			{
				this.renderers[i].GetPropertyBlock(this.matPropBlock);
				this.matPropBlock.SetColor(name, value);
				this.renderers[i].SetPropertyBlock(this.matPropBlock);
			}
		}
	}

	// Token: 0x06001E01 RID: 7681 RVA: 0x000B66A0 File Offset: 0x000B48A0
	public void SetMaterialValue(string name, float value)
	{
		this.getRenderers();
		if (this.renderers == null)
		{
			return;
		}
		if (GameManager.IsDedicatedServer)
		{
			return;
		}
		for (int i = 0; i < this.renderers.Count; i++)
		{
			if (this.renderers[i] != null)
			{
				this.renderers[i].GetPropertyBlock(this.matPropBlock);
				this.matPropBlock.SetFloat(name, value);
				this.renderers[i].SetPropertyBlock(this.matPropBlock);
			}
		}
	}

	// Token: 0x06001E02 RID: 7682 RVA: 0x000B672C File Offset: 0x000B492C
	public void SetMaterialColor(Color color)
	{
		this.getRenderers();
		for (int i = 0; i < this.renderers.Count; i++)
		{
			if (this.renderers[i] != null)
			{
				this.renderers[i].GetPropertyBlock(this.matPropBlock);
				this.matPropBlock.SetColor("_Color", color);
				this.renderers[i].SetPropertyBlock(this.matPropBlock);
			}
		}
	}

	// Token: 0x06001E03 RID: 7683 RVA: 0x000027FC File Offset: 0x000009FC
	public void UpdateTemperature()
	{
	}

	// Token: 0x06001E04 RID: 7684 RVA: 0x000B67A8 File Offset: 0x000B49A8
	public override string ToString()
	{
		string text = "EntityBlockCreationData ";
		BlockValue blockValue = this.blockValue;
		return text + blockValue.ToString();
	}

	// Token: 0x0400140B RID: 5131
	[PublicizedFrom(EAccessModifier.Private)]
	public MaterialPropertyBlock matPropBlock;

	// Token: 0x0400140C RID: 5132
	[PublicizedFrom(EAccessModifier.Private)]
	public List<Renderer> renderers;

	// Token: 0x0400140D RID: 5133
	public BlockValue blockValue;

	// Token: 0x0400140E RID: 5134
	public Vector3i pos;

	// Token: 0x0400140F RID: 5135
	public Transform transform;

	// Token: 0x04001410 RID: 5136
	public bool bHasTransform;

	// Token: 0x04001411 RID: 5137
	public bool bRenderingOn;

	// Token: 0x04001412 RID: 5138
	public bool bNeedsTemperature;
}
