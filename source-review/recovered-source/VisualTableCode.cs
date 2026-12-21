using System;
using System.Collections.Generic;
using System.Data;
using UnityEngine;
using UnityEngine.UI;

public class VisualTableCode : MonoBehaviour
{
	public DataTable dTable;

	public RectTransform Content;

	public GameObject EmptyCol;

	public GameObject EmptyInputField;

	public GameObject CloseTableRight;

	[NonSerialized]
	public float maxBaseNumber;

	private int Opening2;

	private HorizontalScrollView horizontalScrollView;

	private ButtonInEdit buttonInEdit;

	private ButtonInLoad buttonInLoad;

	private Lvl1 lvl1;

	private Lvl2 lvl2;

	[SerializeField]
	private List<float> numeric = new List<float>();

	public float numPrognos;

	private void Awake()
	{
		horizontalScrollView = ((Component)this).GetComponent<HorizontalScrollView>();
		buttonInEdit = ((Component)this).GetComponent<ButtonInEdit>();
		buttonInLoad = ((Component)this).GetComponent<ButtonInLoad>();
		lvl1 = ((Component)this).GetComponent<Lvl1>();
		lvl2 = ((Component)this).GetComponent<Lvl2>();
	}

	public void PrintVisualDataTable(DataTable _dTable)
	{
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		Opening2++;
		if (Opening2 > 1)
		{
			lvl1.ChanginLVL = true;
		}
		dTable = _dTable;
		buttonInLoad.CountDetectors = dTable.Columns.Count - 1;
		lvl2.AllPointsInSpisok();
		lvl2.FullPanelBlock();
		if (((Component)Content).transform.childCount != 0)
		{
			foreach (Transform item in (Transform)Content)
			{
				Object.Destroy((Object)(object)((Component)item).gameObject);
			}
			horizontalScrollView.DestroyColl();
			horizontalScrollView.DestroyRow();
		}
		for (int i = 0; i < dTable.Columns.Count; i++)
		{
			GameObject val = Object.Instantiate<GameObject>(EmptyCol);
			val.transform.SetParent((Transform)(object)Content, false);
			((Object)val).name = "Столбец " + i;
			for (int j = -1; j < dTable.Rows.Count; j++)
			{
				GameObject val2 = Object.Instantiate<GameObject>(EmptyInputField);
				val2.transform.SetParent(val.transform);
				val2.transform.localScale = Vector3.one;
				InputField component = val2.GetComponent<InputField>();
				if (j == -1)
				{
					((Object)val2).name = "Header";
					component.text = dTable.Columns[i].ToString();
					horizontalScrollView.AddPrefabInList(dTable.Columns[i].ToString(), "coll");
				}
				else
				{
					((Object)val2).name = "Cтрока " + j;
					component.text = dTable.Rows[j][i].ToString();
					if (i == 0)
					{
						horizontalScrollView.AddPrefabInList(dTable.Rows[j][0].ToString(), "row");
					}
				}
				Vector3 localScale = val2.transform.localScale;
				localScale.z = 0f;
				val2.transform.localPosition = localScale;
			}
		}
	}

	public void EditdTable(int EditCol, int EditRow, string finishedText)
	{
		HorizontalLayoutGroup component = ((Component)Content).GetComponent<HorizontalLayoutGroup>();
		((HorizontalOrVerticalLayoutGroup)component).childControlWidth = false;
		((HorizontalOrVerticalLayoutGroup)component).childControlWidth = true;
		if (EditRow == -1)
		{
			dTable.Columns[EditCol].ColumnName = finishedText;
		}
		else
		{
			dTable.Rows[EditRow][EditCol] = finishedText;
		}
		CloseTable();
		PrintVisualDataTable(dTable);
		int value = buttonInEdit.tableNameDD.value;
		string text = buttonInEdit.tableNameDD.options[value].text;
		buttonInEdit.textNameTable.text = text;
		CloseTableRight.SetActive(true);
	}

	public void MinusColl(int index)
	{
		horizontalScrollView.AddPrefabInContentStatus("Столбец \"" + dTable.Columns[index].ToString() + "\" был удален.");
		dTable.Columns.RemoveAt(index);
		PrintVisualDataTable(dTable);
	}

	public void PlusRow(string autovalue)
	{
		dTable.Rows.Add();
		if (autovalue == "true")
		{
			horizontalScrollView.AddPrefabInList("", "row");
			for (int i = 0; i < dTable.Columns.Count; i++)
			{
				float num = AddRowValue(i);
				DataRowCollection rows = dTable.Rows;
				rows[rows.Count - 1][i] = num;
			}
		}
		else
		{
			horizontalScrollView.AddPrefabInList("", "row");
			for (int j = 0; j < dTable.Columns.Count; j++)
			{
				dTable.Rows[dTable.Rows.Count - 1][j] = "-1";
			}
		}
		PrintVisualDataTable(dTable);
	}

	public void MinusRow(int index)
	{
		horizontalScrollView.AddPrefabInContentStatus("Строка \"" + dTable.Rows[index][0].ToString() + "\" была удалена.");
		dTable.Rows.RemoveAt(index);
		PrintVisualDataTable(dTable);
	}

	public void CloseTable()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (!buttonInEdit.isChanged)
		{
			buttonInEdit.SavePanel.SetActive(true);
			return;
		}
		if (((Component)Content).transform.childCount != 0)
		{
			foreach (Transform item in (Transform)Content)
			{
				Object.Destroy((Object)(object)((Component)item).gameObject);
			}
			horizontalScrollView.DestroyColl();
			horizontalScrollView.DestroyRow();
		}
		CloseTableRight.SetActive(false);
		buttonInEdit.textNameTable.text = "Name Table";
	}

	private float AddRowValue(int coll)
	{
		numeric = new List<float>();
		foreach (DataRow row in dTable.Rows)
		{
			if (row != dTable.Rows[dTable.Rows.Count - 1])
			{
				object obj = row[coll];
				if (obj == null || obj is DBNull)
				{
					return 0f;
				}
				float item = (float)Convert.ToDouble(obj);
				numeric.Add(item);
			}
		}
		if (coll == 0)
		{
			numPrognos++;
			return numPrognos;
		}
		float num = 0f;
		for (int i = 0; i < numeric.Count - 1; i++)
		{
			float num2 = numeric[i] - numeric[i + 1];
			if (num2 > num)
			{
				num = num2;
			}
		}
		Random random = new Random();
		double num3 = num + num;
		double num4 = random.NextDouble();
		float num5 = (float)((double)(0f - num) + num4 * num3);
		List<float> list = numeric;
		return (float)Math.Round(list[list.Count - 1] + num5, 4);
	}
}
