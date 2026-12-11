using System;
using UnityEngine;

// Token: 0x02001190 RID: 4496
public class XUiV_TextureBased : XUiV_ImageBased
{
	// Token: 0x17001148 RID: 4424
	// (get) Token: 0x06008F4B RID: 36683 RVA: 0x0036199A File Offset: 0x0035FB9A
	// (set) Token: 0x06008F4C RID: 36684 RVA: 0x003619A2 File Offset: 0x0035FBA2
	public virtual Texture Texture
	{
		get
		{
			return this.texture;
		}
		set
		{
			this.texture = value;
			base.SetDirty();
		}
	}

	// Token: 0x17001149 RID: 4425
	// (get) Token: 0x06008F4D RID: 36685 RVA: 0x003619B1 File Offset: 0x0035FBB1
	// (set) Token: 0x06008F4E RID: 36686 RVA: 0x003619B9 File Offset: 0x0035FBB9
	public Material Material
	{
		get
		{
			return this.material;
		}
		set
		{
			this.material = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700114A RID: 4426
	// (get) Token: 0x06008F4F RID: 36687 RVA: 0x003619C8 File Offset: 0x0035FBC8
	// (set) Token: 0x06008F50 RID: 36688 RVA: 0x003619D5 File Offset: 0x0035FBD5
	public UIDrawCall.OnRenderCallback OnRenderTexture
	{
		get
		{
			return this.uiTexture.onRender;
		}
		set
		{
			this.uiTexture.onRender = value;
		}
	}

	// Token: 0x1700114B RID: 4427
	// (get) Token: 0x06008F51 RID: 36689 RVA: 0x003619E3 File Offset: 0x0035FBE3
	// (set) Token: 0x06008F52 RID: 36690 RVA: 0x003619EB File Offset: 0x0035FBEB
	public Rect UVRect
	{
		get
		{
			return this.uvRect;
		}
		set
		{
			this.uvRect = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700114C RID: 4428
	// (get) Token: 0x06008F53 RID: 36691 RVA: 0x003619FA File Offset: 0x0035FBFA
	// (set) Token: 0x06008F54 RID: 36692 RVA: 0x00361A02 File Offset: 0x0035FC02
	public Vector4 Border
	{
		get
		{
			return this.border;
		}
		set
		{
			this.border = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700114D RID: 4429
	// (get) Token: 0x06008F55 RID: 36693 RVA: 0x00361A11 File Offset: 0x0035FC11
	// (set) Token: 0x06008F56 RID: 36694 RVA: 0x00361A19 File Offset: 0x0035FC19
	[XuiXmlAttribute("color", false)]
	public Color Color
	{
		get
		{
			return this.color;
		}
		set
		{
			this.color = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700114E RID: 4430
	// (get) Token: 0x06008F57 RID: 36695 RVA: 0x00361A28 File Offset: 0x0035FC28
	// (set) Token: 0x06008F58 RID: 36696 RVA: 0x00361A30 File Offset: 0x0035FC30
	public UIBasicSprite.FillDirection FillDirection
	{
		get
		{
			return this.fillDirection;
		}
		set
		{
			this.fillDirection = value;
			base.SetDirty();
		}
	}

	// Token: 0x1700114F RID: 4431
	// (get) Token: 0x06008F59 RID: 36697 RVA: 0x00361A3F File Offset: 0x0035FC3F
	// (set) Token: 0x06008F5A RID: 36698 RVA: 0x00361A47 File Offset: 0x0035FC47
	[XuiXmlAttribute("sourceaspectratiorespectpivot", false)]
	public bool SourceAspectRatioRespectPivot
	{
		get
		{
			return this.sourceAspectRatioRespectPivot;
		}
		set
		{
			if (this.sourceAspectRatioRespectPivot == value)
			{
				return;
			}
			this.sourceAspectRatioRespectPivot = value;
			base.SetDirty();
		}
	}

	// Token: 0x06008F5B RID: 36699 RVA: 0x00361A60 File Offset: 0x0035FC60
	public XUiV_TextureBased(XUi _xui, string _id)
		: base(_xui, _id)
	{
	}

	// Token: 0x06008F5C RID: 36700 RVA: 0x00361A9F File Offset: 0x0035FC9F
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void createComponents(GameObject _go)
	{
		base.createComponents(_go);
		_go.AddComponent<UITexture>();
	}

	// Token: 0x06008F5D RID: 36701 RVA: 0x00361AB0 File Offset: 0x0035FCB0
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void captureComponents()
	{
		base.captureComponents();
		this.widget = (this.uiTexture = this.uiTransform.gameObject.GetComponent<UITexture>());
	}

	// Token: 0x06008F5E RID: 36702 RVA: 0x00361AE4 File Offset: 0x0035FCE4
	public void CreateMaterial(string _shaderName = "Unlit/Transparent Colored Emissive TextureArray")
	{
		Shader shader = GlobalAssets.FindShader(_shaderName);
		if (shader == null)
		{
			Log.Error("Could not find shader " + _shaderName);
			return;
		}
		this.Material = new Material(shader);
		this.isCreatedMaterial = true;
	}

	// Token: 0x06008F5F RID: 36703 RVA: 0x00361B25 File Offset: 0x0035FD25
	public override void Cleanup()
	{
		base.Cleanup();
		if (!this.isCreatedMaterial)
		{
			return;
		}
		global::UnityEngine.Object.Destroy(this.material);
		this.material = null;
		this.isCreatedMaterial = false;
	}

	// Token: 0x06008F60 RID: 36704 RVA: 0x00360F49 File Offset: 0x0035F149
	public override void InitView()
	{
		base.InitView();
		this.updateData();
	}

	// Token: 0x06008F61 RID: 36705 RVA: 0x00361B50 File Offset: 0x0035FD50
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateData()
	{
		if (this.forceTextureUpdate)
		{
			this.uiTexture.mainTexture = null;
			this.forceTextureUpdate = false;
		}
		this.uiTexture.enabled = this.texture != null;
		this.uiTexture.mainTexture = this.texture;
		this.uiTexture.color = base.opacityModColor(this.color);
		this.uiTexture.keepAspectRatio = this.keepAspectRatio;
		this.uiTexture.aspectRatio = this.aspectRatio;
		this.uiTexture.fixedAspect = this.keepSourceAspectRatio;
		this.uiTexture.fixedAspectRespectPivot = this.sourceAspectRatioRespectPivot;
		this.uiTexture.SetDimensions(this.size.x, this.size.y);
		this.uiTexture.type = this.type;
		this.uiTexture.border = this.border;
		this.uiTexture.uvRect = this.uvRect;
		this.uiTexture.flip = this.flip;
		this.uiTexture.centerType = (this.fillCenter ? UIBasicSprite.AdvancedType.Sliced : UIBasicSprite.AdvancedType.Invisible);
		this.uiTexture.fillDirection = this.fillDirection;
		this.uiTexture.material = this.material;
		base.updateData();
	}

	// Token: 0x06008F62 RID: 36706 RVA: 0x00361C9F File Offset: 0x0035FE9F
	public void ForceTextureUpdate()
	{
		this.forceTextureUpdate = true;
		base.SetDirty();
	}

	// Token: 0x06008F63 RID: 36707 RVA: 0x00361CAE File Offset: 0x0035FEAE
	public virtual void UnloadTexture()
	{
		if (this.Texture == null)
		{
			return;
		}
		this.uiTexture.mainTexture = null;
		this.texture = null;
		base.SetDirty();
	}

	// Token: 0x06008F64 RID: 36708 RVA: 0x00361CD8 File Offset: 0x0035FED8
	[XuiXmlAttribute("material", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeMaterial(string _value)
	{
		this.xui.LoadData<Material>(_value, delegate(Material _o)
		{
			this.material = new Material(_o);
		});
	}

	// Token: 0x06008F65 RID: 36709 RVA: 0x00361CF4 File Offset: 0x0035FEF4
	[XuiXmlAttribute("rect_offset", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeRectOffset(Vector2 _value)
	{
		Rect uvrect = this.UVRect;
		uvrect.x = _value.x;
		uvrect.y = _value.y;
		this.UVRect = uvrect;
	}

	// Token: 0x06008F66 RID: 36710 RVA: 0x00361D2C File Offset: 0x0035FF2C
	[XuiXmlAttribute("rect_size", false)]
	[PublicizedFrom(EAccessModifier.Private)]
	public void attributeRectSize(Vector2 _value)
	{
		Rect uvrect = this.UVRect;
		uvrect.width = _value.x;
		uvrect.height = _value.y;
		this.UVRect = uvrect;
	}

	// Token: 0x04006915 RID: 26901
	[PublicizedFrom(EAccessModifier.Protected)]
	public UITexture uiTexture;

	// Token: 0x04006916 RID: 26902
	[PublicizedFrom(EAccessModifier.Private)]
	public Texture texture;

	// Token: 0x04006917 RID: 26903
	[PublicizedFrom(EAccessModifier.Private)]
	public Material material;

	// Token: 0x04006918 RID: 26904
	[PublicizedFrom(EAccessModifier.Private)]
	public Rect uvRect = new Rect(0f, 0f, 1f, 1f);

	// Token: 0x04006919 RID: 26905
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector4 border = Vector4.zero;

	// Token: 0x0400691A RID: 26906
	[PublicizedFrom(EAccessModifier.Private)]
	public Color color = Color.white;

	// Token: 0x0400691B RID: 26907
	[PublicizedFrom(EAccessModifier.Private)]
	public UIBasicSprite.FillDirection fillDirection;

	// Token: 0x0400691C RID: 26908
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isCreatedMaterial;

	// Token: 0x0400691D RID: 26909
	[PublicizedFrom(EAccessModifier.Private)]
	public bool forceTextureUpdate;

	// Token: 0x0400691E RID: 26910
	[PublicizedFrom(EAccessModifier.Private)]
	public bool sourceAspectRatioRespectPivot;
}
