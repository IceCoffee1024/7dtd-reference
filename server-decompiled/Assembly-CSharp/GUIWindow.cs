using System;
using UnityEngine;

// Token: 0x0200124B RID: 4683
public abstract class GUIWindow
{
	// Token: 0x06009518 RID: 38168 RVA: 0x003883D3 File Offset: 0x003865D3
	[PublicizedFrom(EAccessModifier.Protected)]
	public GUIWindow(string _id)
	{
		this.Id = _id;
	}

	// Token: 0x06009519 RID: 38169 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void OnGUI()
	{
	}

	// Token: 0x0600951A RID: 38170 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Update()
	{
	}

	// Token: 0x0600951B RID: 38171 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void OnOpen()
	{
	}

	// Token: 0x0600951C RID: 38172 RVA: 0x003883ED File Offset: 0x003865ED
	public virtual void OnClose()
	{
		Action onWindowClose = this.OnWindowClose;
		if (onWindowClose != null)
		{
			onWindowClose();
		}
		this.OnWindowClose = null;
	}

	// Token: 0x0600951D RID: 38173 RVA: 0x00388407 File Offset: 0x00386607
	public virtual PlayerActionsBase GetActionSet()
	{
		return this.playerUI.playerInput.GUIActions;
	}

	// Token: 0x0600951E RID: 38174 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool HasActionSet()
	{
		return true;
	}

	// Token: 0x0600951F RID: 38175 RVA: 0x0038841C File Offset: 0x0038661C
	public override bool Equals(object _obj)
	{
		GUIWindow guiwindow = _obj as GUIWindow;
		return guiwindow != null && guiwindow.Id.Equals(this.Id);
	}

	// Token: 0x06009520 RID: 38176 RVA: 0x00388446 File Offset: 0x00386646
	public override int GetHashCode()
	{
		return this.Id.GetHashCode();
	}

	// Token: 0x06009521 RID: 38177 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Cleanup()
	{
	}

	// Token: 0x06009522 RID: 38178 RVA: 0x00388454 File Offset: 0x00386654
	public static Matrix4x4 UiScaleMatrix(out float _targetScale, out float _actualScale, float _x = 0f, float _y = 0f, float _clampMin = 0.4f, float _clampMax = 2f)
	{
		_targetScale = (float)Screen.height / 1080f;
		_targetScale *= GameOptionsManager.GetActiveUiScale();
		_actualScale = Utils.FastClamp(_targetScale, _clampMin, _clampMax);
		Matrix4x4 matrix = GUI.matrix;
		GUI.matrix = Matrix4x4.TRS(new Vector3(_x, _y), Quaternion.identity, new Vector3(_actualScale, _actualScale, 1f));
		return matrix;
	}

	// Token: 0x04006FB5 RID: 28597
	public readonly string Id;

	// Token: 0x04006FB6 RID: 28598
	public bool bActionSetEnabled;

	// Token: 0x04006FB7 RID: 28599
	public bool isShowing;

	// Token: 0x04006FB8 RID: 28600
	public bool isModal;

	// Token: 0x04006FB9 RID: 28601
	public bool alwaysUsesMouseCursor;

	// Token: 0x04006FBA RID: 28602
	public bool isEscClosable;

	// Token: 0x04006FBB RID: 28603
	public bool isInputActive;

	// Token: 0x04006FBC RID: 28604
	public GUIWindowManager windowManager;

	// Token: 0x04006FBD RID: 28605
	public LocalPlayerUI playerUI;

	// Token: 0x04006FBE RID: 28606
	public string openWindowOnEsc = string.Empty;

	// Token: 0x04006FBF RID: 28607
	public Action OnWindowClose;
}
