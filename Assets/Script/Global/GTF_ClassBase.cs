using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class MENU_CMD
{
    public string title;
    public int ID;

    public MENU_CMD(){}

    public MENU_CMD( int _menu_id  , string part , string word = "" , int lang_id = -1 , string str_add = "" )
    {
        Set( _menu_id  , part , word , lang_id , str_add );
    }

    public void Set(int _menu_id  , string part , string word = "" , int lang_id = -1 , string str_add = ""  )
    {
        string str_menu = "";
        if( lang_id > -1 )
        {
            str_menu = SJ_Language.Str( part , lang_id );
        }
        else
        {
            str_menu = SJ_Language.Str( part , word );
        }
        title = str_menu + str_add;
        ID = _menu_id;
    }
}

/// <summary>
/// 상속용  기본 인터페이스 
/// 가상함수만 만들고 각자 구현하자.
/// </summary>

public class GTF_ClassBase
{
    virtual public string OnGetName(){return "";}
    virtual public string OnGetDesc(){return "";}

    virtual public void OnSet_UID( uint val ){}
    virtual public uint OnGet_UID(){ return 0; }

    virtual public void OnSetMapCoord( int x , int y ){}
    virtual public Vector2Int OnGetMapCoord(){ return Vector2Int.zero; }

    virtual public void OnSave( BinaryWriter bw ){}
    virtual public void OnLoad( BinaryReader br ){}

    // 메뉴 보이기 , 나가기는 밖에서 한다.
    //virtual public List<MENU_CMD> OnMenuView() { return null; }

    virtual public void OnMenuInit( List<MENU_CMD> cMDs ){}

    virtual public void OnMenuSelect( MENU_CMD menu ){}
}


// 맵 좌표 전용 클래스
// uid 등록 클래스 구분용
public class GTF_Class_CoordSpot : GTF_ClassBase{}

