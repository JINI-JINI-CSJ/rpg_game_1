using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 사무실 부서 
/// 일단 레벨별 기능을 넣자
/// </summary>

// ``ID	이름	설명	클래스 사무실	효과태그	레벨1	2	3	4	5	6	7	8	9	10																														
public class CSV_OfficeDepartment : SJ_CSV_BaseObj
{
    public string class_name;
    public string effTag;
    public List<string> args = new();

    public override void OnRead(SJ_CSV_BasePage _par, string[] _strs)
    {
        base.OnRead(_par, _strs);

        Next();
        Next();
        class_name = Next();
        effTag = Next();
        Remain_Data( args );
    }

    public int GetLevelArg( int lv )
    {
        int idx = lv - 1;
        return SJ_CSV_Common.TryParseInt( args[idx] );
    }
}

public class CSV_OfficeDepartmentPage : SJ_CSV_BasePage
{
    public override SJ_CSV_BaseObj OnAlloc_Obj()
    {
        return new CSV_OfficeDepartment();
    }

    public CSV_OfficeDepartment Find_ClassTag( string class_name , string effTag )
    {
        foreach( var s in dic_int.Values.Cast<CSV_OfficeDepartment>() )
        {
            if( s.class_name == class_name && s.effTag == effTag ) return s;
        }
        return null;
    }
}