using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 인벤토리 , 창고 , 가방
/// 
///  dic 구성
/// key 1: 대분류 , key 2 : csv_id , 목록해쉬
/// 
/// 인벤으로 들어오기 전까지는  uid 없음 
///  외부에서 미리 만든 아이템도 일단 uid 는 없음 , 반드시 플레이어가 최초 입수 해야 한다.
/// 최초 들어오면 uid 만들기
/// 그 후 [창고] <-> [던전인벤]  상호 이동 가능
/// 
/// </summary>

public class PlayerInventory
{
    public int MAX = 10;
    public Dictionary< _ITEM_TYPE , Dictionary<int, List<ItemBase>> > dic = new();

    public ItemBase AddNew( int csv_id , int count = 1 )
    {
        CSV_Item csv = GTF_CSV.csv_ItemPage_ALL.Find_Int( csv_id ) as CSV_Item;
        if( csv == null )
        {
            Debug.LogError( "CSV_Item csv == null : " + csv_id );
            return null;
        }
        ItemBase item = ItemBase.InstItemBase( csv_id );
        item.cur_count = count;

        AddNew( item );

        return item;
    }

    public void AddNew( ItemBase item )
    {
        // 장비라면 uid 를 새로 만든다.
        if( item.OnGet_ITEM_TYPE() == _ITEM_TYPE.Equip && item.UID < 1 )
        {
            item.UID = MakingMain.Make_UID( typeof(ItemBase) );
        }
        List<ItemBase> lt = FindHSItem( item.OnGet_ITEM_TYPE() , item.csv.ID_int );
        AddHSItem( item , lt );
    }

    public List<ItemBase> FindHSItem( ItemBase item )
    {
        return FindHSItem( item.OnGet_ITEM_TYPE() , item.csv.ID_int );
    }

    public List<ItemBase> FindHSItem( _ITEM_TYPE type , int csv_id )
    {
        Dictionary<int, List<ItemBase>> d_id_hs = null;
        if( dic.TryGetValue( type , out d_id_hs ) == false )
        {
            d_id_hs = new();
            dic[type] = d_id_hs;
        }

        List<ItemBase> hs_item = null;
        if( d_id_hs.TryGetValue( csv_id , out hs_item ) == false )
        {
            hs_item = new();
            d_id_hs[csv_id] = hs_item;
        }
        return hs_item;
    }

    static public void AddHSItem( ItemBase item , List<ItemBase> hs )
    {
        // 장비면 객체 추가
        if(  item.OnGet_ITEM_TYPE() == _ITEM_TYPE.Equip )
        {
            hs.Add( item );
        }
        else
        {
            // 그외에는 카운트 증가 하지만 없으면 객체 추가
            if( hs.Count < 1 )
            {
                hs.Add(item);
            }
            else
            {
                // hs 목록에 딱 한개만 있다.
                ItemBase item_already = hs[0];
                // 카운트 증가
                item_already.cur_count += item.cur_count;
            }
        }
    }

    // 아이템 객체는 현재 인벤에 등록된 객체
    public bool RemoveItem( ItemBase item , int count = 1 )
    {
        // 장비 아이템이라면 객체를 아예 뺀다.
        if(  item.OnGet_ITEM_TYPE() == _ITEM_TYPE.Equip )
        {
            List<ItemBase> lt = FindHSItem( item );
            if( lt.Contains( item ) ) // 객체가 완전히 같아야 한다.
            {
                lt.Remove( item );
                return true;
            }
        }
        else
        {
            // 그 외에는 숫자만 내린다.

            // 모자람
            if( item.cur_count < count ) return false;
            item.cur_count -= count;
            return true;
        }

        // 장비 이고 객체가 다르면 실패한다.
        return false;
    }

    public List<ItemBase> GetItems( _ITEM_TYPE type = _ITEM_TYPE.None , SortFilterItem._FILTER filter = null )
    {
        List<ItemBase> lt = new();
        foreach( var s in dic )
        {
            if( type != _ITEM_TYPE.None && s.Key != type ) continue;
            foreach( var lt_csv in s.Value.Values )
            {
                if( filter != null )
                {
                    foreach( var item in lt_csv )
                    {
                        if( filter.Check( item ) ) lt.Add(item);
                    }
                }
                else
                {
                    lt.AddRange( lt_csv );
                }
            }
        }
        return lt;
    }

    static public void AddDic_CSV_ID( Dictionary<int,List<ItemBase>> dic_csv , List<ItemBase> lt )
    {
        foreach( var item in lt )
        {
            List<ItemBase> items_csv = null;
            if( dic_csv.TryGetValue(  item.csv.ID_int , out items_csv ) == false )
            {
                items_csv = new();
                dic_csv[ item.csv.ID_int ] = items_csv;
            }
            AddHSItem( item , items_csv );
        }
    }

}
