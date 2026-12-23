using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 아이템 목록
/// - 선택하면 부모 객체에 알린다.
/// </summary>

public class PanelPopup_ItemList : MonoBehaviour
{
    public _SJ_GO_FUNC func_sel = new();
    public List<ItemBase> itemBases;
    public SJ_UIListItem uIListItem;
    bool sel_close;
    // 1필터 , 1 정렬로 열기
    static public void OpenItemList( string panel_name , MonoBehaviour mono , string str_func_sel , int mode , _ITEM_TYPE type = _ITEM_TYPE.None , 
        SortFilterItem._FILTER filter = null , SortFilterItem._SORT sort = null , bool sel_close = true , List<ItemBase> items_custom = null )
    {
        GameObject go = SJ_UnityUIMng_Curve.Open( panel_name );
        PanelPopup_ItemList panelPopup_ItemList = go.GetComponent<PanelPopup_ItemList>();

        panelPopup_ItemList.UpdateItem( mono , str_func_sel , mode , type , filter ,  sort , sel_close , items_custom );
    }

    public void UpdateItem( MonoBehaviour mono , string str_func_sel , int mode , _ITEM_TYPE type = _ITEM_TYPE.None , 
        SortFilterItem._FILTER filter = null , SortFilterItem._SORT sort = null , bool sel_close = true , List<ItemBase> items_custom = null )
    {
        this.sel_close = sel_close;
        func_sel.SetMono( mono , str_func_sel );
        if( items_custom != null )
        {
            itemBases = items_custom;
        }
        else
        {
            itemBases = Player.GetItems( mode , type , filter , sort );
        }
        uIListItem.Listing( itemBases );
    }

    public void OnBT_Item( GameObject go )
    {
        UIItem_Item uIItem = go.GetComponent<UIItem_Item>();
        func_sel.Func( uIItem.itemBase );
        if( sel_close ) SJ_UnityUIMng_Curve.CloseOne();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
