using UnityEngine;
using UnityEngine.EventSystems;

public class DragDrop : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IDropHandler
{
	private Camera uiCamera;

	private RectTransform rectTransform;

	private CanvasGroup canvasGroup;

	private HorizontalScrollView horizontalScrollView;

	private void Awake()
	{
		uiCamera = Camera.main;
		rectTransform = ((Component)this).GetComponent<RectTransform>();
		canvasGroup = ((Component)this).GetComponent<CanvasGroup>();
		horizontalScrollView = GameObject.Find("GameCode").GetComponent<HorizontalScrollView>();
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		((Component)this).transform.SetParent(GameObject.Find("FonPanel Tools 2 lvl").transform, false);
		((Component)this).transform.SetAsLastSibling();
		canvasGroup.blocksRaycasts = false;
	}

	public void OnDrag(PointerEventData eventData)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Vector3 position = default;
		RectTransformUtility.ScreenPointToWorldPointInRectangle(rectTransform, eventData.position, uiCamera, ref position);
		((Transform)rectTransform).position = position;
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		canvasGroup.blocksRaycasts = true;
		if (((Object)((Component)this).transform.parent).name != "ContentBlockPoints" && ((Object)((Component)this).transform.parent).name != "ContentPoints")
		{
			((Component)this).transform.SetParent(GameObject.Find("ContentPoints").transform, false);
			((Component)this).transform.SetAsLastSibling();
			horizontalScrollView.AddPrefabInContentStatus("Датчик №" + ((Object)((Component)this).gameObject).name + " был перенесен в список точек.");
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	public void OnDrop(PointerEventData eventData)
	{
	}
}
