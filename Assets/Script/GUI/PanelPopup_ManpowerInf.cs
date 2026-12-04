using System.Threading.Tasks;
using UnityEngine;

public class PanelPopup_ManpowerInf : MonoBehaviour
{
    public CharBase charBase;

    public UIItem_CharBase item_CharBase;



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
        //
        if( Player.UseGold( charBase.price_Manpower , true ) == false )
        {
            SJ_UIDefaultShortMsg.SetMsg_LANG( "BASE" , "INSUFFICIENT_GOLD" );
            return;
        }
        // 공통 팝업 
        // 검사 5000G 모집하겠습니까? RECRUIT
        string msg = charBase.GetName() + " " + charBase.price_Manpower.ToString() + "G " + SJ_Language.Str( "CITY_PART_Manpower" , "QS_RECRUIT" );
        SJ_UnityUI_CommonPopup.OpenCommonMsg_Curve( msg  , this , null , "OK_OnBuy");
    }

    public void OK_OnBuy()
    {
        
    }
}
