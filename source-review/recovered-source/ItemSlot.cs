using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour, IDropHandler, IEventSystemHandler
{
	private HorizontalScrollView horizontalScrollView;

	private Lvl2 lvl2;

	private void Start()
	{
		horizontalScrollView = GameObject.Find("GameCode").GetComponent<HorizontalScrollView>();
		lvl2 = GameObject.Find("GameCode").GetComponent<Lvl2>();
	}

	private void FixedUpdate()
	{
		if ((Object)(object)((Component)this).transform.Find("Text countPoint") != (Object)null)
		{
			((Component)((Component)this).transform.Find("Text countPoint")).GetComponent<Text>().text = ((Component)this).transform.Find("Scroll View PointsSpisok/Viewport/ContentBlockPoints").childCount.ToString();
		}
		switch (((Object)((Component)this).gameObject).name)
		{
		case "А":
			lvl2.countPointInBlock[0] = ((Component)this).transform.Find("Scroll View PointsSpisok/Viewport/ContentBlockPoints").childCount;
			break;
		case "Б":
			lvl2.countPointInBlock[1] = ((Component)this).transform.Find("Scroll View PointsSpisok/Viewport/ContentBlockPoints").childCount;
			break;
		case "В":
			lvl2.countPointInBlock[2] = ((Component)this).transform.Find("Scroll View PointsSpisok/Viewport/ContentBlockPoints").childCount;
			break;
		case "Г":
			lvl2.countPointInBlock[3] = ((Component)this).transform.Find("Scroll View PointsSpisok/Viewport/ContentBlockPoints").childCount;
			break;
		case "Д":
			lvl2.countPointInBlock[4] = ((Component)this).transform.Find("Scroll View PointsSpisok/Viewport/ContentBlockPoints").childCount;
			break;
		case "N":
			lvl2.countPointInBlock[5] = ((Component)this).transform.Find("Scroll View PointsSpisok/Viewport/ContentBlockPoints").childCount;
			break;
		}
	}

	public void OnDrop(PointerEventData eventData)
	{
		if (!(((Object)eventData.pointerDrag).name == "Scroll View PointsSpisok") && !(((Object)eventData.pointerDrag).name == "Scroll View BlocksSpisok") && !(((Object)eventData.pointerDrag).name == "Scrollbar Vertical") && !(((Object)eventData.pointerDrag).name == "Text countPoint") && (Object)(object)eventData.pointerDrag != (Object)null)
		{
			Transform val = ((Component)this).transform.Find("Scroll View PointsSpisok/Viewport/ContentBlockPoints");
			Transform val2 = ((Component)this).transform.Find("Viewport/ContentPoints");
			if ((Object)(object)val != (Object)null)
			{
				eventData.pointerDrag.transform.SetParent(val, false);
				horizontalScrollView.AddPrefabInContentStatus("Датчик №" + ((Object)eventData.pointerDrag).name + " был перенесен в блок " + ((Object)((Component)this).gameObject).name);
			}
			else if ((Object)(object)val2 != (Object)null)
			{
				eventData.pointerDrag.transform.SetParent(val2, false);
				horizontalScrollView.AddPrefabInContentStatus("Датчик №" + ((Object)eventData.pointerDrag).name + " был перенесен в список точек.");
			}
		}
	}
}
