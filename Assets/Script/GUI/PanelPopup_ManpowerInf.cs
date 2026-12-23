using System.Threading.Tasks;
using UnityEngine;
/// <summary>
/// 용병 구입창
/// </summary>
public class PanelPopup_ManpowerInf : MonoBehaviour
{
    public CharBase charBase;
    public UIItem_CharBase item_CharBase;

    public GameObject go_Recv;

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
        charBase = arg as CharBase;
        item_CharBase.OnInit( charBase );
    }

    public void OnBuy()
    {
        PlayerOffice_ManpowerAgency office_ManpowerAgency = (PlayerOffice_ManpowerAgency)Player.office.Get( typeof(PlayerOffice_ManpowerAgency));

        // 비용 확인
        if( Player.UseGold( charBase.price_Manpower , true ) == false )
        {
            SJ_UIDefaultShortMsg.SetMsg_LANG( "BASE" , "INSUFFICIENT_GOLD" ); 
            return;
        }

        // 파티 및 대기소 , 고용 가능 확인
        if( Player.battleParty.Check_FULL() && 
            office_ManpowerAgency.Check_FULL())
        {
            SJ_UIDefaultShortMsg.SetMsg_LANG( "CITY_PART_Manpower" , "DISABLE_RECRUIT" ); 
            return;
        }


        // 공통 팝업 
        // 검사 5000G 모집하겠습니까? RECRUIT
        string msg = charBase.GetName() + " " + charBase.price_Manpower.ToString() + "G " + SJ_Language.Str( "CITY_PART_Manpower" , "QS_RECRUIT" );
        SJ_UnityUI_CommonPopup.OpenCommonMsg_Curve( msg  , this , null , "OK_OnBuy");
    }

    public void OK_OnBuy()
    {
        Player.UseGold( charBase.price_Manpower );

        CharBase charBase_copy = charBase.Copy();

        PlayerOffice_ManpowerAgency office_ManpowerAgency = (PlayerOffice_ManpowerAgency)Player.office.Get( typeof(PlayerOffice_ManpowerAgency));

        if( Player.battleParty.Check_FULL() == false )
        {
            // 파티에 넣기
            Player.battleParty.Add( charBase_copy );
            SJ_UIDefaultShortMsg.SetMsg_LANG( "CITY_PART_Manpower" , "JOIN_PARTY" ); 
        }
        else if( office_ManpowerAgency.Check_FULL() == false )
        {
            // 대기소로 가기
            office_ManpowerAgency.AddChar( charBase_copy );
            SJ_UIDefaultShortMsg.SetMsg_LANG( "CITY_PART_Manpower" , "ADD_MANPOWER" ); 
        }
        else
        {
            // 이런일은 없다!!
        }

        GTF_UI.UpdateUI_Main();

        // 
        if( go_Recv != null )
        {
            SJ_Unity.SendMsg( go_Recv , "OnBuyOK" ,charBase );
        }

    }
}
