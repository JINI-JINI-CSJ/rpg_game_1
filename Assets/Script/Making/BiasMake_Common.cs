using System.Collections.Generic;
using System.IO;
using UnityEngine;

//
public class _BIAS_TWO_VAL
{
    public float val_1;
    public float val_2;
    public float Random( Mng_X128SS rd ){return rd.NextFloat( val_1 , val_2 );}
}

// 범용 성향
public class _BIAS_COMMON
{
    public class OBJ_PER_VAL
    {
        public object   obj;
        public float    per;
    }
    public List<OBJ_PER_VAL> objs = new List<OBJ_PER_VAL>();

    public Mng_X128SS rd_init;
    public Mng_X128SS rd_random;

    public _BIAS_COMMON Copy( System.Type type )
    {
        _BIAS_COMMON bias_copy = SJ_CSharpUtil.NewClass_Type( type ) as _BIAS_COMMON;

        bias_copy.rd_init = rd_init;
        bias_copy.rd_random = rd_random;
        bias_copy.objs.AddRange( objs );
        OnCopy(bias_copy);
        return bias_copy;
    }
    virtual public void OnCopy( _BIAS_COMMON bias_copy ){}

    public int Count()
    {
        return objs.Count;
    }

    // 메이킹 무작위 함수 및 최초 세팅
    virtual public void OnInitRandomMaker()
    {
        // 일단 기본으로 세팅해놓자.
        rd_init = GTF_Random.rd_make_common;
        rd_random = GTF_Random.rd_game;
    }


    virtual public void AddObj( object obj , float min_per = 0.01f )
    {
        OBJ_PER_VAL s = new OBJ_PER_VAL();
        s.obj = obj;
        s.per = rd_init.NextFloat( min_per , 1 );
        objs.Add(s);
    }

    virtual public object Random()
    {
        rd_random.Step_Clear();
        foreach( var s in objs )
        {
            rd_random.Step_Add( s.per , s.obj );
        }
        return rd_random.Step_Random();
    }

    // 이미 등록된것 제외
    public void RemoveObj( object obj )
    {
        OBJ_PER_VAL s_val = null;
        foreach( var s in objs )
        {
            if( s.obj == obj )
            {
                s_val = s;
                break;
            }
        }
        if( s_val != null )
        {
            objs.Remove( s_val );
        }
    }

    virtual public void OnSave( BinaryWriter bw ){}
    virtual public void OnLoad( BinaryReader br ){}
    virtual public void OnAfterWork(){}
}


//=================================================================================================
// 직업 메이킹 스킬들
// 직업 대분류 갯수만큼
// 무기 종류 , 마법장착 종류
public class _BIAS_SKILL_MAIN_JOB : _BIAS_COMMON
{
    public void FillInit( JOB_BASE jOB_BASE , int init_num = 3 )
    {
        List<CSV_Skill> cSVs_all = GTF_CSV.GetSkill_JobMake( jOB_BASE );
        List<CSV_Skill> csv_sell = new();

        for( int i = 0 ; i < init_num ; i++ )
        {
            CSV_Skill sk = rd_init.RandomList( cSVs_all , true );
            if( sk != null )csv_sell.Add( sk );
        }
        foreach( var s in csv_sell )
        {
            AddObj( s );
        }
    }

    public CSV_Skill RandomSkill()
    {
        return Random() as CSV_Skill;
    }
}

//=================================================================================================
// 마법 속성들
public class _BIAS_MAGIC_DEFINE : _BIAS_COMMON
{
    public void FillInit( int init_num = 3  )
    {
        List<CSV_MagicPropDefine> cSVs = GTF_CSV.csv_MagicPropDefinePage.CopyData_INT<CSV_MagicPropDefine>();
        List<CSV_MagicPropDefine> csv_sell = new();
        for( int i = 0 ; i < init_num ; i++ )
        {
            CSV_MagicPropDefine sk = rd_init.RandomList( cSVs , true );
            if( sk != null )csv_sell.Add( sk );
        }
        foreach( var s in csv_sell )
        {
            AddObj( s );
        }
    }

    public CSV_MagicPropDefine RandomMagicDefine()
    {
        return Random() as CSV_MagicPropDefine;
    }
}


//=================================================================================================
// 캐릭터 기본 수치들
// 직업 대분류 갯수만큼
public class _BIAS_CHAR_STAT : _BIAS_COMMON
{
    public void FillInit(  JOB_BASE jOB_BASE , int init_num = 3  )
    {
        List<CSV_CharBaseStat> cSVs = GTF_CSV.GetCharStat_JobMake( jOB_BASE );
        List<CSV_CharBaseStat> csv_sell = new();
        for( int i = 0 ; i < init_num ; i++ )
        {
            CSV_CharBaseStat sk = rd_init.RandomList( cSVs , true );
            if( sk != null )csv_sell.Add( sk );
        }
        foreach( var s in csv_sell )
        {
            AddObj( s );
        }
    }

    public CSV_CharBaseStat RandomMagicDefine()
    {
        return Random() as CSV_CharBaseStat;
    }
}

// //=================================================================================================
// // 임무 성향 
// // 타입별로 확률
// public class _BIAS_MISSION_TYPE : _BIAS_COMMON
// {
//     // DefeatEnemy ,
//     // DungeonConquer , 
//     // GetItem ,
//     // GetRumor ,
//     // Affection ,

//     public float per_DefeatEnemy = 1;
//     public float per_DungeonConquer = 1;
//     public float per_GetItem = 1;
//     public float per_GetRumor = 1;
//     public float per_Affection = 1;

//     override public void OnSetRandom_Init()
//     {
//         AddObj( MISSION_TYPE.DefeatEnemyNormal    , per_DefeatEnemy );
//         AddObj( MISSION_TYPE.DungeonConquer , per_DungeonConquer );
//         AddObj( MISSION_TYPE.GetItem        , per_GetItem );
//         AddObj( MISSION_TYPE.GetRumor       , per_GetRumor );
//         AddObj( MISSION_TYPE.Affection      , per_Affection );
//     }

//     public MISSION_TYPE Random_MissionType()
//     {
//         return (MISSION_TYPE)Random();
//     }
// }

//=================================================================================================
// 던전 성향
// - 종족 , 마법 성향
// - 아이템 



//=================================================================================================
// 



// public class BiasMake_Common : _BIAS_COMMON
// {

// }
