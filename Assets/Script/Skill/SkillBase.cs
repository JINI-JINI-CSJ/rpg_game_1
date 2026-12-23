using System.Collections.Generic;
using System.IO;
using UnityEngine;

public enum SkillBase_TYPE
{
    None = 0 ,
    SkillBase , // 일반 스킬
    Skill_EnemyStateAdd , 
    Skill_Make , 
    Skill_MakeNormal , 
    Skill_WeaponMastery , 

}

/// <summary>
/// 스킬 베이스
/// </summary>

public class SkillBase 
{
    public int LEVEL;

    //=============
    // 일반 스킬
    public CSV_Skill csv;    

    //=============
    // 메이킹 스킬
    // 기본 공격력 이외에 기타 지원 스킬도 참조 할수 있다.
    // 탐문 , 함정 해체 등등  메이킹으로 만들었을 경우 참조하자.
    public COMMON_MAKE_ACT_DATA make_data;
    // 궁극기 여부
    // 한번만 사용가능 
    public bool ULTIMATE; 
    public bool useAble_ULTIMATE;


    //=============
    //
    public CharBase cur_charHave;

    virtual public SkillBase OnInstClass()
    {
        return new SkillBase();
    }

    public SkillBase Copy()
    {
        SkillBase s = OnInstClass();
        s.LEVEL = LEVEL;
        s.csv = csv;
        if( make_data != null )s.make_data = make_data.Copy();
        s.ULTIMATE = ULTIMATE;
        s.useAble_ULTIMATE = useAble_ULTIMATE;
        OnCopy(s);
        return s;
    }

    public void OnCopy( SkillBase s ){}

    static public SkillBase InstSkill( int csv_id , int level = 1 )
    {
        CSV_Skill csv = GTF_CSV.csv_SkillPage_ALL.Find_Int( csv_id , true ) as CSV_Skill;
        if( csv == null )
        {
            return null;
        }
        return InstSkill( csv , level );
    }

    static public SkillBase InstSkill( CSV_Skill csv , int level = 1 )
    {
        SkillBase inst_skill = null;
        if( string.IsNullOrEmpty( csv.class_name ) == false )
        {
            inst_skill = SJ_CSharpUtil.NewClass_Str( csv.class_name ) as SkillBase;
            if( inst_skill == null )
            {
                Debug.LogError( "에러!!! csv.class_name : " + csv.ID_int );
                return null;
            }
        }
        else
        {
            inst_skill = new();
        }
        inst_skill.SetCSV(csv);
        inst_skill.LEVEL = level;
        return inst_skill;
    }

    //virtual public SkillBase_TYPE Get_SkillBase_TYPE(){return SkillBase_TYPE.SkillBase;}

    public void SetCSV( CSV_Skill _csv )
    {
        csv = _csv;
    }

    virtual public BATTLE_ACTION_TARGET GetTargetType()
    {
        if( make_data != null ) return make_data.GetBATTLE_ACTION_TARGET();
        return BATTLE_ACTION_TARGET.One_Opp_Front;
    }

