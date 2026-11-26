using System.Collections.Generic;
using UnityEngine;


//=================================================================================================
// 전사 , 마법사 , 지원가
// 직업 태그를 다시 분류

// 직업 태그 분류
// 전사 : 일반 , 방어형 , 공격형 등등
// 마법사 : 공격형 , 힐 , 버프 , 디버프 등등
// 지원가 : 탐색 , 생존 , 지식 , 생산 등등 

// 1. 각 도시마다 경향
// 2. 처음 생성시 유니크 캐릭터

public class _BIAS_JOB : _BIAS_COMMON
{
    // 2 단계로 진행
    // 1 . 대 분류      (현 클래스)
    // 2 . 태그 분류    (맴버 클래스)

    public _BIAS_COMMON bias_tagFIGHTER = new();
    public _BIAS_COMMON bias_tagWIZARD = new();
    public _BIAS_COMMON bias_tagSUPPORTER = new();

    override public void OnSetRandom_Init()
    {
        bias_tagFIGHTER.SetRandom_Init( rd_init , rd_random ); 
        bias_tagWIZARD.SetRandom_Init( rd_init , rd_random ); 
        bias_tagSUPPORTER.SetRandom_Init( rd_init , rd_random ); 

        // 대분류
        AddObj( JOB_BASE.FIGHTER );
        AddObj( JOB_BASE.WIZARD );
        AddObj( JOB_BASE.SUPPORTER );

        // 태그
        for( int i = 1 ; i < (int)JOB_BASE.MAX; i++ )
        {
            string tag = ((JOB_BASE)i).ToString();
            List<string> lt_csv = GTF_CSV.csv_TagDefinePage.GetTagPart_Str(tag);

            _BIAS_COMMON bias_tag = null;
            switch( i )
            {
                case 1: bias_tag = bias_tagFIGHTER;break;
                case 2: bias_tag = bias_tagWIZARD;break;
                case 3: bias_tag = bias_tagSUPPORTER;break;
            }
            foreach( var s in lt_csv )
            {
                bias_tag.AddObj( s );
            }
        }
    }

    public string RandomTAG()
    {
        JOB_BASE job = (JOB_BASE)Random();
        _BIAS_COMMON bias_tag = null;
        switch( job)
        {
            case JOB_BASE.FIGHTER:      bias_tag = bias_tagFIGHTER;break;
            case JOB_BASE.WIZARD:       bias_tag = bias_tagWIZARD;break;
            case JOB_BASE.SUPPORTER:    bias_tag = bias_tagSUPPORTER;break;
        }
        return bias_tag.Random() as string;
    }
}


// 정해진 태그나 직업등으로 메이킹
// ==일반==
//  - 기본 수치에서 낮은 추가 점수
//  - 등급에 해당하는 기본 스킬 
// 
// ==유니크==
//  - 기본 수치에서 높은 추가 점수
//  - 점수 높은 메이킹 스킬을 여러개 붙이기
public class Making_Char
{
    public _BIAS_JOB bias_job;

    public void BiasInit( Mng_X128SS rd_make ,Mng_X128SS rd_inGame = null )
    {
        bias_job = new();
        bias_job.SetRandom_Init( rd_make , rd_inGame );
    }

    // CSV_CharUniqueMake 에 의한 메이킹
    // 수치 보너스 , 일반 스킬 , 궁 스킬
    // 동급 대비 캐릭터 평가 : 수치 점수 + 추가 스킬 + 궁 개수 
    // 희소 등급처럼 일반 4 단계 + 전설 신화 재야

    // 클래스등급(레벨)은 여기서 하지 않는다.

    // 각 항목별 태그 존재 가능, 태그가 없다면 완전 랜덤
    static public CharBase Making( Mng_X128SS rd , string tag_chr , int bonus_val , 
                                    string tag_skill_nor , int num_skill_nor_tag ,
                                    string tag_skill_ul , int num_skill_ul )
    {
        CharBase charBase = null;
        
        if( string.IsNullOrEmpty(tag_chr) == false )
        {
            // 캐릭터 csv 에서 관련 태그 항목을 가져오기
            CSV_CharBaseStat csv = GTF_CSV.csv_Char_ALL.GetTag_Contain_Random( rd , tag_chr );
            charBase = CharBase.InstCharBase_CSV( csv , 1 , _ARMY_FORCE.Player );
        }
        else
        {
            // 없으면 완전 랜덤 캐릭터 
            // 일단 없는 경우는 없게..
            // 기본 csv 는 무조건 있게 하자.

            Debug.LogError( "에러!! 기본 캐릭터 csv 없음 : " + tag_chr );
            return null;
        }

        // 스탯 보너스
        charBase.charPrcValue.RandomStatBonus( rd , bonus_val , GTF_CSV.csv_Config.makeChar_statFix );

        // 스킬 태그가 없으면 캐릭터 태그를 넣는다.
        if( string.IsNullOrEmpty(tag_skill_nor) )tag_skill_nor = tag_chr;
        if( string.IsNullOrEmpty(tag_skill_ul) )tag_skill_ul = tag_chr;



        // 일단 스킬 추가 점수는 나중에 고려
        // 수치값이나 스킬 갯수로만 캐릭터를 하자.
        // 스킬 점수는 따로 랜덤 스킬북 같은것만 하는걸로..

        for( int i = 0 ; i < num_skill_nor_tag ; i++ )
        {
            SkillBase skill = Making_Skill.Making( rd , tag_skill_nor , 0, "" , 0 , 0 , false );
            charBase.AddSkill_ADD( skill );
        }

        for( int i = 0 ; i < num_skill_ul ; i++ )
        {
            SkillBase skill = Making_Skill.Making( rd , tag_skill_ul , 0, "" , 0 , 0 , true );
            charBase.AddSkill_ADD( skill );
        }
        return charBase;
    }


}
