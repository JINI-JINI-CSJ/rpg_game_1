using System;
using System.Collections.Generic;
using System.IO;
using CldTagSystem;
using UnityEngine;

// 클래스 진화 돌파 등급 , 최대 레벨 상승
// 다음 클래스 돌파는 특수아이템이 있어야 한다.


public enum _ARMY_FORCE
{
    None = 0,
    Player , 
    Enemy , 
}

// 캐릭터 객체 기본 , 플레이어 파티 , 적군 등등
public class CharBase 
{
    // 
    public uint UID;
    //===========================================
    // 설정
    // 원본으로만 가지고 있자. 실제값은 charPrcValue 에서 한다.
    public CSV_CharBaseStat csv;    
    public int LEVEL;
    public _ARMY_FORCE armyForce;
    //public CSV_MagicPropDefine magic_prop; // 방어 마법 속성 , null 이면 없음
    //===========================================


    //===========================================
    // 현재 상태 , 저장
    public int cur_HP;
    public int cur_MP;
    public List<ItemBase> items_EQ = new();    

    // 상태이상 , 각종 버프 디버프 등등
    public CldTagManager<StateSkillBase> tagStateObj = new();

    // 용병일 경우 가격
    public int price_Manpower;

    //===========================================
    // 현재 상태 , 인게임
    public CharPrcValue     charPrcValue = new();
    // 캐릭터 내장 스킬
    public List<SkillBase> skills_Chr = new();
    // 추가 스킬
    public List<SkillBase> skills_ADD = new();
    // 전투에서 공격을 선택했을때 기본 공격
    public SkillBase skillBase_Default;
    // 배틀 중 전투 커멘드
    public BattleCommand command;

    // 상태 태그들
    public const string TAG_STATE_SKILL         = "TAG_STATE_SKILL"; // 모든 상태 스킬 태그 
    public const string TAG_STATE_SKILL_GOOD    = "TAG_STATE_SKILL_GOOD";
    public const string TAG_STATE_SKILL_BAD     = "TAG_STATE_SKILL_BAD";

    // 상태 스킬 등록은 다음과 같이 3파트
    // <주요> TAG_STATE_SKILL , <보조> TAG_STATE_SKILL_GOOD , <세부> [클래스 이름]


    //===========================================


    //===========================================
    // 알림 함수
    public SJ_COMMON.Func_VOID func_TurnInit;
    public SJ_COMMON.Func_Arg_BOOL func_BattleCommandInputWait;
    public SJ_COMMON.Func_Arg_BOOL func_SelectTarget;           // 스킬 및 아이템 대상 선택
    public SJ_COMMON.Func_VOID func_ANI_ATK;
    public SJ_COMMON.Func_VOID func_ANI_Damage;
    public SJ_COMMON.Func_VOID func_ANI_KO;
    public SJ_COMMON.Func_Arg func_RecvSkill;   // 스킬 받기 , 공격 맞기 , 힐받기 , 아이템 사용 대상 등등


    // 공통 전달 이벤트
    public delegate void FuncEventChr(string tag , SJ_DIC<string> dic);
    public event FuncEventChr evt_Chr;

    //===========================================
    // 

    static public void SaveList( BinaryWriter bw , List<CharBase> chars )
    {
        bw.Write( chars.Count );
        foreach( var s in chars )
        {
            s.Save( bw );
        }
    }

    static public List<CharBase> LoadList( BinaryReader br )
    {
        List<CharBase> chars = new();
        int c = br.ReadInt32();
        for( int i = 0 ; i < c ; i++ )
        {
            CharBase chr = new();
            chr.Load( br );
            chars.Add(chr);
        }
        return chars;
    }

    public void Save( BinaryWriter bw )
    {
        // 기본 데이터
        bw.Write( UID );
        bw.Write( csv.ID_int );
        bw.Write( LEVEL );
        bw.Write( (byte)armyForce );

        // 상태 데이터 , 플레이 아닌 경우는 필요 없긴하다.
        bw.Write( cur_HP );
        bw.Write( cur_MP );
        SJ_ID_INT_Mng.SaveListRef<ItemBase>( bw , items_EQ );
        List<StateSkillBase> states = tagStateObj.GetALLObj();
        StateSkillBase.SaveList( bw , states );
    }

    public void Load( BinaryReader br )
    {
        UID = br.ReadUInt32();
        if( UID > 0 ) SJ_ID_INT_Mng.G.AddInstObj( this , UID );
        int csv_id = br.ReadInt32();
        LEVEL = br.ReadInt32();
        armyForce = (_ARMY_FORCE)br.ReadByte();

        cur_HP = br.ReadInt32();
        cur_MP = br.ReadInt32();
        SJ_ID_INT_Mng.LoadListRef( br , items_EQ );
        List<StateSkillBase> states = StateSkillBase.LoadList( br );
        foreach( var s in states )
        {
            tagStateObj.AddTags( s , s.Tag() );
        }

        Leveling();
        InitSkill_Chr();
    }

