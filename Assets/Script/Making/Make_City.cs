using System.Collections.Generic;
using QuadTreeSystem;
using UnityEngine;
using WorldForge;

// 메이킹 순서 : 월드 다음 , 5

// 도파민 위주로 하자.
// 현재 소문은 이걸로만 할까?
// 알려지지 않은 도시 던전 , 특수 도시 던전
// 특수 도시 : 특정 종족 용병 동료 , 특정 아이템을 제한 수량( 예) 세계수의 잎등등  )
// 특수 던전 : 입장 조건? , 특수한 날에만 입장가능? , 갱신 될때 마다 새로운 던전 및 새로운 보상? 변형 던전

// 도시
// 스타팅 도시 , 등급 , 레벨 차등
// 월드 메이커에서 도시 등급이 정해져 있으니 , 대략 소도시 중 한개 랜덤해서 스타팅
// 이론상 모든 도시를 다 갈수 있으나 

// 1. 시작도시 , 시작 알려진 도시 타입 
// 2. 알져지지 않은 도시 , 특수 도시 
// 3. 알려지지 않은 던전 , 특수 던전
// ?3. 동료 아이템 퀘스트 등등 배분
// 

public class Make_City : MakeBase
{
    static public Make_City G;

    // 처음부터 보일 도시들의 깊이 제한
    public int depth_start_active = 2;

    public City city_Start;

    Make_City()
    {
        G = this;
    }

