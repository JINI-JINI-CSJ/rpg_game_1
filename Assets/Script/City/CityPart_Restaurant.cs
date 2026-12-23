using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 음식점 
/// 
/// 메뉴 
/// - 식사 , 일반 식사 , 특수 식사 (특수 레시피 등등)
/// - 투자
/// 
/// 투자
/// - 가격 할인 
/// - 레시피 음식 등장 
/// - 특수 음식 레시피 입수 , 확률
/// 
/// 
/// 기성품 식사 : csv 에 정의된 기본 아이템 , 고정개수? , 도시 규모? , 일단 도시 규모로 가져오자
/// 특수 식사 : 레시피 음식 메뉴 
/// 
/// 
/// 
/// </summary>
/// 
public class CityPart_Restaurant : CityPartBase
{
    // 레시피
    public Item_Recipe item_Recipe;

    public List<ItemBase> item_Common_Cook = new();

    public override void OnMake()
    {
        // 일정 확률 이상이면 레시피 등록
        if( GTF_Random.rd_make_common.RandomFloat_Per( GTF_CSV.csv_Config.making_recipe_cook_have_per ) )
        {
            // 일단 한개
            List<Item_Recipe> lt = RecipeGroupMng.dic_RecipeITEMEff_TYPE_Pop[ RecipeITEMEff_TYPE.Defense_Recipe ];
            if( lt.Count < 1 )
            {
                Debug.LogError( "레시피 Defense_Recipe : 더 없다!!!"  );
                return;
            }
            item_Recipe = GTF_Random.rd_make_common.RandomList( lt , true );
        }

        // 그 외에는 등급별로 무작위로..
        // 1등급에서 1개 ~ n 등급에서 n개
        item_Common_Cook.Clear();
        for( int i = 0 ; i < city.CityGradeMake() ; i++ )
        {
            // 각 등급별로 기성품 csv 한개씩
            // COMMON_COOK_1 = 1 클래스 아이템
            int grade = (i+1);
            string tag = "COMMON_COOK_" + grade; 
            CSV_Item csv = GTF_CSV.csv_ItemPage_Consume.GetItemTypeList_TagGrade_One( GTF_Random.rd_make_common , _ITEM_TYPE.Consume , tag , grade );

            ItemBase item_cook = ItemBase.InstItemBase( csv );
            item_Common_Cook.Add( item_cook );
        }
    }

    override public void OnInvest( int pre_invest , int cur_gold )
    {
        if( item_Recipe == null ) return;

        // 보이기 투자 
        int price_show = PriceRecipe_Show();
        if( pre_invest < price_show && price_show <= investmentAmount )
        {
            // "새로운 음식 메뉴가 추가되었습니다."
            // 알림만 보이면 된다. 실제 메뉴 생성에서 하면 된다.
            SJ_UIDefaultShortMsg.SetMsg_LANG( "CityPart_Restaurant" , "ADD_NewCookMenu" );
        }

        // 새로운 음식 레시피를 획득했습니다.
        int price_get = PriceRecipe_Get();
        if( pre_invest < price_get && price_get <= investmentAmount )
        {
            SJ_UIDefaultShortMsg.SetMsg_LANG( "CityPart_Restaurant" , "ADD_NewCookRecipe" );

            // 레시피 전용 인벤토리 , 플레이어 기본 인벤토리
            Player.inventory.AddNew( item_Recipe );
        }
    }

    int PriceRecipe_Show()
    {
        if( item_Recipe == null ) return 0;
        return item_Recipe.materMixture.TotalPrice() * GTF_CSV.csv_Config.making_recipe_cook_show_price_ratio;
    }

    // int PriceRecipe_Buy()
    // {
    //     if( item_Recipe == null ) return 0;
    //     return item_Recipe.materMixture.TotalPrice() * GTF_CSV.csv_Config.making_recipe_cook_buy_price_ratio;
    // }

    int PriceRecipe_Get()
    {
        if( item_Recipe == null ) return 0;
        return item_Recipe.materMixture.TotalPrice() * GTF_CSV.csv_Config.making_recipe_cook_get_price_ratio;
    }

    public override void OnMenuInit(List<MENU_CMD> cMDs)
    {
        // 식사 메뉴 목록 
        int i = 0;
        foreach( var s in item_Common_Cook )
        {
            MENU_CMD m = new( s.GetName() + " " + s.price + "G" , i++ , "COOK" , s );
        }
        if( item_Recipe != null )
        {
            ItemBase item_cook = item_Recipe.MakeItemByRecipe();
            MENU_CMD m = new( item_cook.GetName()  + " " + item_cook.price + "G", i++ , "COOK" , item_cook );
        }
    }

    public override void OnMenuSelect(MENU_CMD menu)
    {
        if( menu.tag == "COOK" )
        {
            ItemBase item_cook = menu.obj as ItemBase; 
            if( Player.UseGold( item_cook.price , true ) == false )
            {
                SJ_UIDefaultShortMsg.SetMsg_LANG( "BASE" , "INSUFFICIENT_GOLD" ); 
                return;
            }
            string msg = "";
            item_cook.Use(msg);
            // 효과 내용 
            // 공격력 증가 , 방어력 증가 등등
            SJ_UIDefaultShortMsg.SetMsg( msg );
            Player.UseGold( item_cook.price );
        }
    }

}
