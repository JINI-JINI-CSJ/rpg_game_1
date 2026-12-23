using UnityEngine;

public class Mission_DefeatEnemyNormal : MissionBase
{
    public uint UID_ENEMY_KIND;

    public int need_count = 1;

    public int cur_count;

    public override void OnEvent(string evt_name, string obj, SJ_DIC<string> _dic)
    {
        if( evt_name == GTF_Define.BATTLE_KO_CHR_ENEMY && state_complete == _MISSION_STATE.Accept )
        {
            cur_count++;
            if( cur_count >= need_count )
            {
                // 임무 완료
                state_complete = _MISSION_STATE.Complete_Work;

                // 알림 띄우기
                // "보스 격파하기 , 임무 수행 완료! 보고 가능"
            }
        }
    }


}
