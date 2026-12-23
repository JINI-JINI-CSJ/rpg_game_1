using System.Collections.Generic;
using System.IO;
using UnityEngine;


// 호감도 별 보상
public class Friendly_Reward
{
    // 호감도
    public int score_friendly;

    // 보상 , 옵션
    public RewardInf rewardInf;

    // 임무 , 옵션
    public MissionBase mission;

    // 받은 상태
    public bool get_state;

    public void Save( BinaryWriter bw )
    {
        bw.Write( score_friendly );
        if( rewardInf != null )
        {
            bw.Write( (byte)1 );
            rewardInf.Save(bw);
        }
        else
        {
            bw.Write( (byte)0 );
        }

        if( mission != null )
        {
            bw.Write( (byte)1 );
            MissionBase.SaveClass( bw , mission );
        }
        else
        {
            bw.Write( (byte)0 );   
        }

        bw.Write(get_state);
    }

    public void Load( BinaryReader br )
    {
        score_friendly = br.ReadInt32();
        byte bt = br.ReadByte();
        if( bt == 1 )
        {
            rewardInf = new();
            rewardInf.Load( br );
        }
        bt = br.ReadByte();
        if( bt == 1 )
        {
            mission = MissionBase.LoadClass( br );
        }

        get_state = br.ReadBoolean();
    }
}

/// <summary>
/// 시설 기본
/// 
/// 투자 
/// - csv 기본 가격은 전체 고정하자. 일단 기본 증가 공식으로 하자.
/// - 추가 숨겨진 요소는 무작위 투자금 도달해야 한다.
/// </summary>
public class CityPartBase : GTF_ClassBase
{
    // 전용 생성 랜덤
    public Mng_X128SS rd_self;

    public City city;

    // 투자금
    public int investmentAmount;

    // 투자 보상 , 세금 등등 고정 csv 는 포함하지 않는다.
    public List<Friendly_Reward> friendly_Rewards = new();

    virtual public void Make( uint random_seed , City _city  )
    {
        rd_self = new Mng_X128SS( random_seed );
        city = _city;
        city.partGroup.AddCityPart( this );
        OnMake();
    }

    public void Invest( int gold )
    {
        int pre_invest = investmentAmount;
        investmentAmount += gold;
        OnInvest( pre_invest , gold );
    }

    // 인자1 : 이전 총 투자금
    // 인자2 : 현재 투자금
    virtual public void OnInvest( int pre_invest , int cur_gold ){}

    // 현재 투자금 레벨
    public int GetCurInvestLevel()
    {
        float arg = GTF_CSV.csv_Config.cityPart_InvestArg;
        int start_gold = GTF_CSV.csv_Config.cityPart_InvestFirstGold;
         
        return GTF_CSV.PowArgLevel( arg , start_gold , investmentAmount );
    }


    // 최초 만들기
    virtual public void OnMake(){}

    // 턴 진행 , 가능하면 간단한 로직만 하자. 또는 OnEnterCurPart 에서 하는게 좋다.
    virtual public void OnTurnWork(){}

    // 도시 입장
    virtual public void OnEnterCity(){}

    // 시설 입장
    virtual public void OnEnterCurPart(){}

    virtual public void OnAfterWork(){}

    static public void SaveList( BinaryWriter bw , List<CityPartBase> cityParts )
    {
        bw.Write( cityParts.Count );
        foreach( var s in cityParts )
        {
            System.Type type = s.GetType();
            if( type == typeof(CityPart_ManpowerPlacementAgency) )  bw.Write( (byte)1 );
            else if( type == typeof(CityPart_RequestOffice) )       bw.Write( (byte)2 );
            else if( type == typeof(CityPart_Shop) )                bw.Write( (byte)3 );
            else if( type == typeof(CityPart_Tavern) )              bw.Write( (byte)4 );
            else if( type == typeof(CityPart_Whitehall) )           bw.Write( (byte)5 );
            else if( type == typeof(Gatherings_ArtificialDungeon) ) bw.Write( (byte)6 );
            else if( type == typeof(Gatherings_AuctionHouse) )      bw.Write( (byte)7 );
            else if( type == typeof(Gatherings_BattleTournament) )  bw.Write( (byte)8 );
            else if( type == typeof(Gatherings_BlackMarket) )       bw.Write( (byte)9 );
            else if( type == typeof(Gatherings_DissTrap) )          bw.Write( (byte)10 );
            else if( type == typeof(Gatherings_FoodEvent) )         bw.Write( (byte)11 );
            else if( type == typeof(Gatherings_LotteryTicket) )     bw.Write( (byte)12 );
            else if( type == typeof(Gatherings_MagicEvent) )        bw.Write( (byte)13 );
            else if( type == typeof(Gatherings_Olympics) )          bw.Write( (byte)14 );
            else if( type == typeof(Gatherings_PrettyContest) )     bw.Write( (byte)15 );
            else if( type == typeof(Gatherings_SelectDoor) )        bw.Write( (byte)16 );
            else if( type == typeof(Gatherings_WarBattle) )         bw.Write( (byte)17 );
            s.OnSave( bw );
        }
    }

    static public List<CityPartBase> LoadList( BinaryReader br )
    {
        List<CityPartBase> cityParts = new();
        int c = br.ReadInt32();
        for( int i = 0 ; i < c ; i++ )
        {
            CityPartBase cityPart = null;
            byte bt = br.ReadByte();
            switch( bt )
            {
                case 1:cityPart = new CityPart_ManpowerPlacementAgency();break;
                case 2:cityPart = new CityPart_RequestOffice();break;
                case 3:cityPart = new CityPart_Shop();break;
                case 4:cityPart = new CityPart_Tavern();break;
                case 5:cityPart = new CityPart_Whitehall();break;
                case 6:cityPart = new Gatherings_ArtificialDungeon();break;
                case 7:cityPart = new Gatherings_AuctionHouse();break;
                case 8:cityPart = new Gatherings_BattleTournament();break;
                case 9:cityPart = new Gatherings_BlackMarket();break;
                case 10:cityPart = new Gatherings_DissTrap();break;
                case 11:cityPart = new Gatherings_FoodEvent();break;
                case 12:cityPart = new Gatherings_LotteryTicket();break;
                case 13:cityPart = new Gatherings_MagicEvent();break;
                case 14:cityPart = new Gatherings_Olympics();break;
                case 15:cityPart = new Gatherings_PrettyContest();break;
                case 16:cityPart = new Gatherings_SelectDoor();break;
                case 17:cityPart = new Gatherings_WarBattle();break;
                default:
                    {
                        Debug.LogError( "List<CityPartBase> LoadList : " + bt );
                    }
                    return null;
            }
            cityPart.OnLoad(br);
            cityParts.Add(cityPart);
        }
        return cityParts;
    }
}
