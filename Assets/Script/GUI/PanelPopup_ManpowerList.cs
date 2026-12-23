using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PanelPopup_ManpowerList : MonoBehaviour
{
    public List<CharBase> chars;

    public SJ_UIListItem sJ_UIListItem;

    // 표시할 용병 갱신 가격
    public Text text_priceUpdate;

    // 계산된 용병 갱신 가격
    public int price_update;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenReady( object arg )
    {
        // 외부에서 레퍼런스 그대로 넘긴 목록 , 변경하면 그대로 적용된다.
        chars = arg as List<CharBase>;
        sJ_UIListItem.Listing( chars );

        // 가격
        // 기본 가격에 도시등급 제곱 , 임시
        price_update =  (int)(1000.0f * Mathf.Pow( 2 , Player.city_cur.CityTierToGrade() ));
        SJ_UnityUI_Util.TextString( text_priceUpdate , price_update.ToString() + "G" );
    }

    public void OnClickItem( GameObject go )
    {
        UIItem_CharBase ui = go.GetComponent<UIItem_CharBase>();
        CharBase chr = ui.charBase;
        GameObject go_win = SJ_UnityUIMng_Curve.Open( "PanelPopup_ManpowerInf" , null , chr );
        PanelPopup_ManpowerInf manpowerInf = go_win.GetComponent<PanelPopup_ManpowerInf>();
        manpowerInf.go_Recv = gameObject;
    }

    public void OnBuyOK( CharBase charBase )
    {
        // 받은 리스트 목록에서 구매 캐릭터 삭제
        chars.Remove( charBase );
        sJ_UIListItem.Listing( chars );
    }

    // 돈으로 목록 갱신하기
    public void OnBT_UpdateGold()
    {
        if( Player.UseGold( price_update , true ) == false )
        {
            SJ_UIDefaultShortMsg.SetMsg_LANG( "BASE" , "INSUFFICIENT_GOLD" );
            return;
        }

        string msg = price_update.ToString() + "G " + SJ_Language.Str( "CITY_PART_Manpower" , "QS_UPDATE_GOLD" );
        SJ_UnityUI_CommonPopup.OpenCommonMsg_Curve( msg  , this , null , "OK_OnBT_UpdateGold" , true );
    }

    public void OK_OnBT_UpdateGold()
    {
        Player.UseGold( price_update );
        
        ((CityPart_ManpowerPlacementAgency)Player.city_cur.partGroup.GetCityPart( typeof( CityPart_ManpowerPlacementAgency )) ).UpdateChars();
        sJ_UIListItem.Listing( chars );
        GTF_UI.UpdateUI_Main();
    }

    // 아이템으로 목록 갱신하기
    // 아이템 창 (짧은 버전) 열기
    // 태그 "MANPOWER_UPDATE" 가 있는 아이템 들만..
    public void OnBT_UpdateITEM()
    {
        // 숏폼 아이템 목록
        PanelPopup_ItemList.OpenItemList( "PanelPopup_ItemList_Short" , this , "OnSelItem" , 2 , _ITEM_TYPE.Consume ,
        new SortFilterItem._FILTER( _ITEM_TYPE.None , _EQUIP_CHR_PART.None , "" , "" , "MANPOWER_UPDATE" , 0,0,0 ) );
    }

    public void OnSelItem( ItemBase item )
    {
        Player.RemoveItem( 2 , item );

        ((CityPart_ManpowerPlacementAgency)Player.city_cur.partGroup.GetCityPart( typeof( CityPart_ManpowerPlacementAgency )) ).UpdateChars();
        sJ_UIListItem.Listing( chars );
        GTF_UI.UpdateUI_Main();
    }
}
