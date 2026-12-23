using System.IO;
using UnityEngine;

// 플레이어 사무실
// 대기 인원 , 창고 , 부서 등등
public class PlayerOfficeBase 
{
    // 레벨은 무조건 1 이상부터 시작
    public int LEVEL = 1;

    virtual public void OnSave( BinaryWriter bw ){}

    virtual public void OnLoad( BinaryReader br ){}
    
}
