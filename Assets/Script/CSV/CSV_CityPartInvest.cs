using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 도시 시설 기본 투자 효과 정의 
/// </summary>

// ``ID	이름	설명	시설클래스	도시규모	단계레벨	효과태그	인자1	2	3																										
public class CSV_CityPartInvest : SJ_CSV_BaseObj
{
    public string   cityPart_ClassSTR;
    public int      citySize;
    public int      stepLevel;
    public string   EffTAG;
    public List<string> args;

    public override void OnRead(SJ_CSV_BasePage _par, string[] _strs)
    {
        base.OnRead(_par, _strs);

        Next();
        Next();
        cityPart_ClassSTR = Next();
        citySize = Next_Int();
        stepLevel = Next_Int();
        EffTAG = Next();
        Remain_Data( args );
    }
}

public class CSV_CityPartInvestPage : SJ_CSV_BasePage
{
    public override SJ_CSV_BaseObj OnAlloc_Obj()
    {
        return new CSV_CityPartInvest();
    }

    // 시설클래스 , 현재 투자 레벨로 최대 효과 목록 가져오기
    public Dictionary<string,CSV_CityPartInvest> GetCurLevel( string class_name , int _stepLv )
    {
        // 키 : 효과 태그 , 최대한 중복되지 않게 명칭을 짓자.
        Dictionary<string,CSV_CityPartInvest> dic = new();

        foreach( var s in dic_int.Values.Cast<CSV_CityPartInvest>() )
        {
            if( s.cityPart_ClassSTR == class_name && s.stepLevel <= _stepLv )
            {
                CSV_CityPartInvest csv_recent = null;
                if( dic.TryGetValue( s.EffTAG , out csv_recent ) )
                {
                    // 더 높은 레벨이 있으면 갱신
                    if( csv_recent.stepLevel < s.stepLevel )
                    {
                        dic[s.EffTAG] = s;
                    }
                }
                else
                {
                    dic[s.EffTAG] = s;
                }
            }
        }

        return dic;
    }
}