    // 특수 도시 
    public override void OnMake()
    {

        WorldForgeManager worldForge = Make_WorldMap.G.worldForge;

        // 시작지점 , 소마을 티어중에 한개1
        QuadTree quadTree = Make_WorldMap.G.quadTree;

        // 가장 작은 촌락
        List<QTPoint> qTs = quadTree.GetAllPoints( GTF_Define.CITY_TIER_VILLAGE );
        QTPoint qt_s = GTF_Random.rd_make_common.RandomList( qTs );
        city_Start = (City)qt_s.Data;


        // 도시 이웃
        // 도로 기준으로 연결
        foreach (var (a, b) in worldForge.CurrentWorld.Roads)
        {
            City city_a = Make_WorldMap.GetCity_WorldIdx( a );
            City city_b = Make_WorldMap.GetCity_WorldIdx( b );
            city_a.AddNeighbor(city_b);
            city_b.AddNeighbor(city_a);
        }

        //---------------------------------------------------------------------
        // 도시 활성 타입
        // 1. 시작점 및 수도권 지역 기본 활성
        city_Start.SetDepthNeighbor_CITY_ACTIVE_TYPE( CITY_FIND_TYPE.FIND_FIRST , depth_start_active );


        //---------------------------------------------------------------------
        // 2. 일반 도시 및 특수 발견 도시 나누기
        //   - 수도권에서 먼 순서로 정렬하고 , 그중에 비율로 특수 도시
        //   - 1. 계산 : 가장 가까운 수도권 찾아서 거리 저장
        //   - 2. 정렬 : 장거리 -> 근거리 정렬
        // 후보들 , CITY_ACTIVE_TYPE.FIND_FIRST 아닌 것들 , 소도시만 해당
        List<City> cities_no_FIND_FIRST = new();
        foreach( var s in Make_WorldMap.CityALL() )
        {
            if( s.city_find_type != CITY_FIND_TYPE.FIND_FIRST && s.cityData.Tier == 0 )
                cities_no_FIND_FIRST.Add(s);
        }

        List<(City,float)> city_no_find = new();
        foreach( var s in cities_no_FIND_FIRST )
        {
            var near = s.FindNear( Make_WorldMap.GetCities_Tire(GTF_Define.CITY_TIER_VILLAGE) );
            city_no_find.Add( new( s , near.Item2 ) );
        }

        // 가장 먼것이 앞으로
        city_no_find.Sort( (a,b) => -a.Item2.CompareTo( b.Item2 ) );

        // 1. 비율 분배해서 남은거 특수 도시
        // 2. 그 외에 특수 퀘스트 및 특수 아이템 등
        int total_spc_city = (int)((float)city_no_find.Count * Make_Global.G.BiasCityNormalSpc());

        // 총 특수 도시를 다 하거나 , 특수 태그가 다 없어질때까지.
        // 여기에 해당하는 도시들은 CITY_FIND_TYPE.NO_FIND 이다
        StockMakeInf stock_CitySpcTag = new();    
        stock_CitySpcTag.AddRange( GTF_CSV.csv_TagDefinePage.GetTagPart_Str( "TAG_TRIBE" ) );

        for( int i = 0 ; i < total_spc_city; i++ )
        {
            if( city_no_find.Count < 1 ) break;
            if( stock_CitySpcTag.Count() < 1 ) break;

            City city = city_no_find[0].Item1;
            city.city_find_type = CITY_FIND_TYPE.NO_FIND;
            city.tag_SpcCity = stock_CitySpcTag.RandomPop_Str( GTF_Random.rd_make_common );
            city_no_find.RemoveAt(0);
        }

        //---------------------------------------------------------------------
        // 도시 등급
        // 숨김 마을은 특수 등급 비율로 나누어서 등급 정하기
        // 최고 등급 기준으로 한단계씩 개수 
        // 특수 태그 도시는 제외한다.

        // 최대 등급을 정하고 차례대로 비율 
        // 일단 간단하게 0.5 제곱으로 하자. 10 등급 -> 10 - 5 = 5 -> 0.5 ^ 5 
        // 일단 최대 등급을 정하고 하기
        // 숨김 최대 등급 - 일반 등급 = 차이 만큼 등급 비율 
        int hide_grade_count = GTF_CSV.csv_Config.cityHide_GradeMAX - GTF_Define.CITY_TIER_TOTAL;

        //숨김 마을 개수에서 일단 특수 태그 마을들은 뺀다
        int total_city_hide = city_no_find.Count - total_spc_city;

        List<int> lt_city_hide_grade_count = new();
        
        // 8 - 5 = 3 인데 마지막 남은 등급은 비율에 상관없이 전부한다.
        for( int i = 0; i < hide_grade_count ; i++ )
        {
            // 가장 먼저 높은 등급 먼저
            int pow = hide_grade_count - i;
            float ratio = Mathf.Pow( 0.5f , pow );
            lt_city_hide_grade_count.Add( (int)(ratio * (float)hide_grade_count) );
        }

        // 일반 등급 채우기 및 태그 없는 숨김 도시 모으기
        // 일반 : 도시 생성 규모
        // 숨김 특수 태그 : 특정 등급 무작위 

        List<City> cities_no_tag_hide = new();
        foreach( var city in Make_WorldMap.CityALL() )
        {
            if( city.city_find_type == CITY_FIND_TYPE.NO_FIND )
            {
                if( string.IsNullOrEmpty(city.tag_SpcCity) )
                {
                    cities_no_tag_hide.Add(city);
                }
                else
                {
                    // 특수 태그 범위 랜덤 등급
                    city.grade = GTF_Random.rd_make_common.NextInt( GTF_CSV.csv_Config.city_SpcTag_Grade[0] , GTF_CSV.csv_Config.city_SpcTag_Grade[1] );
                }
            }
            else
            {
                // 도시 규모 그대로
                city.grade = city.CityTierToGrade();
            }
        }

        // 한개를 덜한다. 마지막은 비율에 상관없이 젤 낮은 숨김 등급
        for( int c = 0 ; c < lt_city_hide_grade_count.Count - 1 ; c++ )
        {
            // 최고 등급부터 한단계씩 밑으로 낮추면서 등급 정의
            for( int i = 0 ; i < lt_city_hide_grade_count[c] ; i++ )
            {
                int grade = GTF_CSV.csv_Config.cityHide_GradeMAX - i;
                City city = GTF_Random.rd_make_common.RandomList( cities_no_tag_hide );
                city.grade = grade;
            }
        }

        // 남은 모든 숨김도시 
        int remain_city_hide_grade = GTF_Define.CITY_TIER_TOTAL + 1;
        foreach( var s in cities_no_tag_hide )
        {
            s.grade = remain_city_hide_grade;
        }
        

        //---------------------------------------------------------------------
        // 아이템 , 캐릭터 등의 배분
        // 루머 , 퀘스트 메이커에서 하자.

        MakingMain.NextMake();
    }

    // 저장은 Make_WorldMap 에서 일괄적으로 한다.

}
