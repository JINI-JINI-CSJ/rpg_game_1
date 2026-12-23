using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 숫자 입력 패드가 있는 형태의 입력기
/// 
/// 키패트 또는 계산기 숫자 입력 폼
/// 
/// </summary>
public class SJ_UIInputNumTouch : MonoBehaviour
{
    public Text text_view;

    public string str_input_num;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnClickNum( string num )
    {
        str_input_num += num;
        Update_ViewNum();
    }

    public void OnClickDelete()
    {
        if( str_input_num.Length > 0 )
        {
            str_input_num.Remove( str_input_num.Length - 1 );
        }
        Update_ViewNum();
    }

    public void OnClick_Plus()
    {
        // 1을 더한다.
        int val = SJ_CSV_Common.TryParseInt( str_input_num );
        val++;
        str_input_num = val.ToString();
        Update_ViewNum();
    }

    public void Update_ViewNum()
    {
        string str = SJ_UnityMisc_1.Int_TO_CommaSTR( SJ_CSV_Common.TryParseInt( str_input_num ) );
        SJ_UnityUI_Util.TextString( text_view , str );
    }

    public int GetCurNum()
    {
        return SJ_CSV_Common.TryParseInt( str_input_num );
    }
}
