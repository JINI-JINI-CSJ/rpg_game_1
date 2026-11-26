using System.IO;
using UnityEngine;

/// <summary>
/// 소문 베이스
/// </summary>

public class RumorBase
{
    public uint ID;

    // 진실 여부 , 현재는 획득 후 바로 확인 및 삭제
    public bool truth;

    // 연관된 임무
    public MissionBase mission;


    // 현재 상황 , 입수 여부
    public bool cur_Have;

    public string GetName()
    {
        return "";
    }

    public string GetDesc()
    {
        return "";
    }

    static public void Save( BinaryWriter bw , RumorBase rumor )
    {
        
    }

    static public RumorBase Load( BinaryReader br )
    {
        return new();
    }
}
