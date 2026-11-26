using System.IO;
using UnityEngine;

// 게임 월드 메이킹 , 유저 선택  난이도 및 월드 크기 등등 

// 파일은 유저 상태 세이브...

public class GTF_MakeSetting 
{
    // 게임 모드
    // 0 : 정식
    // 1 : 고정 시드 
    static public int gameMode;

    // 전체 기본 시드
    // 
    static public uint seed = 4543654;

    // 난이도 단계 0~5 정도
    static public int difficult;

    // 월드 규모 단계 , 월드맵 크기 및 총 도시 개수 
    static public int world_size;

    // 국가 개수
    static public int NumNations = 6;

    static public void Save( BinaryWriter bw )
    {
        
    }

    static public void Load( BinaryReader br )
    {
        
    }
}
