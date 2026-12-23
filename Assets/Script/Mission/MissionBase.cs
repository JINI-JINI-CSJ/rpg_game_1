using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 장편 스토리 타입
// - 일반
// - 메인 스토리
public enum CONTE_STROY_TYPE
{
    None = - 1,
    Normal , 
    City ,      // 도시 퀘스트?
    MainStroy , // 메인 스토리

}

/// == 미션 형태 ==
/// - 적군 토벌
/// - 던전 답사
/// - 아이템 입수 
/// - 정보 입수 
/// - 호감도 달성
/// 


public enum _MISSION_STATE
{
    None = 0,           
    Accept ,            // 수락
    Complete_Work ,     // 수행 완료
    Complete_Report ,   // 보고 완료
}


// 임무 기본 클래스
// 단서완료도 포함
public class MissionBase : GTF_ClassBase
{
    // 기본 데이터
    public uint UID;
    public uint par_UID;                // 상위 임무
    public List<uint> child_UID = new();// 하위 임무
    public RewardInf rewardInf = new();

    public int LEVEL;    
    public int reward_friendly_city;        // 완료시 도시 호감도
    public int reward_friendly_cityPart;    // 완료시 도시 시설 호감도

    //=============================================================================================
    // 
    public int need_friendly;  // 필요 호감도 ( 이 임무가 저장된  각 도시 시설 )

    // ....

    //=============================================================================================
    // 상태
    public _MISSION_STATE state_complete;

    // 수락 위치
    public City             accept_city;
    public CityPartBase     accept_cityPart;    


    // 대표 단어들 
    // 고정 인덱스 
    // 0 : 가장 대표 단어 ( 듀랜달 )
    // 1 : 구체적 종류 ( 검 , 창 )
    // 2 : 대략 좁은 범위 ( 유물 , 소비아이템  )
    // 3 : 대략 넓은 범위
    // 4 : 늦은
    // 5 ~ 10 : 잠정 예약 
    // 11 ~ 최대 : 각 미션마다 정의


    public const int MAX_MISSION_WORD = 30;
    public string[] strs_word = new string[MAX_MISSION_WORD];

    // 임무 내용을 대표단어들과 조합해서 전달
    // 제목이나 , 개요 내용을 받고 strs_word 단어들로 대체
    public string GetTextLang( string strs )
    {
        // 일단 그냥 간단하게 MAX_MISSION_WORD 만큼 한다.
        return SJ_Language.STR_ReplaceParams( strs , strs_word );
    }

    virtual public void OnEvent( string evt_name , string obj , SJ_DIC<string> _dic ){}
    // 난이도 , 기타 등등 정보
    public int diff;
    Mng_X128SS rd;
    public int rumor_diff;
    public SJ_DIC<string> dic;

    // 메이킹 함수
    // 인자 : 던전 난이도 , 소문 범위 넓을 수록 수색 난이도 상승 , 기타 인자 등등
    public void CreateMission( 
        SJ_ID_INT_Mng id_make , Mng_X128SS _rd , int child_num  , _BIAS_MISSION bias_type , int LV_start , int LV_end , 
        int _diff , int max_depth, int _depth , MissionBase _par_mission , MissionBase _root_mission  , SJ_DIC<string> _dic )
    {
        UID = id_make.Make_UID( typeof(MissionBase) );
        id_make.AddInstObj( this , UID );
        rd = _rd;

    }

    virtual public void OnCreateMission(){}
    virtual public void OnAfterLoad(){}

    static public void SaveList( BinaryWriter bw , List<MissionBase> missions )
    {
        bw.Write( missions.Count );
        foreach( var mission in missions )
        {            
            SaveClass( bw , mission );
        }
    }

    static public void SaveClass(BinaryWriter bw , MissionBase mission )
    {
        System.Type type = mission.GetType();
        if( type == typeof(MissionBase) )                       bw.Write( (byte)1 );
        else if( type == typeof(Mission_DefeatEnemyNormal) )    bw.Write( (byte)2 );
        else if( type == typeof(Mission_DefeatEnemyBoss) )      bw.Write( (byte)3 );
        else if( type == typeof(Mission_Delivery) )             bw.Write( (byte)4 );
        else if( type == typeof(Mission_DungeonConquer) )       bw.Write( (byte)5 );
        else if( type == typeof(Mission_DungeonObjCheckUp) )    bw.Write( (byte)6 );
        else if( type == typeof(Mission_Escort) )               bw.Write( (byte)7 );
        else if( type == typeof(Mission_GetItem) )              bw.Write( (byte)8 );
        else if( type == typeof(Mission_GetRumor) )             bw.Write( (byte)9 );
        else if( type == typeof(Mission_ManyBattle) )           bw.Write( (byte)10 );
        mission.OnSave(bw); 
    }

    static public List<MissionBase> LoadList( BinaryReader br )
    {
        List<MissionBase> missions = new();
        int c = br.ReadInt32();
        for( int i=0; i < c ; i++ )
        {
            MissionBase mission = LoadClass(br);
            missions.Add(mission);
        }
        return missions;
    }

    static public MissionBase LoadClass( BinaryReader br )
    {
        MissionBase mission = null;
        byte bt_type = br.ReadByte();
        switch( bt_type )
        {
            case 1: mission = new MissionBase();break;
            case 2: mission = new Mission_DefeatEnemyNormal();break;
            case 3: mission = new Mission_DefeatEnemyBoss();break;
            case 4: mission = new Mission_Delivery();break;
            case 5: mission = new Mission_DungeonConquer();break;
            case 6: mission = new Mission_DungeonObjCheckUp();break;
            case 7: mission = new Mission_Escort();break;
            case 8: mission = new Mission_GetItem();break;
            case 9: mission = new Mission_GetRumor();break;
            case 10: mission = new Mission_ManyBattle();break;
        }
        if( mission == null )
        {
            Debug.LogError( " mission == null : " + bt_type );
            return null;
        }
        mission.OnLoad( br );    
        return mission;
    }

    override public void OnSave( BinaryWriter bw )
    {
        // 아이디
        bw.Write( UID );

        // 보상 
        rewardInf.Save(bw);

        // 
        bw.Write( LEVEL );

        // 연퀘 

        // 하위 퀘
    }

    override public void OnLoad( BinaryReader br )
    {
        UID = br.ReadUInt32();
        rewardInf.Load( br );
        LEVEL = br.ReadInt32();

        
    }
}
