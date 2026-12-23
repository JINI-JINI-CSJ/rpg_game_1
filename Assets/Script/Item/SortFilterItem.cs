using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 아이템 정렬 , 필터
/// </summary>

public class SortFilterItem 
{
    // 정렬
    // 0 : 없음
    // 1 : 오름차순
    // -1: 내림차순
    public class _SORT
    {
        public _SORT(){}

        public _SORT(int _name , int _grade ,int _item_type , int _eq_part)
        {
            name = _name;
            grade = _grade;
            item_type = _item_type;
            eq_part = _eq_part;
        }


        // 다음 3중에 한개만 
        public int name;    
        public int grade;
        public int item_type;
        public int eq_part;

        public int Compare( ItemBase a , ItemBase b )
        {
            if( name != 0 )
            {
                return a.GetName().CompareTo( b.GetName() ) * name;
            }

            if( grade != 0 && a.csv != null && b.csv != null )
            {
                return a.csv.grade.CompareTo( b.csv.grade ) * grade;
            }

            if( item_type != 0 )
            {
                return a.OnGet_ITEM_TYPE().CompareTo( b.OnGet_ITEM_TYPE() ) * item_type;
            }

            if( eq_part != 0 && a.csv != null && b.csv != null  )
            {
                return a.csv.eq_part.CompareTo( b.csv.eq_part ) * eq_part;
            }

            return 0;
        }
    }

    public class _FILTER
    {
        public _FILTER(){}

        public _FILTER( _ITEM_TYPE _item_type , _EQUIP_CHR_PART  _eq_part , string _name_eq , string _name_tag , string _eff_tag ,         
         int _useLobby,    
         int _useDungeon,  
         int _useBattle  )
        {
            item_type = _item_type;
            eq_part = _eq_part;
            name_eq = _name_eq;
            name_tag = _name_tag;
            eff_tag = _eff_tag;
            useLobby = _useLobby;
            useDungeon = _useDungeon;
            useBattle = _useBattle;
        }

        public _ITEM_TYPE       item_type;
        public _EQUIP_CHR_PART  eq_part;
        public string           name_eq;
        public string           name_tag;
        public string           eff_tag;
        public int useLobby;    
        public int useDungeon;  
        public int useBattle;   

        public bool Check( ItemBase item )
        {
            if( item_type != _ITEM_TYPE.None && item.OnGet_ITEM_TYPE() == item_type )  return true;
            if( eq_part != _EQUIP_CHR_PART.None && item.csv != null && item.csv.eq_part == eq_part )  return true;

            if( string.IsNullOrEmpty( name_eq ) == false )
            {
                if( item.GetName() == name_eq ) return true;
            }
            if( string.IsNullOrEmpty( name_tag ) == false )
            {
                if( item.GetName().Contains( name_tag ) ) return true;
            }

            if( string.IsNullOrEmpty( eff_tag ) == false && item.csv != null )
            {
                if( item.csv.tag.Contains( eff_tag ) ) return true;
            }

            if( useLobby > 0 && item.csv != null )
            {
                if( item.csv.useLobby == useLobby ) return true;
            }

            if( useDungeon > 0 && item.csv != null )
            {
                if( item.csv.useDungeon == useDungeon ) return true;
            }

            if( useBattle > 0 && item.csv != null )
            {
                if( item.csv.useBattle == useBattle ) return true;
            }

            return false;
        }
    }

    static public List<_SORT> sorts = new();
    static public List<_FILTER> filters = new();

    static public void Clear()
    {
        sorts.Clear();
        filters.Clear();
    }

    static public void Add_Sort( _SORT sort ){ sorts.Add( sort ); }
    static public void Add_Filter( _FILTER filter ){ filters.Add( filter ); }
    static public List<ItemBase> SortFilterList( List<ItemBase> items_src )
    {
        List<ItemBase> items_new = new();

        if( filters.Count > 0 )
        {
            foreach( var item in items_src )
            {
                foreach( var f in filters )if( f.Check( item ) )items_new.Add( item );
            }
        }
        else
        {
            items_new.AddRange( items_src );
        }

        if( sorts.Count > 0 )
        {
            items_new.Sort( 
                (a, b) =>
                {
                    foreach( var s in sorts )
                    {
                        int r = s.Compare( a,b );
                        if( r != 0 ) return r;
                    }
                    return 0;
                }
            );            
        }

        return items_new;
    }
}
