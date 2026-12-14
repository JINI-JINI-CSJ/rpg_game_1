using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// 인력 대기소
/// 파티중인 인원은 제외
/// </summary>
public class PlayerOffice_ManpowerAgency : PlayerOfficeBase
{
    public HashSet<CharBase> charBases = new();

    public int TotalAble()
    {
        CSV_OfficeDepartment csv = GTF_CSV.csv_OfficeDepartmentPage.Find_ClassTag( "PlayerOffice_ManpowerAgency" , "MAN_NUM" );
        return csv.GetLevelArg( LEVEL );
    }

    public bool Check_FULL()
    {
        if( TotalAble() <= charBases.Count )  return true;
        return false;
    }

    public bool AddChar( CharBase chr )
    {
        if( Check_FULL() ) return false;
        charBases.Add(chr);
        return true;
    }

    public void RemoveChar( CharBase chr )
    {
        if( charBases.Contains( chr ) )
        {
            charBases.Remove(chr);
        }
    }
}
