using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// 사무실 그룹
/// 그냥 간단하게 여기에 사무실 부서들을 나열등
/// </summary>

public class OfficeGroup
{
    public Dictionary<System.Type , PlayerOfficeBase> dic = new();

    public void Add( PlayerOfficeBase part )
    {
        dic[ part.GetType() ] = part;
    }

    public PlayerOfficeBase Get( System.Type type )
    {
        PlayerOfficeBase partBase = null;
        dic.TryGetValue( type , out partBase );
        return partBase;
    }

    public void Save( BinaryWriter bw )
    {
        List<PlayerOfficeBase> partBases = new( dic.Values );
        SaveList(bw , partBases );
    }

    public void Load( BinaryReader br )
    {
        List<PlayerOfficeBase> partBases = LoadList( br );
        foreach( var s in partBases )Add(s);
    }


    static public void SaveList( BinaryWriter bw , List<PlayerOfficeBase> parts )
    {
        bw.Write( parts.Count );
        foreach( var part in parts )
        {            
            SaveClass( bw , part );
        }
    }

    static public void SaveClass( BinaryWriter bw , PlayerOfficeBase part )
    {
        System.Type type = part.GetType();
        if( type        == typeof(CityPart_INN) )                       bw.Write( (byte)1 );
        // else if( type   == typeof(CityPart_ManpowerPlacementAgency))    bw.Write( (byte)2 );
        // else if( type   == typeof(CityPart_RequestOffice) )             bw.Write( (byte)3 );
        // else if( type   == typeof(CityPart_Restaurant) )                bw.Write( (byte)4 );
        // else if( type   == typeof(CityPart_Shop) )                      bw.Write( (byte)5 );
        // else if( type   == typeof(CityPart_Tavern) )                    bw.Write( (byte)6 );
        // else if( type   == typeof(CityPart_TradingPost) )               bw.Write( (byte)7 );
        // else if( type   == typeof(CityPart_Whitehall) )                 bw.Write( (byte)8 );

        // else if( type   == typeof(Gatherings_ArtificialDungeon) )       bw.Write( (byte)9 );
        // else if( type   == typeof(Gatherings_AuctionHouse) )            bw.Write( (byte)10 );
        // else if( type   == typeof(Gatherings_BattleTournament) )        bw.Write( (byte)11 );
        // else if( type   == typeof(Gatherings_BlackMarket) )             bw.Write( (byte)12 );
        // else if( type   == typeof(Gatherings_DissTrap) )                bw.Write( (byte)13 );
        // else if( type   == typeof(Gatherings_FoodEvent) )               bw.Write( (byte)14 );
        // else if( type   == typeof(Gatherings_LotteryTicket) )           bw.Write( (byte)15 );
        // else if( type   == typeof(Gatherings_MagicEvent) )              bw.Write( (byte)16 );
        // else if( type   == typeof(Gatherings_Olympics) )                bw.Write( (byte)17 );
        // else if( type   == typeof(Gatherings_PrettyContest) )           bw.Write( (byte)18 );
        // else if( type   == typeof(Gatherings_SelectDoor) )              bw.Write( (byte)19 );
        // else if( type   == typeof(Gatherings_WarBattle) )               bw.Write( (byte)20 );
        part.OnSave(bw); 
    }

    static public List<PlayerOfficeBase> LoadList( BinaryReader br )
    {
        List<PlayerOfficeBase> parts = new();
        int c = br.ReadInt32();
        for( int i=0; i < c ; i++ )
        {
            PlayerOfficeBase mission = LoadClass(br);
            parts.Add(mission);
        }
        return parts;
    }
    static public PlayerOfficeBase LoadClass( BinaryReader br )
    {
        PlayerOfficeBase part = null;
        byte bt_type = br.ReadByte();
        switch( bt_type )
        {
            // case 1: part = new CityPart_INN();break;
            // case 2: part = new CityPart_ManpowerPlacementAgency();break;
            // case 3: part = new CityPart_RequestOffice();break;
            // case 4: part = new CityPart_Restaurant();break;
            // case 5: part = new CityPart_Shop();break;
            // case 6: part = new CityPart_Tavern();break;
            // case 7: part = new CityPart_TradingPost();break;
            // case 8: part = new CityPart_Whitehall();break;

            // case 9: part = new Gatherings_ArtificialDungeon();break;
            // case 10: part = new Gatherings_AuctionHouse();break;
            // case 11: part = new Gatherings_BattleTournament();break;
            // case 12: part = new Gatherings_BlackMarket();break;
            // case 13: part = new Gatherings_DissTrap();break;
            // case 14: part = new Gatherings_FoodEvent();break;
            // case 15: part = new Gatherings_LotteryTicket();break;
            // case 16: part = new Gatherings_MagicEvent();break;
            // case 17: part = new Gatherings_Olympics();break;
            // case 18: part = new Gatherings_PrettyContest();break;
            // case 19: part = new Gatherings_SelectDoor();break;
            // case 20: part = new Gatherings_WarBattle();break;

        }
        if( part == null )
        {
            Debug.LogError( " part == null : " + bt_type );
            return null;
        }
        part.OnLoad( br );    
        return part;
    }

}