    public CharBase Copy()
    {
        CharBase charBase = new();
        charBase.Make( csv , LEVEL , armyForce );

        return charBase;
    }

    public CharBase()
    {
        for( int i = 0 ; i < (int)_EQUIP_CHR_PART.MAX ; i++ )items_EQ.Add(null);
        charPrcValue.func_UpdateALL = OnUpdate_PrcValue;
    }

    public string GetName()
    {
        return csv?.GetName();
    }

    public string GetDesc()
    {
        return csv?.GetDesc();
    }
    public bool Check_JOB_BASE( JOB_BASE job_base )
    {
        if( csv.jOB_BASE == job_base ) return true;
        return false;
    }

    public bool Check_JOB_TAG( string tag )
    {
        if( csv.tag.Contains( tag ) ) return true;
        return false;
    }


    public bool Check_JOB_TAG_List( List<string> lt )
    {
        foreach( var s in lt )
        {
            if( Check_JOB_TAG(s) ) return true;
        }
        return false;
    }

    public void ClearEventChr()
    {
        evt_Chr = null;
    }

    public void CallEventChr( string tag , SJ_DIC<string> dic )
    {
        evt_Chr?.Invoke( tag , dic );
    }

    public SkillBase GetDefaultSkill()
    {
        return skillBase_Default;
    }

    static public CharBase InstCharBase_CSV( int csv_id , int level , _ARMY_FORCE _force )
    {
        CSV_CharBaseStat csv_load = GTF_CSV.csv_Char_ALL.Find_Int( csv_id ) as CSV_CharBaseStat;
        if( csv_load == null )
        {
            Debug.LogError( "InstCharBase_CSV  csv_load == null : " + csv_id );
            return null;            
        }

        CharBase charBase = new();
        charBase.Make( csv_load , level , _force );
        return charBase;
    }

    static public CharBase InstCharBase_CSV( CSV_CharBaseStat csv_load , int level , _ARMY_FORCE _force )
    {
        CharBase charBase = new();
        charBase.Make( csv_load , level , _force );
        return charBase;
    }

    public void Make( CSV_CharBaseStat _csv , int level , _ARMY_FORCE _force )
    {
        SetCSV( _csv );
        LEVEL = level;

        Leveling();
        InitSkill_Chr();

        armyForce = _force;
        cur_HP = charPrcValue.HP;
        cur_MP = charPrcValue.MP;
    }


    public void SetCSV( CSV_CharBaseStat _csv )
    {
        csv = _csv.Copy();
    }

    // 원본 csv 기준으로 다시 계산한다.
    public void Leveling(int lv = -1)
    {
        if( lv > 0 )LEVEL = lv;
        charPrcValue.CalcLevel_BySrc( csv.charPrcValue , LEVEL );
    }

    // 아이템이나 상태이상으로 업데이트가 됐다.
    public void OnUpdate_PrcValue()
    {
        // 일단 hp , mp 최대치만 제한하자.
        if( cur_HP > charPrcValue.HP )cur_HP = charPrcValue.HP;
        if( cur_MP > charPrcValue.MP )cur_HP = charPrcValue.MP;
    }

    //=============================================================================================
    // 스킬
    public SkillBase AddSkill( CSV_Skill csv_skill , List<SkillBase> skills)
    {
        SkillBase skill = SkillBase.InstSkill( csv_skill );
        skill.cur_charHave = this;

        skills.Add( skill );
        return skill;
    }

    public void AddSkill_ADD( SkillBase skill )
    {
        skill.cur_charHave = this;
        skills_ADD.Add(skill);
    }

    public void InitSkill_Chr()
    {
        if( skills_Chr.Count > 0 ) return;

        // 기본 스킬, 일단 없는 경우는 없게..
        CSV_Skill csv_skill_weapon = GTF_CSV.csv_SkillPage_NORMAL.Find_Int( csv.Weapon_Skill_ID ) as CSV_Skill;
        if( csv_skill_weapon == null )
        {
            Debug.LogError( "기본 스킬 없음!!! : " + csv.ID_int );
            return;
        }
        skillBase_Default = AddSkill( csv_skill_weapon , skills_Chr );

        CSV_Skill csv_skill_armor = GTF_CSV.csv_SkillPage_NORMAL.Find_Int( csv.Armor_Skill_ID ) as CSV_Skill;
        if( csv_skill_armor != null )
        {
            AddSkill( csv_skill_armor , skills_Chr );
        }
    }    
    
