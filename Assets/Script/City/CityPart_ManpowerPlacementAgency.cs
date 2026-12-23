using System.Collections.Generic;
using System.Linq;
using UnityEngine;
/// <summary>
/// 용병소
/// 메뉴
/// - 용병 모집
/// - 용병 목록 갱신 ( 유료 , 아이템(모집서 , 소개서) 등 )
/// - 투자
/// 
/// 투자 
/// - 대기 인원수 증가 . 
/// - 고등급 용병 확률 증가
/// </summary>

public class CityPart_ManpowerPlacementAgency : CityPartBase
{
    // 도시 진입시에 이전 진입 턴에서 현재 턴을 계산한다.
    // 지나간 턴만큼 용병 체류 턴 계산 
    // 체류 기간 끝나면 용병 갱신
    // 용병 체류 기간은 시설 파트공통 , 무작위 턴수로 용병 갱신할때마다 같이 갱신하자.

    // 용병 : 직업 경향  , 마법경향 
    // 더 세부적이라면 각 직업들 가중치
    public _BIAS_JOB bias_job = new();

    // 용병 갱신 턴
    public int updateTurn;

    // 현재 용병들 체류 턴 
    public int stayTurn;

    // 현재 체류 용병들
    public List<CharBase> chars = new();

    // 미리 계산 
    int invest_num_char_add;    // 투자 추가 용병수
    int invest_bonus_state_add; // 투자 추가 용병 수치 보너스

    public override void OnMake()
    {
        bias_job.OnInitRandomMaker();
    }

    public override void OnEnterCurPart()
    {
        if( (updateTurn + stayTurn) >= Player.TURN_WORLD )return;
        invest_num_char_add = invest_bonus_state_add = 0;
        // 투자 보너스 
        int invest_lv = GetCurInvestLevel();
        Dictionary<string,CSV_CityPartInvest> dic_invest = GTF_CSV.csv_CityPartInvestPage.GetCurLevel( "CityPart_ManpowerPlacementAgency" , invest_lv );
        foreach( var s in dic_invest.Values )
        {
            CSV_CityPartInvest csv = s;
            if( csv.EffTAG == "INC_CHAR" )
            {
                invest_num_char_add = SJ_CSV_Common.TryParseInt( csv.args[0] );
            }
            if( csv.EffTAG == "INC_BONUS_VAL" )
            {
                invest_bonus_state_add = SJ_CSV_Common.TryParseInt( csv.args[0] );
            }
        }
        UpdateChars();
    }

    // 일반 용병 만들기 
    // 현재 도시의 규모 및 레벨로 만든다.
    // csv 일반 확률표에 보너스 점수 참고 , 스킬은 제외하자
    public CharBase MakeManpower()
    {
        Mng_X128SS rd = GTF_Random.rd_game;
        string tag_job = bias_job.RandomTAG();

        // csv 확률표
        CSV_PercentInf csv_per = GTF_CSV.csv_PercentInfPage.Find_Str( "CityPart_Manpower_Bonus_" + city.CityTierToGrade() ) as CSV_PercentInf;
        if( csv_per == null )
        {
            Debug.LogError( "MakeManpower : csv_per == null " );
            return null;
        }
        // 보너스 점수 , csv 확률표 인덱스 0 부터 시작
        // 이 인덱스 그대로 보너스 점수로 일단 정하기
        int idx_csv_per = csv_per.GetPerIndex( rd ) + invest_bonus_state_add;
        CharBase chr = Making_Char.Making( rd , tag_job , idx_csv_per );
        // 도시 등급으로 랜덤 레벨링
        chr.Leveling( city.CityTier_To_Level_Random() );

        // 가격
        // 일단 공통 가격 계산법
        chr.price_Manpower = GTF_CSV.PowCommonLevel_Price( chr.LEVEL , GTF_CSV.csv_Config.cityPart_Manpower_PriceBase );

        return chr;
    }



    public void UpdateChars()
    {
        Mng_X128SS rd = GTF_Random.rd_game;
        chars.Clear();

        // 인덱스는 도시 등급 인덱스
        int num_min = 0 , num_max = 0; 
        GTF_Common.List2Index( GTF_CSV.csv_Config.cityPart_Manpower_NumMinMax , city.CityGradeIndex() , ref num_min , ref num_max );

        int num_char = rd.NextInt( num_min , num_max + 1 ) + invest_num_char_add;
        for( int i = 0 ; i < num_char ; i++ )
        {
            CharBase chr = MakeManpower();
            chars.Add(chr);
        }

        // 현재 턴 
        updateTurn = Player.TURN_WORLD;

        // 체류 턴
        GTF_Common.List2Index( GTF_CSV.csv_Config.cityPart_Manpower_StayTurnMinMax , city.CityGradeIndex() , ref num_min , ref num_max );
        stayTurn = rd.NextInt( num_min , num_max + 1 );
    }



    public override void OnMenuInit(List<MENU_CMD> cMDs)
    {
        // 용병 목록 보이기
        cMDs.Add( new MENU_CMD( 1 , "CITY_PART_Manpower" , "LIST_Manpower" ) );

        // 용병 목록 갱신 (아이템 등등)
        //cMDs.Add( new MENU_CMD( 2 , "CITY_PART_Manpower" , "UPDATE_LIST_Manpower" ) );
        // 목록 창에서 한다.
    }

    public override void OnMenuSelect(MENU_CMD menu)
    {
        switch( menu.ID )
        {
            case 1:
                {
                    // 용병창 열기
                    SJ_UnityUIMng_Curve.Open( "PanelPopup_ManpowerInf" , null , chars );
                }
                break;
            // case 2:
            //     {
            //         // 용병 목록 갱신 (아이템 등등)
            //         // 목록 갱신 창 띄우기
            //     }
            //     break;
        }
    }
}
