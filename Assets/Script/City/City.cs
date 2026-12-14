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

public class City : GTF_Class_CoordSpot
{
    public uint UID;

    public CityData cityData;

    public int nameID; // 이름 csv 아이디

    // 이웃 발견가능이 디폴트
    // 처음부터 알려짐 , 완전 숨겨짐은 따로 계산한다.
    public CITY_FIND_TYPE city_find_type = CITY_FIND_TYPE.FIND_NEAR;
    // 연결된 도시
    public HashSet<City> cities_Neighbor = new();

    List<uint> cities_Neighbor_id_load = new(); // 로드용 임시

    // 특수도시 일 경우 해당 태그
    public string tag_SpcCity;      

    // 도시 규모에 따른 시설들
    //public List<CityPartBase> cityParts = new();
    public CityPartGroup partGroup = new();
    

    // 의뢰
    public _BIAS_MISSION bias_mission = new();

    // 도시 전용 퀘스트
    // 인물 , 아이템 등등 보상
    public List<MissionBase> mission_Unique = new();
    // 내장 던전 , 항상 있다.
    public DungeonInfo dungeonInfo;
    // 모임 행사 , 도시 파트로 대체
    //public List<GatheringsBase> gatherings = new();
    // 상태
    public bool find_cur;

    // 마지막에 체류한 턴
    public int enterTurnLast;

    //======
    //캐쉬
    public int idx_world_data;  // 월드 매니저의 인덱스

    override public void OnSet_UID( uint val ){UID = val;}
    override public uint OnGet_UID(){ return UID; }

    override public void OnSave(BinaryWriter bw)
    {
        bw.Write( UID );
        Make_WorldMap.Save_CityData( bw , cityData );
        bw.Write(nameID);
        bw.Write( (char)city_find_type ); // 1 바이트 char

        // 연결된 도시, 아이디만 기록
        bw.Write( cities_Neighbor.Count );
        foreach( var s in cities_Neighbor )
        {
            bw.Write( s.UID );
        }

        bw.Write( tag_SpcCity );

        // 시설들
        //CityPartBase.SaveList( bw , cityParts );
        partGroup.Save(bw);

        bias_mission.OnSave( bw );
        //bias_job.OnSave(bw);

        // 미션
        MissionBase.SaveList( bw , mission_Unique );

        // 던전
        dungeonInfo.Save(bw);

        bw.Write(find_cur);
    }

    override public void OnLoad( BinaryReader br )
    {
        int c = 0;
        UID = br.ReadUInt32();
        cityData = Make_WorldMap.Load_CityData( br );
        nameID = br.ReadInt32();
        city_find_type = (CITY_FIND_TYPE)br.ReadChar();

        // 연결된 도시 ID
        c = br.ReadInt32();
        for( int i = 0 ; i < c ; i++ )
        {
            cities_Neighbor_id_load.Add( br.ReadUInt32() );
        }

        tag_SpcCity = br.ReadString();

        //cityParts = CityPartBase.LoadList(br);
        partGroup.Load(br);

        bias_mission.OnLoad( br );
        //bias_job.OnLoad(br);

        mission_Unique = MissionBase.LoadList( br );
        dungeonInfo.Load(br);

        find_cur = br.ReadBoolean();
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


    override public Vector2Int OnGetMapCoord()
    { 
        return new Vector2Int( cityData.X , cityData.Y );
    }

    public float DistSqCity( City city )
    {
        Vector2 v = OnGetMapCoord() - city.OnGetMapCoord();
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

    public int CityTier_To_Level_Random( Mng_X128SS rd = null )
    {
        if( rd == null )rd = GTF_Random.rd_game;

        int s = 0 , e = 0;
        return rd.NextInt( s , e + 1 );
    }

    // 도시 등급 1~5
    public int CityGrade()
    {
        return GTF_CSV.CityTier_To_Grade( cityData.Tier );
    }

    // 위의 반환값을 -1
    // 0~4
    public int CityGradeIndex()
    {
        return CityGrade() - 1;
    }

    public int RandomLevel_CityTire( Mng_X128SS rd )
    {
        return GTF_CSV.RandomLevel_CityTire( rd , cityData.Tier );
    }


}
