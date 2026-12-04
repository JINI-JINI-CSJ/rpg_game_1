using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 여관
/// 
/// 일단 현재는 투자 같은거 없이 단순 숙박만 하자.
/// 
/// 메뉴
/// - 숙박 
/// 
/// 가격 
/// - 인원 X 도시 규모 , 대도시 일수록 좋은 시설이다.
/// </summary>

public class CityPart_INN : CityPartBase
{
    int price_cur;

    public override void OnMenuInit(List<MENU_CMD> cMDs)
    {
        price_cur = GTF_CSV.csv_Config.cityPart_INN_Price[ city.CityGradeIndex() ] * Player.battleParty.CountLiveALL();
        // 쉬기
        MENU_CMD menu_1 = new MENU_CMD( 1 , "CITY_PART_INN" , "STAY" , -1 , " " + price_cur.ToString() + "G" );
        cMDs.Add( menu_1 );
    }

    public override void OnMenuSelect(MENU_CMD menu)
    {
        if( menu.ID == 1 )
        {
            if( Player.UseGold( price_cur ) == false )
            {
                // 숏메세지, INSUFFICIENT_GOLD
                SJ_UIDefaultShortMsg.SetMsg_LANG( "BASE" , "INSUFFICIENT_GOLD" );
                return;
            }

            // 플레이어 GUI 업데이트
            //..

            // 화면 하루 지남 애니
            //..
        }
    }


}
