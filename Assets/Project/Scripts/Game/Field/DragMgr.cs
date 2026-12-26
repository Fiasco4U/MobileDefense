using UnityEngine;
using UnityEngine.EventSystems;

public class DragMgr : Singleton<DragMgr>
{
    UnitBase unit;
    int pointerId;

    public void Press(PointerEventData eventData)
    {
        if (unit != null)
        {
            return;
        }

        UnitBase target = BattleMgr.instance.GetUnit(BattleMgr.instance.GetCellIndex(GetWorld(eventData.position)));

        if (target == null)
        {
            return;
        }

        if (!BattleMgr.instance.CanDrag(target))
        {
            ShowRefuse(target);

            return;
        }

        unit = target;
        pointerId = eventData.pointerId;

        unit.SetDrag(true);
    }

    public void Drag(PointerEventData eventData)
    {
        if (unit == null || eventData.pointerId != pointerId)
        {
            return;
        }

        Vector3 position = GetWorld(eventData.position);

        unit.MoveDrag(position);

        BattleMgr.instance.SetCellHighlight(BattleMgr.instance.GetCellIndex(position));
    }

    public void Release(PointerEventData eventData)
    {
        if (unit == null || eventData.pointerId != pointerId)
        {
            return;
        }

        UnitBase target = unit;
        int cell = BattleMgr.instance.GetCellIndex(GetWorld(eventData.position));

        ClearDrag();

        if (!BattleMgr.instance.DropUnit(target, cell))
        {
            target.ReturnToCell();
        }
    }

    public void CancelDrag()
    {
        if (unit == null)
        {
            return;
        }

        unit.ReturnToCell();

        ClearDrag();
    }

    void ClearDrag()
    {
        unit.SetDrag(false);
        unit = null;

        BattleMgr.instance.SetCellHighlight(-1);
    }

    void ShowRefuse(UnitBase target)
    {
        if (target.IsDown())
        {
            ToastMgr.instance.Show("TOAST_TXT_DOWN");
        }
        else if (BattleMgr.instance.GetState() == BattleState.Battle)
        {
            ToastMgr.instance.Show("TOAST_TXT_SWAP_LOCK");
        }
    }

    Vector3 GetWorld(Vector2 screen)
    {
        Vector3 position = BattleMgr.instance.GetCamera().ScreenToWorldPoint(screen);

        position.z = 0f;

        return position;
    }

    public bool IsDragging()
    {
        return unit != null;
    }
}
