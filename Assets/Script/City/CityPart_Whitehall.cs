using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 촌장 , 시청 , 영주
/// 역할 
/// - 도시 전용 임무
/// - 유니크 아이템
/// 
/// 
/// 촌락급을 제외하고는 일반적으로 입장 불가
/// 
/// 메뉴
/// - 투자
/// - 의뢰 ( 부가 )
/// - 면담 ( 특수 이벤트 , 가보 하사 등등 )
/// 
/// 
/// 투자
/// - 특수 의뢰 , 도시 규모가 클 수록 높은 의뢰 및 개수 가능성 상승 , 확률
/// - 유니크 아아템 , 유니크 동료 , 확률
/// 
/// </summary>
public class CityPart_Whitehall : CityPartBase
{

    virtual public List<MENU_CMD> OnMenuView() 
    { 
        return null; 
    }

    virtual public void OnMenuSelect( MENU_CMD menu ){}
}
