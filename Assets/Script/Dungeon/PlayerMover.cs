using UnityEngine;
using TilemapTool;

public class PlayerMover : SJ_MapTileMover
{
    static public PlayerMover G;

    public GTF_TileMap mapView_Claude;

    // 일단 다음 요소들중에 하나만 하고 
    // 대신 우선순위 대로 한다.
    // 맵 만들때 밑에 사항들이 중복 되지 않게 한다.

    // 1. 트리거 레이어
    // 도착위치의 2번 레이어 트리거 
    // 던전 메이커의 특수 방( 보스 던전 등등 )

    // 2. 상호작용 : 제자리 객체 ( 바닥 포털등등 ) , 1번 레이어

    // 3. 상호작용 : 주인공 앞 객체 ( 보물 상자 ) , 1번 레이어

    // 4. 일반 전투 등등

    // 동시에 한다면  싱크 스택으로 하면 된다.

    void Awake()
    {
        G = this;
        //sJ_MapTile = mapView_Claude;
    }

    void Update()
    {
        OnUpdateInput();
    }

    public void SetMap(GTF_TileMap tile_map )
    {
        mapView_Claude = tile_map;
        sJ_MapTile = tile_map;
    }

    public override void OnMoveStart()
    {
        PanelMENU_FieldObjInter.Clear_MENU();
    }

    public override void OnMoveEnd()
    {
        InGame.OnEnd_PlayerOneMove();
        Prc_MoveEnd();
    }

    public void Prc_MoveEnd()
    {
        // 트리거 레이어 2 번 , 현재 타일

        ObjectPlacement placement = mapView_Claude.GetObjectPlacement( 2 , cur_pos );
        if( placement != null )
        {
            // 트리거 체크
            string trg_evt = placement.GetCustom<string>( "TRG_EVT" );
            if( string.IsNullOrEmpty( trg_evt ) == false )
            {
                // 트리거 실행
                // if( MapEventPlayer.RunEventPlay( trg_evt ) == false )
                // {
                // }
                // return;
                MapEventPlayer.RunEventPlay( trg_evt );
            }
        }

        // 바닥 객체 
        SJ_TileCoordBase tile_obj_cur = mapView_Claude.GetTileCoordInst( cur_pos , 1 );
        if( tile_obj_cur != null && tile_obj_cur.OnAble_Interact() && tile_obj_cur.nowPosInterAble )
        {
            tile_obj_cur.OnPre_Interact();
            return;
        }

        // 앞 객체
        SJ_TileCoordBase tile_obj_front = mapView_Claude.GetTileCoordInst( GetPos_Front() , 1 );
        if( tile_obj_front != null && tile_obj_front.OnAble_Interact()  && tile_obj_front.frontInterAble)
        {
            tile_obj_front.OnPre_Interact();
            return;
        }

        // 일반 전투 체크
        if( DungeonBattleInCounter.OnMoveEnd() )
        {
            // 배틀 시작
            // ..
        }
    }

    public void Ready()
    {
        InitPos( mapView_Claude.PlayerStartPos() );
    }

    override public bool OnCheckMoveAblePos( Vector2Int pos )
    {
        // 아이템 자리 이동 불가
        // 레이어 1 번 , 값 2~5
        int tile_val = GTF_TileMap.G.GetObjectPlacement_UserValue( 1 , pos );

        Debug.Log( "OnCheckMoveAblePos : " + pos + " : " + tile_val );

        if( tile_val >= 2 && tile_val <= 5 )
        {
            return false;
        }
        return true;
    }

}
