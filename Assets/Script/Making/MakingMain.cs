using UnityEngine;


/// <summary>
/// 게임 처음 시작하면 모든 게임 데이터 생성
/// 월드맵
/// 도시
/// 메인 스토리 , 전설 스토리
/// 인물 
/// 
/// </summary>
/// 
/// UID 생성 규칙
/// 1. 임무는 전부 만든다. 
/// 2. 캐릭터 , 아이템 등은 유저 인벤토리에 들어오면 만든다. 파티등등에서 참조
/// - 아이템일 경우 장비는 같은 csv 라도  무조건 만든다. 
/// - 그외 아이템일경우 csv_id 로 분류 하자. 장비 이외의 아이템이 참조로 하는경우가 있을까?
/// 

public class MakingMain : MonoBehaviour
{
    static public MakingMain G;

    public SJ_SimpleSyncMono syncMono;

    // 새로 생성 , 또는 로드
    public int mode_make_load;

    // 현재 임무만 등록하자.
    // 나머지는 복사 객체 , 캐릭터 , 아이템 등등
    public SJ_ID_INT_Mng idMng;

    void Awake()
    {
        G = this;
    }

    static public void StartMake(){G._StartMake();}

    static public SJ_ID_INT_Mng IDMaker(){return G.idMng;}

    static public uint Make_UID( System.Type type ){return G.idMng.Make_UID( type );}

    


    [ContextMenu("월드 메이킹")]
    public void _StartMake()
    {
        syncMono.func_PlayStep = OnNextPlayStep;
        syncMono.func_EndALL = OnEndALL;
    }


    static public void NextMake(){}
    public void _NextMake()
    {
        SJ_SimpleSyncMono.NextPlaySelf();
    }

    public void OnNextPlayStep( object obj )
    {
        GameObject go = obj as GameObject;
        MakeBase makeBase = go.GetComponent<MakeBase>();
        // if( mode_make_load == 0 )
        // {
        //     makeBase.OnMake();
        // }
        // else
        // {
        //     makeBase.OnLoad();
        // }
    }

    public void OnEndALL()
    {
        MakeBase[] makes = GetComponentsInChildren<MakeBase>();
        foreach( var s in makes )
        {
            s.OnMakeAfter();
        }

        // 파일로 저장


    }

    // 파일 이름들의 해더
    // 현재는 "시드_"
    static public string FileName_Header()
    {
        return GTF_MakeSetting.seed.ToString() + "_";
    }

}
