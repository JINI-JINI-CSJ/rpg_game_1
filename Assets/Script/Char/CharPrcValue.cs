using System.IO;
using Unity.VisualScripting;
using UnityEngine;

// 보너스 수치 , 클래스 따로 관리
public class CharValue_Bonus
{
    public int bonus_val;
    public int[] bonus_val_div = new int[ (int)CHAR_STAT.MAX ];    

    public void RandomStatBonus( Mng_X128SS rd , int score )
    {
        bonus_val += score;

        rd.Clear_RandomDivision();
        rd.Add_RandomDivision( CHAR_STAT.HP );
        rd.Add_RandomDivision( CHAR_STAT.MP );
        rd.Add_RandomDivision( CHAR_STAT.ACTION_SPEED );
        rd.Add_RandomDivision( CHAR_STAT.ATK_P );
        rd.Add_RandomDivision( CHAR_STAT.DEF_P );
        rd.Add_RandomDivision( CHAR_STAT.HIT_RATE_P );
        rd.Add_RandomDivision( CHAR_STAT.EVASION_RATE_P );
        rd.Add_RandomDivision( CHAR_STAT.ATK_M );
        rd.Add_RandomDivision( CHAR_STAT.DEF_M );
        rd.Random_RandomDivision( score );

        foreach( var s in rd.lt_RandomDivision )
        {
            CHAR_STAT stat = (CHAR_STAT)s.Item1;
            int add_lv = s.Item2;
            bonus_val_div[ (int)stat ] += add_lv;
        }
    }

    public int GetScoreStat( CHAR_STAT stat )
    {
        return bonus_val_div[(int)stat];
    }

    public void Save( BinaryWriter bw )
    {
        bw.Write( bonus_val );
        foreach( var s in bonus_val_div ) bw.Write( s ) ;
    } 

    public void Load( BinaryReader br )
    {
        bonus_val = br.ReadInt32();
        for( int i = 0 ; i < (int)CHAR_STAT.MAX ; i++ )
        {
            bonus_val_div[i] = br.ReadInt32();
        }
    }
}

// 캐릭터 수치
public class CharPrcValue : SJ_PrcValueMng
{
    // HP	
    public int HP               { get { return Value_Int((int)CHAR_STAT.HP); } }
    // MP
    public int MP               { get { return Value_Int((int)CHAR_STAT.MP); } }
    // 행동속도	
    public int ACTION_SPEED     { get { return Value_Int((int)CHAR_STAT.ACTION_SPEED); } }
    // 물공	
    public int ATK_P            { get { return Value_Int((int)CHAR_STAT.ATK_P); } }
    // 물방	
    public int DEF_P            { get { return Value_Int((int)CHAR_STAT.DEF_P); } }
    //물공명중	
    public int HIT_RATE_P       { get { return Value_Int((int)CHAR_STAT.HIT_RATE_P); } }
    // 물공회피	
    public int EVASION_RATE_P   { get { return Value_Int((int)CHAR_STAT.EVASION_RATE_P); } }
    // 마공	
    public int ATK_M            { get { return Value_Int((int)CHAR_STAT.ATK_M); } }
    // 마방
    public int DEF_M            { get { return Value_Int((int)CHAR_STAT.DEF_M); } }

    public CharValue_Bonus charValue_Bonus = new();

    public CharPrcValue()
    {

    }

    public void ReadCSV( SJ_CSV_BaseObj csv )
    {
        SetValue( (int)CHAR_STAT.HP             , csv.Next_Float() );
        SetValue( (int)CHAR_STAT.MP             , csv.Next_Float() );
        SetValue( (int)CHAR_STAT.ACTION_SPEED   , csv.Next_Float() );
        SetValue( (int)CHAR_STAT.ATK_P          , csv.Next_Float() );
        SetValue( (int)CHAR_STAT.DEF_P          , csv.Next_Float() );
        SetValue( (int)CHAR_STAT.HIT_RATE_P     , csv.Next_Float() );
        SetValue( (int)CHAR_STAT.EVASION_RATE_P , csv.Next_Float() );
        SetValue( (int)CHAR_STAT.ATK_M          , csv.Next_Float() );
        SetValue( (int)CHAR_STAT.DEF_M          , csv.Next_Float() );
    }

    // 다른 CharPrcValue 기준으로 레벨링
    public void CalcLevel_BySrc( CharPrcValue src , int lv )
    {
        SetValue( (int)CHAR_STAT.HP             , GTF_CSV.PrcValue_LEVEL( src.HP , lv ) );
        SetValue( (int)CHAR_STAT.MP             , GTF_CSV.PrcValue_LEVEL( src.MP , lv ) );
        SetValue( (int)CHAR_STAT.ACTION_SPEED   , GTF_CSV.PrcValue_LEVEL( src.ACTION_SPEED , lv ) );
        SetValue( (int)CHAR_STAT.ATK_P          , GTF_CSV.PrcValue_LEVEL( src.ATK_P , lv ) );
        SetValue( (int)CHAR_STAT.DEF_P          , GTF_CSV.PrcValue_LEVEL( src.DEF_P , lv ) );
        SetValue( (int)CHAR_STAT.HIT_RATE_P     , GTF_CSV.PrcValue_LEVEL( src.HIT_RATE_P , lv ) );
        SetValue( (int)CHAR_STAT.EVASION_RATE_P , GTF_CSV.PrcValue_LEVEL( src.EVASION_RATE_P , lv ) );
        SetValue( (int)CHAR_STAT.ATK_M          , GTF_CSV.PrcValue_LEVEL( src.ATK_M , lv ) );
        SetValue( (int)CHAR_STAT.ATK_M          , GTF_CSV.PrcValue_LEVEL( src.ATK_M , lv ) );
    }

    // 보너스 점수로 원본 수치를 바꾼다.
    // ChrValue_ScoreFix 대체
    public void RandomStatBonus( Mng_X128SS rd , int score )
    {
        charValue_Bonus.RandomStatBonus( rd , score );
        UpdateBonus();
    }

    public void UpdateBonus()
    {
        float add_fix = GTF_CSV.csv_Config.makeChar_statFix;
        for( int i = 0 ; i < (int)CHAR_STAT.MAX ; i++ )
        {
            ReCalc_FIX_OBJ_RefID( i , charValue_Bonus.GetScoreStat( (CHAR_STAT)i ) , 0 , charValue_Bonus.GetScoreStat( (CHAR_STAT)i ) * add_fix );
        }
    }

    public void Save( BinaryWriter bw )
    {
        charValue_Bonus.Save(bw);
    }

    public void Load( BinaryReader br )
    {
        charValue_Bonus.Load(br);
    }

}
