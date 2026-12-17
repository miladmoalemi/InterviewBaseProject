using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI
{
    public sealed class ShopScrollRect : ScrollRect
    {
        // Keep horizontal tab swipes working over the vertical catalog.
        public override void OnEndDrag(PointerEventData eventData)
        {
            base.OnEndDrag(eventData);
            Vector2 delta = eventData.position - eventData.pressPosition;
            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
                GetComponentInParent<TabPanel>().OnEndDrag(eventData);
        }
    }
}
