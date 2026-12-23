using UnityEngine;


/// <summary>
/// 적군
/// 현재는 종족 uid 를 만들기 위한 
/// </summary>

public class EnemyObj : CharBase
{
    // 종족 아이디
    // 종류별로 만든다.
    // 보스는 무조건 1 개 취급한다.
    public uint UID_ENEMY_KIND;
}