    public List<SkillBase> GetSkills_ALL()
    {
        List<SkillBase> lt = new();
        lt.AddRange( skills_Chr );
        lt.AddRange( skills_ADD );
        return lt;
    }

    public List<SkillBase> GetSkills( SKILL_ACTIVE_TYPE skill_type )
    {
        List<SkillBase> all = GetSkills_ALL();

        if( skill_type == SKILL_ACTIVE_TYPE.ALL )
        {
            return all;
        }

        List<SkillBase> lt = new();

        foreach( var s in lt )
        {
            if( s.csv.skill_type == skill_type ) lt.Add(s);
        }
        return lt;
    }

    //
    //=============================================================================================


    //=============================================================================================
    // 장비 아이템
    public ItemBase GetEquipItem( _EQUIP_CHR_PART part )
    {
        return items_EQ[(int)part];
    }

    // 장비하기 
    // 반환 : 기존 장비
    public ItemBase Add_EquipItem( ItemBase item_eq )
    {
        ItemBase item_recent = Remove_EquipItem( item_eq.csv.eq_part );
        item_eq.Add_EquipChar( this );
        items_EQ[(int)item_eq.csv.eq_part] = item_eq;
        return item_recent;
    }

    public ItemBase Remove_EquipItem( _EQUIP_CHR_PART part )
    {
        ItemBase item_recent = GetEquipItem( part );
        if( item_recent != null )
        {
            item_recent.Remove_EquipChar( this );
        }
        return item_recent;
    }
    //
    //=============================================================================================

    //=============================================================================================
    // 상태이상 



    //
    //=============================================================================================

    public void GetDamage( int damage )
    {
        cur_HP -= damage;
        if( cur_HP <= 0 )
        {
            cur_HP = 0;
            func_ANI_KO?.Invoke();
        }
        else
        {
            Call_ANI_Damage();
        }
         

        Debug.Log( csv.name + " : 데미지 : " + damage + "      hp : " + cur_HP );
    }

    // 커맨드를 입력가능한 캐릭터
    // KO , 수면 , 마비 등등 캐릭터는 제외
    public bool AbleBattleCommand_Ready()
    {
        if( cur_HP < 1 ) return false;
        return true;
    }

    public bool Check_ExistCommand()
    {
        if( command == null ) return false;
        return true;
    }

    public void Call_TurnInit()
    {
        func_TurnInit?.Invoke();
    }
    
    public void Call_BattleCommandInputWait( bool b )
    {
        func_BattleCommandInputWait?.Invoke(b);
    }

    public void Call_SelectTarget( bool b )
    {
        func_SelectTarget?.Invoke( b );
    }
    
    public void Call_ANI_ATK()
    {
        func_ANI_ATK?.Invoke();
    }

    public void Call_ANI_Damage()
    {
        func_ANI_Damage?.Invoke();
    }

    public void Call_RecvSkill( SkillBase skill )
    {
        func_RecvSkill?.Invoke( skill );
    }

    public bool IsLive()
    {
        if( cur_HP > 0 ) return true;
        return false;
    }

    public List<SkillBase> GetSkills_Battle()
    {
        List<SkillBase> skills = new();
        return skills;
    }

    public void ClearBattleCommand()
    {
        command = null;
    }

    public bool InputAble_BattleCommand()
    {
        if( command == null ) return true;
        return false;
    }


    public void Auto_Command()
    {
        // 공격형 , 지원형 등에 따라서 ..
        // 지원형이고 , 아군에 회복 등이 필요한 경우이면 회복 가능 스킬

        // 일단 무조건 공격
        command = new BattleCommand();
        command.cmd_cate = BATTLE_COMMAND_CATE.Attack;
        command.skill = skillBase_Default;
        command.sel_group = BattleTargetSelector.RandomTargetOpp_One( armyForce );
        
    }

    virtual public void OnMakeCommand()
    {
        Auto_Command();
    }


    public void TurnAction_Start()
    {
        // 행동불가.. ko , 수면 마비 등등
        if( AbleBattleCommand_Ready() == false )
        {
            OnEnd_TurnAction();
            return;
        }

        if( command == null )
        {
            Debug.LogError( "커멘드 없음!!!" );
            return;
        }

        Call_ANI_ATK();
        if( command.skill != null )
        {
            command.skill.Action( command.sel_group );
            return;
        }

        if( command.item != null )
        {
            command.item.Action( command.sel_group );
            return;
        }

        // 도망 처리 등등

    }

    // 객체 뷰어에서 호출한다.
    public void OnEnd_TurnAction()
    {
        BattleMain.NextCharAction();
    }
}