    virtual public void SelectTarget( SJ_COMMON.Func_Arg func_ok = null , SJ_COMMON.Func_VOID func_cancel = null )
    {
        List<BATTLE_SEL_GROUP> lt = BattleTargetSelector.MakeSelectGroup( cur_charHave.armyForce , GetTargetType() );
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

    virtual public void Action( BATTLE_SEL_GROUP sel_group )
    {
        OnAction( sel_group );
        foreach( var s in sel_group.chars )
        {
            OnActionChar(s);
            s.Call_RecvSkill( this );
        }
    }
    virtual public void OnAction( BATTLE_SEL_GROUP sel_group ){}
    virtual public void OnActionChar( CharBase chr ){}
    // 플레이어 (바닥 유아이) 에  스킬 효과 
    virtual public void OnViewEffect_Player( GameObject go ){}
    // 적군에  스킬 효과 
    virtual public void OnViewEffect_Enemy( GameObject go ){}

    // 
    virtual public void OnUse(string msg ){}

    static  public void SaveList( BinaryWriter bw , List<SkillBase> skills )
    {
        bw.Write( skills.Count );

        foreach( var s in skills )
        {
            // 클래스 타입 , byte 
            System.Type type = s.GetType();
            if( type == typeof( SkillBase ) )               bw.Write( (byte)1 );
            if( type == typeof( Skill_EnemyStateAdd ) )     bw.Write( (byte)2 );
            if( type == typeof( Skill_Make ) )              bw.Write( (byte)3 );
            if( type == typeof( Skill_MakeNormal ) )        bw.Write( (byte)4 );
            if( type == typeof( Skill_WeaponMastery ) )     bw.Write( (byte)5 );
            s.OnSave( bw );            
        }
    }

    static public List<SkillBase> LoadList( BinaryReader br )
    {
        List<SkillBase> skills = new();
        int c = br.ReadInt32();
        for( int i = 0 ; i < c ; i++ )
        {
            byte bt_skill_type = br.ReadByte();
            SkillBase skill = null;
            switch( bt_skill_type )
            {
                case 1:skill = new SkillBase();break;
                case 2:skill = new Skill_EnemyStateAdd();break;
                case 3:skill = new Skill_Make();break;
                case 4:skill = new Skill_MakeNormal();break;
                case 5:skill = new Skill_WeaponMastery();break;
            }
            skill.OnLoad( br );            
            skills.Add(skill);
        }
        return skills;
    }    

    virtual public void OnSave( BinaryWriter bw )
    {
        // 일반 1 , 메이킹 2
        if( csv == null && make_data == null )
        {
            // 최소 1개 이상 이여야 한다.
            Debug.LogError( "csv == null && base_DATA == null" );
            return;
        }

        // 일단 각자 저장
        if( csv != null )
        {
            bw.Write( csv.ID_int );
        }
        else
        {
            bw.Write( (int)0 );
        }

        if( make_data != null )
        {
            bw.Write( (byte)1 );
            make_data.Save(bw);
        }
        else
        {
            bw.Write( (byte)0 );
        }
    }



    virtual public void OnLoad( BinaryReader br )
    {
        int csv_id = br.ReadInt32();
        csv = GTF_CSV.csv_SkillPage_ALL.Find_Int( csv_id ) as CSV_Skill;

        byte bt_make_data = br.ReadByte();
        if( bt_make_data == 1 )
        {
            make_data = new();
            make_data.Load( br );
        }
    }   
}


// 스킬객체 그룹
// 일단 중복 스킬은 제외하자.
public class SkillBaseGroup
{
    public List<SkillBase> skills = new();

    public void Copy( SkillBaseGroup group_src )
    {
        skills.Clear();
        foreach( var s in group_src.skills )
        {
            skills.Add( s.Copy() );
        }
    }

    public bool AddCSV( CSV_Skill csv )
    {
        SkillBase skill = skills.Find( x=> x.csv.ID_int == csv.ID_int);
        if( skill == null )
        {
            skill = SkillBase.InstSkill( csv );
            skills.Add(skill);
        }
        else
        {
            return false;
        }
        return true;
    }

    public void Save( BinaryWriter bw )
    {
        SkillBase.SaveList( bw , skills );
    }    

    public void Load( BinaryReader br )
    {
        skills = SkillBase.LoadList( br );
    }


    // 메이킹용 추가 스킬들
    // 추가 효과 스킬들 태그로 한다. 
    // 여러개를 동시에 할수 있다. pop 액션으로 한다.
    public void RandomAddEffSkill( Mng_X128SS rd , int total , int good_bad , _BIAS_EQ_ITEM_EFF_ADD bias_eq_item_eff = null )
    {
        if( total < 1 ) return;
        string tag = GTF_Define.EQ_ITEM_ADD_EFF_GOOD;
        if( good_bad == -1 ) tag = GTF_Define.EQ_ITEM_ADD_EFF_BAD;
        List<CSV_Skill> cSV_Skills = GTF_CSV.csv_SkillPage_ADD_EFF.GetTag_Contain( tag );
        for( int i = 0 ; i < total ; i++ )
        {
            CSV_Skill csv = null;
            if( bias_eq_item_eff == null )
            {
                if( cSV_Skills.Count < 1 )
                {
                    Debug.LogError( "추가 이펙트 태그 부족!!! : " + tag + " : " + total );
                    return;
                }
                csv = rd.RandomList( cSV_Skills , true );
            }
            else
            {
                if( bias_eq_item_eff.Count() < 1 )
                {
                    Debug.LogError( "추가 이펙트 태그 부족!!! : " + tag + " : " + total );
                    return;
                }
                csv = bias_eq_item_eff.Random_CSV();
                // 중복 안되게 제외한다.
                bias_eq_item_eff.RemoveObj( csv );
            }
            AddCSV(csv);
        }
    }

    public void Use(string msg )
    {
        foreach( var s in skills ) s.OnUse(msg);
    }
}