using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// 주인공이 장비 아이템 획득하면 UID 생성 저장 
/// 그 전에는 딱히 uid 생성 안하기
/// 
/// </summary>
public class ItemBase
{
    //=======================
    // 기본 데이터 , 공통
    public CSV_Item csv;    

    //=======================
    // 장비 아이템 아닐때만.
    public int cur_count = 1;


    //=======================
    // 장비 아이템
    public uint UID;
    // 레벨
    public int LEVEL;    
    // 추가 수치 
    public ChrValue_ScoreFix chrValue_ScoreFix = new();
    // 추가 효과 스킬
    public SkillBaseGroup skillBaseGroup = new();

    public int price;

    //=======================
    // 인게임
    public CharPrcValue charPrcValue = new();
    // 장비 캐릭터 , 장비 아이템일때만
    public CharBase cur_eq_chr;


    static public ItemBase InstItemBase( int csv_id )
    {
        CSV_Item csv = GTF_CSV.csv_ItemPage_ALL.Find_Int( csv_id ) as CSV_Item;
        if( csv == null ) return null;
        return InstItemBase( csv );
    }

    static public ItemBase InstItemBase( CSV_Item csv )
    {
        ItemBase inst_item = null;
        if( string.IsNullOrEmpty( csv.class_name ) == false )
        {
            inst_item = SJ_CSharpUtil.NewClass_Str( csv.class_name ) as ItemBase;
        }
        else
        {
            inst_item = new();
        }
        inst_item.SetCSV(csv);
        return inst_item;
    }

    virtual public _ITEM_TYPE OnGet_ITEM_TYPE()
    {
        if( csv != null ) return csv.item_type;
        return _ITEM_TYPE.None;
    }

    public bool Use( string msg )
    {
        if( OnCheckUseAble() == false ) return false;
        skillBaseGroup.Use(msg);
        OnUse(msg);
        return true;
    }

    virtual public bool OnCheckUseAble(){ return true; }
    virtual public void OnUse(string msg){}

    public void SetCSV( CSV_Item _csv )
    {
        csv = _csv;
        charPrcValue.Copy( csv.charPrcValue );
    }

    public string GetName()
    {
        return csv?.GetName();
    }

    public string GetDesc()
    {
        return csv?.GetDesc();
    }

    // 기존 csv 기준으로 레벨링
    public void Leveling( int lv )
    {
        LEVEL = lv;
        charPrcValue.CalcLevel_BySrc( csv.charPrcValue , LEVEL );
    }

    public void Add_EquipChar( CharBase charBase )
    {
        this.cur_eq_chr = charBase;

        if( charPrcValue.HP > 0 )               charBase.charPrcValue.ADD_VAL_INF( (int)CHAR_STAT.HP            , this , charPrcValue.HP );
        if( charPrcValue.MP > 0 )               charBase.charPrcValue.ADD_VAL_INF( (int)CHAR_STAT.MP            , this , charPrcValue.MP );
        if( charPrcValue.ACTION_SPEED > 0 )     charBase.charPrcValue.ADD_VAL_INF( (int)CHAR_STAT.ACTION_SPEED  , this , charPrcValue.ACTION_SPEED );
        if( charPrcValue.ATK_P > 0 )            charBase.charPrcValue.ADD_VAL_INF( (int)CHAR_STAT.ATK_P         , this , charPrcValue.ATK_P );
        if( charPrcValue.DEF_P > 0 )            charBase.charPrcValue.ADD_VAL_INF( (int)CHAR_STAT.DEF_P         , this , charPrcValue.DEF_P );
        if( charPrcValue.HIT_RATE_P > 0 )       charBase.charPrcValue.ADD_VAL_INF( (int)CHAR_STAT.HIT_RATE_P    , this , charPrcValue.HIT_RATE_P );
        if( charPrcValue.EVASION_RATE_P > 0 )   charBase.charPrcValue.ADD_VAL_INF( (int)CHAR_STAT.EVASION_RATE_P, this , charPrcValue.EVASION_RATE_P );
        if( charPrcValue.ATK_M > 0 )            charBase.charPrcValue.ADD_VAL_INF( (int)CHAR_STAT.ATK_M         , this , charPrcValue.ATK_M );
        if( charPrcValue.DEF_M > 0 )            charBase.charPrcValue.ADD_VAL_INF( (int)CHAR_STAT.DEF_M         , this , charPrcValue.DEF_M );
    }

    public void Remove_EquipChar( CharBase charBase )
    {
        this.cur_eq_chr = null;
        charBase.charPrcValue.REMOVE_VAL_INF_RefClass( this );
    }

    virtual public BATTLE_ACTION_TARGET GetTargetType()
    {
        return BATTLE_ACTION_TARGET.One_Self_ALL;
    }

    // 인자 : 사용자
    virtual public void SelectTarget( CharBase chr , SJ_COMMON.Func_Arg func_ok = null , SJ_COMMON.Func_VOID func_cancel = null )
    { 
        List<BATTLE_SEL_GROUP> lt = BattleTargetSelector.MakeSelectGroup( chr.armyForce , GetTargetType() );
        OnSelectTargetDefault( lt );

        BattleTargetSelector.Show( true , func_ok , func_cancel );
    }

    virtual public void OnSelectTargetDefault( List<BATTLE_SEL_GROUP> lt )
    {
        if( lt.Count > 0 )
        {
            BattleTargetSelector.SetCursor( lt[0] );
        }
    }

    virtual public void Action( BATTLE_SEL_GROUP sel_group ){}        



    static public void SaveList( BinaryWriter bw , List<ItemBase> lt )
    {
        bw.Write( lt.Count );
        foreach( var s in lt )
        {
            if( s.GetType() == typeof(ItemBase) ) bw.Write((byte)1);
            //else if( s.GetType() == typeof(Item_MatterMixture) ) bw.Write((byte)2);
            s.OnSave( bw );
        }
    }

    static public List<ItemBase> LoadList( BinaryReader br )
    {
        List<ItemBase> lt = new();
        int c = br.ReadInt32();

        for( int i = 0 ; i < c ; i++ )
        {
            ItemBase item = null;

            byte bt = br.ReadByte();
            switch( bt )
            {
                case 1: item = new ItemBase(); break;
                //case 2: item = new Item_MatterMixture(); break;
                default:
                    {
                        Debug.LogError( "ItemBase item bt : " + bt );
                    }
                    break;
            }
            item.OnLoad( br );
            lt.Add(item);
        }

        return lt;
    }


    // 장비아이템일 경우만 추가 정보
    // 일반적으로는 csv  저장 , 개수도 일단 저장
    virtual public void OnSave( BinaryWriter bw )
    {
        bw.Write( csv.ID_int );
        bw.Write( cur_count );

        // UID 일단 저장
        // 이후 있으면 추가 정보 , 없으면 저장 안함
        bw.Write( UID );
        if( UID > 0 )
        {
            bw.Write(LEVEL);
            chrValue_ScoreFix.Save(bw);
            skillBaseGroup.Save(bw);
        }
    }
    
    virtual public void OnLoad( BinaryReader br )
    {
        int csv_id = br.ReadInt32();
        csv = GTF_CSV.csv_ItemPage_ALL.Find_Int( csv_id ) as CSV_Item;
        cur_count = br.ReadInt32();
        UID = br.ReadUInt32();
        if( UID > 0 )
        {
            SJ_ID_INT_Mng.G.AddInstObj( this , UID );
            LEVEL = br.ReadInt32();
            chrValue_ScoreFix.Load( br );
            skillBaseGroup.Load(br);
        }
    }
}

