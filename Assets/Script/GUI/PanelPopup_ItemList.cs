using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 아이템 목록
/// - 선택하면 부모 객체에 알린다.
/// </summary>

public class PanelPopup_ItemList : MonoBehaviour
{

    public _SJ_GO_FUNC func_sel = new();
    
    // 1필터 , 1 정렬로 열기
    static public void OpenItemList( MonoBehaviour mono , string str_func_sel , 
        SortFilterItem._FILTER filter = null , SortFilterItem._SORT sort = null , List<ItemBase> items_custom = null )
    {
        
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
