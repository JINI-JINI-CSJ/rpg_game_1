using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
/// <summary>
/// 캐릭터 정보
/// </summary>
public class UIItem_CharBase : MonoBehaviour
{
    public Image image_Icon;
    public Image image_Full;
    public Text text_Name;
    public Text text_About;// 대략 개요 표시
    public Text text_Price;

    [System.Serializable]
    public class _STAT_VAL_UI
    {
        public Text text_Name;
        public Text text_ValBase;
        public Text text_ValAdd;

        public void SetInf( CHAR_STAT stat , int val_base , int val_add )
        {
            SJ_UnityUI_Util.TextString( text_Name , SJ_Language.Str( "BASE" , stat.ToString() ) );
            SJ_UnityUI_Util.TextString( text_ValBase , val_base.ToString() );

            if( val_add > 0 )
            {
                SJ_UnityUI_Util.TextString( text_ValAdd , "(+" + val_add.ToString() + ")" );
            }
            else
            {
                SJ_UnityUI_Util.TextString( text_ValAdd );
            }
            
        }
    }
    public List<_STAT_VAL_UI> _STAT_VAL_s;


    public CharBase charBase;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnInit( object arg )
    {
        charBase = arg as CharBase;
        UpdateUI();
    }

    public void UpdateUI()
    {
        if( charBase == null ) return;

        // 이미지
        if( image_Icon != null )SJ_UnityUI_Util.Image_Load( image_Icon , charBase.csv.GetPath_ImageIcon() );
        if( image_Full != null )SJ_UnityUI_Util.Image_Load( image_Full , charBase.csv.GetPath_ImageFull() );

        // 이름
        if( text_Name != null )SJ_UnityUI_Util.TextString( text_About , charBase.GetName() );  

        // 요약 : 레벨 이름 강화
        if( text_About != null )
        {
            string desc = "LV." + charBase.LEVEL + " " + charBase.GetName();
            int add_stat_lv = charBase.charPrcValue.charValue_Bonus.bonus_val;
            if( add_stat_lv > 0 )
            {
                desc += "  +" + add_stat_lv;
            }
            SJ_UnityUI_Util.TextString( text_About , desc );            
        }

        // stat 수치
        for( int i = 0 ; i < _STAT_VAL_s.Count ; i++ )
        {
            if( i >= (int)CHAR_STAT.MAX ) break;
            CHAR_STAT stat = (CHAR_STAT)i;
            _STAT_VAL_UI uI = _STAT_VAL_s[i];

            SJ_PrcValue prcValue = charBase.charPrcValue.FindAlloc_SJ_PrcValue( i );
            int val_base = (int)prcValue.src;
            int val_add = prcValue.last_int - val_base;
            uI.SetInf( (CHAR_STAT)i , val_base , val_add );
        }
        
        // 가격
        if( text_Price != null ) SJ_UnityUI_Util.TextString( text_Price , charBase.price_Manpower.ToString() + "G" );  
    }


}
