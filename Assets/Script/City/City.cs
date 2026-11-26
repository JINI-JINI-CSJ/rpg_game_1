using System.Collections.Generic;
using System.IO;
using Unity.Burst.Intrinsics;
using UnityEngine;
using UnityEngine.Rendering;
using WorldForge;

public enum CITY_FIND_TYPE
{
    None , 
    FIND_FIRST ,    // 처음부터 알려짐
    FIND_NEAR ,     // 근처 도착하면 알려짐 , 이웃 도시
    NO_FIND ,       // 힌트등이 없으면 알수 없음
}

public class City 
{
    public uint ID;

    public CityData cityData;

    // 이웃 발견가능이 디폴트
    // 처음부터 알려짐 , 완전 숨겨짐은 따로 계산한다.
    public CITY_FIND_TYPE city_find_type = CITY_FIND_TYPE.FIND_NEAR;
    // 연결된 도시
    public HashSet<City> cities_Neighbor = new();

    List<uint> cities_Neighbor_id_load = new(); // 로드용 임시

    // 특수도시 일 경우 해당 태그
    public string tag_SpcCity;      

    // 도시 규모에 따른 시설들
    public List<CityPartBase> cityParts = new();
    // 의뢰
    public _BIAS_MISSION bias_mission = new();
    // 용병 : 직업 경향  , 마법경향 
    // 더 세부적이라면 각 직업들 가중치
    //public Making_Char  making_Char;
    public _BIAS_JOB bias_job = new();


    // 도시 전용 퀘스트
    // 인물 , 아이템 등등 보상
    public List<MissionBase> mission_Unique = new();
    // 내장 던전 , 항상 있다.
    public DungeonInfo dungeonInfo;
    // 모임 행사
    public List<GatheringsBase> gatherings = new();
    // 상태
    public bool find_cur;

    //======
    //캐쉬
    public int idx_world_data;  // 월드 매니저의 인덱스

    public void Save(BinaryWriter bw)
    {
        bw.Write( ID );
        Make_WorldMap.Save_CityData( bw , cityData );
        bw.Write( (char)city_find_type ); // 1 바이트 char

        // 연결된 도시, 아이디만 기록
        bw.Write( cities_Neighbor.Count );
        foreach( var s in cities_Neighbor )
        {
            bw.Write( s.ID );
        }

        bw.Write( tag_SpcCity );

        // 시설들
        bw.Write( cityParts.Count );
        foreach( var  s in cityParts )
        {
            s.OnSave( bw );
        }

        bias_mission.OnSave( bw );
        bias_job.OnSave(bw);

        // 미션
        bw.Write(mission_Unique.Count);
        foreach( var s in mission_Unique )
        {
            s.OnSave( bw );
        }

        // 던전
        dungeonInfo.Save(bw);

        // 행사 모임
        bw.Write( gatherings.Count );
        foreach( var s in gatherings )s.OnSave(bw);

        bw.Write(find_cur);
    }

    public void Load( BinaryReader br )
    {
        int c = 0;
        ID = br.ReadUInt32();
        cityData = Make_WorldMap.Load_CityData( br );
        city_find_type = (CITY_FIND_TYPE)br.ReadChar();

        // 연결된 도시 ID
        c = br.ReadInt32();
        for( int i = 0 ; i < c ; i++ )
        {
            cities_Neighbor_id_load.Add( br.ReadUInt32() );
        }

        tag_SpcCity = br.ReadString();

        // 시설들
        c = br.ReadInt32();
    }


    
    public void AddNeighbor( City city ){cities_Neighbor.Add(city);}

    public void SetDepthNeighbor_CITY_ACTIVE_TYPE( CITY_FIND_TYPE type , int max_depth , int cur_depth = 0 )
    {
        city_find_type = type;
        cur_depth++;
        if( cur_depth >= max_depth ) return;
        foreach( var s in cities_Neighbor )
        {
            SetDepthNeighbor_CITY_ACTIVE_TYPE( type , max_depth , cur_depth );
        }
    }

    public Vector2 GetPos()
    {
        return new Vector2( cityData.X , cityData.Y );
    }

    public float DistSqCity( City city )
    {
        Vector2 v = GetPos() - city.GetPos();
        return v.sqrMagnitude;
    }

    // 여러 도시중 가장 가까운 도시
    public (City,float) FindNear( List<City> cities )
    {
        if( cities.Count < 1 ) return default;
        List<(City,float)> lt = new();
        foreach( var s in cities )
        {
            float sq = DistSqCity( s );
            lt.Add( (s , sq) );
        }
        lt.Sort((a, b) => a.Item2.CompareTo(b.Item2));
        return lt[0];
    }

    public void CityTier_To_Level( ref int lv_s , ref int lv_e )
    {
        GTF_CSV.CityTier_To_Level( cityData.Tier , ref lv_s , ref lv_e );
    }

    public int RandomLevel_CityTire( Mng_X128SS rd )
    {
        return GTF_CSV.RandomLevel_CityTire( rd , cityData.Tier );
    }


}
