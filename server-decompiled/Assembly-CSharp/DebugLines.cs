using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x020011C1 RID: 4545
public class DebugLines : MonoBehaviour
{
	// Token: 0x060090FB RID: 37115 RVA: 0x00369CC6 File Offset: 0x00367EC6
	public static DebugLines Create(string _name, Transform _parentT, Color _color1, Color _color2, float _width1, float _width2, float _duration)
	{
		DebugLines debugLines = DebugLines.Create(_name, _parentT);
		debugLines.duration = _duration;
		LineRenderer lineRenderer = debugLines.line;
		lineRenderer.startColor = _color1;
		lineRenderer.startWidth = _width1;
		lineRenderer.endColor = _color2;
		lineRenderer.endWidth = _width2;
		return debugLines;
	}

	// Token: 0x060090FC RID: 37116 RVA: 0x00369CFC File Offset: 0x00367EFC
	public static DebugLines Create(string _name, Transform _parentT, Vector3 _pos1, Vector3 _pos2, Color _color1, Color _color2, float _width1, float _width2, float _duration)
	{
		DebugLines debugLines = DebugLines.Create(_name, _parentT);
		debugLines.duration = _duration;
		LineRenderer lineRenderer = debugLines.line;
		lineRenderer.startColor = _color1;
		lineRenderer.startWidth = _width1;
		lineRenderer.endColor = _color2;
		lineRenderer.endWidth = _width2;
		lineRenderer.positionCount = 2;
		lineRenderer.SetPosition(0, _pos1 - Origin.position);
		lineRenderer.SetPosition(1, _pos2 - Origin.position);
		return debugLines;
	}

	// Token: 0x060090FD RID: 37117 RVA: 0x00369D68 File Offset: 0x00367F68
	public static DebugLines CreateAttached(string _name, Transform _parentT, Vector3 _pos1, Vector3 _pos2, Color _color1, Color _color2, float _width1, float _width2, float _duration)
	{
		DebugLines debugLines = DebugLines.Create(_name, _parentT);
		debugLines.duration = _duration;
		LineRenderer lineRenderer = debugLines.line;
		lineRenderer.useWorldSpace = false;
		lineRenderer.startColor = _color1;
		lineRenderer.startWidth = _width1;
		lineRenderer.endColor = _color2;
		lineRenderer.endWidth = _width2;
		lineRenderer.positionCount = 2;
		Vector3 vector = _parentT.InverseTransformPoint(_pos1 - Origin.position);
		lineRenderer.SetPosition(0, vector);
		Vector3 vector2 = _parentT.InverseTransformPoint(_pos2 - Origin.position);
		lineRenderer.SetPosition(1, vector2);
		return debugLines;
	}

	// Token: 0x060090FE RID: 37118 RVA: 0x00369DEC File Offset: 0x00367FEC
	[PublicizedFrom(EAccessModifier.Private)]
	public static DebugLines Create(string _name, Transform _parentT)
	{
		DebugLines debugLines = null;
		string text = "DebugLines";
		if (_name != null)
		{
			text += _name;
			DebugLines.lines.TryGetValue(_name, out debugLines);
		}
		if (!debugLines)
		{
			GameObject gameObject = global::UnityEngine.Object.Instantiate<GameObject>((GameObject)Resources.Load("Prefabs/Debug/DebugLines"), _parentT);
			gameObject.name = text;
			debugLines = gameObject.transform.GetComponent<DebugLines>();
			if (_name != null)
			{
				debugLines.keyName = _name;
				DebugLines.lines[_name] = debugLines;
			}
		}
		else
		{
			debugLines.transform.SetParent(_parentT, false);
		}
		debugLines.line = debugLines.GetComponent<LineRenderer>();
		debugLines.line.positionCount = 0;
		return debugLines;
	}

	// Token: 0x060090FF RID: 37119 RVA: 0x00369E88 File Offset: 0x00368088
	public void AddPoint(Vector3 _pos)
	{
		int positionCount = this.line.positionCount;
		this.line.positionCount = positionCount + 1;
		Vector3 vector = _pos - Origin.position;
		if (!this.line.useWorldSpace)
		{
			vector = base.transform.InverseTransformPoint(vector);
		}
		this.line.SetPosition(positionCount, vector);
	}

	// Token: 0x06009100 RID: 37120 RVA: 0x00369EE4 File Offset: 0x003680E4
	public void AddCube(Vector3 _cornerPos1, Vector3 _cornerPos2)
	{
		Vector3 vector = _cornerPos1;
		Vector3 vector2 = _cornerPos2 - _cornerPos1;
		this.AddPoint(vector);
		vector.x += vector2.x;
		this.AddPoint(vector);
		vector.y += vector2.y;
		this.AddPoint(vector);
		vector.y -= vector2.y;
		this.AddPoint(vector);
		vector.z += vector2.z;
		this.AddPoint(vector);
		vector.y += vector2.y;
		this.AddPoint(vector);
		vector.y -= vector2.y;
		this.AddPoint(vector);
		vector.x -= vector2.x;
		this.AddPoint(vector);
		vector.y += vector2.y;
		this.AddPoint(vector);
		vector.y -= vector2.y;
		this.AddPoint(vector);
		vector.z -= vector2.z;
		this.AddPoint(vector);
		vector.y += vector2.y;
		this.AddPoint(vector);
		vector.x += vector2.x;
		this.AddPoint(vector);
		vector.z += vector2.z;
		this.AddPoint(vector);
		vector.x -= vector2.x;
		this.AddPoint(vector);
		vector.z -= vector2.z;
		this.AddPoint(vector);
	}

	// Token: 0x06009101 RID: 37121 RVA: 0x0036A06A File Offset: 0x0036826A
	[PublicizedFrom(EAccessModifier.Private)]
	public void Update()
	{
		this.duration -= Time.deltaTime;
		if (this.duration <= 0f)
		{
			global::UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	// Token: 0x06009102 RID: 37122 RVA: 0x0036A096 File Offset: 0x00368296
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDestroy()
	{
		if (this.keyName != null)
		{
			DebugLines.lines.Remove(this.keyName);
		}
	}

	// Token: 0x04006B24 RID: 27428
	public static Vector3 InsideOffsetV = new Vector3(0.05f, 0.05f, 0.05f);

	// Token: 0x04006B25 RID: 27429
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public const string cName = "DebugLines";

	// Token: 0x04006B26 RID: 27430
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public static Dictionary<string, DebugLines> lines = new Dictionary<string, DebugLines>();

	// Token: 0x04006B27 RID: 27431
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public string keyName;

	// Token: 0x04006B28 RID: 27432
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public float duration;

	// Token: 0x04006B29 RID: 27433
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public LineRenderer line;
}
