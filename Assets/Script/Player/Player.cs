using UnityEngine;
using UnityEngine.Video;

public class Player
{
    static public bool loaded;    
    static public PlayerSaveFile    saveFile = new();
    static public BattleParty       battleParty = new();
    static public CharBase          char_Hero;              // 주인공 캐쉬

    /// <summary>
    /// 인벤토리 , 장비품 , 교역 창고 , 수집품 
    /// 
    /// [소모품 , 장비품] - 일반 인벤 
    ///     - 플레이어 파티 기본 , 업그레이드 가능
    ///     - 사무실 부서 기능 인벤 , 항시 이동 가능
    ///     - 던전 공략때 기본 인벤으로만 탐험한다. 교역품도 여기에 포함된다.
    /// 
    /// [교역품] - 창고 
    ///     - 이동제한 , 다른 마을로 이동하려면 턴 소요 및 전투 발생
    ///     - 플레이어 부서 구입 필수 , 게임에서는 마차나 비공정 같은 형태 , 
    ///     - 마을이나 던전에서 전부 수령하지 못하면 남아 있기. 무한정으로 맡겨놓을수는 없다. 
    ///     - 각 마을던전 임시 창고 업그레이드 가능 , 외부 던전은 연결된 마을창고
    ///     - 
    /// 
    /// [수집품] - 등록전용 , 현재는 플레이어 고정 , 현재는 따로 컨텐츠는 없다.
    /// 
    /// </summary>
    static public PlayerInventory   inventory = new();      // 현재 인벤 , 던전 탐험용

    static public int TURN_WORLD = 1;
    static public int GOLD;

    // 사무실 부서들
    static public OfficeGroup office = new();

    static public City city_cur;// 현재 도시

    static public void LoadUserFile()
    {
        if( loaded )return;
        loaded = true;
        saveFile._Load();
    }

    static public void SaveUserFile()
    {
        saveFile._Save();
    }

    // 최초 인트로 씬에서 실행
    // csv 1 번으로 캐릭터 만들고 , 전열 1에 등록
    static public bool FirstPlay()
    {
        if( char_Hero != null ) return false;

        // 주인공 캐릭터
        char_Hero = CharBase.InstCharBase_CSV( 1 , 1 , _ARMY_FORCE.Player );
        battleParty.Add( 0 , char_Hero );

        // 기본 무기 장착
        ItemBase item_1 = inventory.AddNew( 1 );
        char_Hero.Add_EquipItem( item_1 );

        return true;
    }

    static public bool UseGold( int use , bool only_check = false )
    {
        if( GOLD < use ) return false;
        if( only_check ) return true;
        GOLD -= use;
        return true;
    }

}
