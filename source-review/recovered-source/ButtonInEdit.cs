using System;
using System.Collections.Generic;
using System.Data;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ButtonInEdit : MonoBehaviour
{
	public GameObject CheckMarktrue;

	public GameObject CheckMarkfalse;

	public Dropdown tableNameDD;

	public GameObject contentColl;

	public GameObject contentRow;

	public Text textNameTable;

	public GameObject DeletePanel;

	public Dropdown TypeDelete;

	public Dropdown NameDelete;

	public GameObject SavePanel;

	[NonSerialized]
	public bool isChanged = true;

	private VisualTableCode visualTableCode;

	private Connections connections;

	private Lvl2 lvl2;

	private Lvl4 lvl4;

	private void Awake()
	{
		visualTableCode = ((Component)this).GetComponent<VisualTableCode>();
		connections = ((Component)this).GetComponent<Connections>();
		lvl2 = ((Component)this).GetComponent<Lvl2>();
		lvl4 = ((Component)this).GetComponent<Lvl4>();
		((UnityEvent<int>)(object)TypeDelete.onValueChanged).AddListener((UnityAction<int>)TextNameDelete);
	}

	public void AddClick()
	{
		isChanged = false;
		if (tableNameDD.options.Count > 0 && contentColl.transform.childCount > 0)
		{
			if (CheckMarktrue.activeSelf)
			{
				visualTableCode.PlusRow("true");
			}
			else
			{
				visualTableCode.PlusRow("false");
			}
		}
	}

	public void ClickMarkAddValues()
	{
		if (CheckMarktrue.activeSelf)
		{
			CheckMarktrue.SetActive(false);
			CheckMarkfalse.SetActive(true);
		}
		else
		{
			CheckMarktrue.SetActive(true);
			CheckMarkfalse.SetActive(false);
		}
	}

	public void DeleteClick()
	{
		DeletePanel.SetActive(true);
		SavePanel.SetActive(false);
		int value = TypeDelete.value;
		TextNameDelete(value);
	}

	private void TextNameDelete(int select)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		List<string> list = new List<string>();
		foreach (Transform item in contentColl.transform)
		{
			Text component = ((Component)item).GetComponent<Text>();
			list.Add(component.text);
		}
		List<string> list2 = new List<string>();
		foreach (Transform item2 in contentRow.transform)
		{
			Text component2 = ((Component)item2).GetComponent<Text>();
			list2.Add(component2.text);
		}
		NameDelete.ClearOptions();
		if (list.Count != 0 && select == 0)
		{
			NameDelete.AddOptions(list);
		}
		else if (list2.Count != 0 && select == 1)
		{
			NameDelete.AddOptions(list2);
		}
	}

	public void DeleteDeleteClick()
	{
		isChanged = false;
		if (NameDelete.options.Count > 0)
		{
			int value = TypeDelete.value;
			int value2 = NameDelete.value;
			switch (value)
			{
			case 0:
				visualTableCode.MinusColl(value2);
				break;
			case 1:
				visualTableCode.MinusRow(value2);
				break;
			}
			NameDelete.options.RemoveAt(value2);
			if (NameDelete.options.Count > 0)
			{
				NameDelete.value = Mathf.Clamp(value2, 0, NameDelete.options.Count - 1);
			}
			NameDelete.RefreshShownValue();
		}
	}

	public void CloseMenu()
	{
		DeletePanel.SetActive(false);
		SavePanel.SetActive(false);
	}

	public void SaveButtonClick()
	{
		isChanged = true;
		DeletePanel.SetActive(false);
		SavePanel.SetActive(false);
		connections.Save_Click();
	}

	public void ShowTable()
	{
		if (tableNameDD.options.Count > 0 && isChanged)
		{
			int value = tableNameDD.value;
			string text = tableNameDD.options[value].text;
			textNameTable.text = text;
			connections.ReadTableInSQL(text);
			VisualTableCode visualTableCode = this.visualTableCode;
			DataRowCollection rows = this.visualTableCode.dTable.Rows;
			visualTableCode.numPrognos = Convert.ToSingle(rows[rows.Count - 1][0]);
			this.visualTableCode.CloseTableRight.SetActive(true);
			lvl2.AllPointsInSpisok();
			lvl4.SpisokPoints();
		}
		if (tableNameDD.options.Count > 0 && !isChanged && contentColl.transform.childCount > 0)
		{
			SavePanel.SetActive(true);
		}
	}

	public void NoSaveButClose()
	{
		isChanged = true;
		visualTableCode.CloseTable();
		SavePanel.SetActive(false);
		textNameTable.text = "Name Table";
	}

	public void SaveButClose()
	{
		isChanged = true;
		SaveButtonClick();
		visualTableCode.CloseTable();
		SavePanel.SetActive(false);
		textNameTable.text = "Name Table";
	}
}
