using System.IO;
using UnityEngine;

// 시설 정의
public enum CityPart_TYPE
{
    None = 0 ,
    // 일반 시설
    CityPart_Whitehall , 
    CityPart_Tavern ,
    CityPart_Shop , 
    CityPart_RequestOffice ,
    CityPart_ManpowerPlacementAgency , 

    // 행사 모임 이벤트 시설
    Gatherings_ArtificialDungeon ,
    Gatherings_AuctionHouse , 
    Gatherings_BattleTournament ,
    Gatherings_BlackMarket , 
    Gatherings_DissTrap , 
    Gatherings_FoodEvent ,
    Gatherings_LotteryTicket , 
    Gatherings_MagicEvent , 
    Gatherings_Olympics , 
    Gatherings_PrettyContest , 
    Gatherings_SelectDoor , 
    Gatherings_WarBattle ,
}

// 호감도 별 보상
public class Friendly_Reward
{
    // 호감도
    public int val_friendly;

    // 보상
    public RewardInf rewardInf = new();

    // 받은 상태
    public bool get_state;

    public void Save( BinaryWriter bw )
    {
        
    }

    public void Load( BinaryReader br )
    {
        
    }
}

public class CityPartBase
{
    public City city;

    virtual public CityPart_TYPE GetCityPart_TYPE(){ return CityPart_TYPE.None; }
    virtual public void OnSave( BinaryWriter bw ){}
    virtual public void OnLoad( BinaryReader br ){}
    virtual public void OnAfterWork(){}
}
