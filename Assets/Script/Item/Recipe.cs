using System.Collections.Generic;
using UnityEngine;

public enum RecipeITEMEff_TYPE
{
    None ,
    Defense_Recipe ,    // 회복 계열 , 버프 등도 가능
    Offense_Recipe ,    // 공격 계열 , 디버프도 가능

    // 기타 좀 더 확장하거나 세부 가능
}


// 모든 레시피 관리
public class RecipeGroupMng
{
    public const int MATTER_GRADE_TO_RECIPE_GRADE = 2;

    // 레시피 재료 태그 , 레시피
    // 주인공의 레시피는 주인공 클래스에 있다.
    static public Dictionary<string , Item_Recipe> dic_Recipe = new();

    // 등급별로 분류
    static public Dictionary<int , List<Item_Recipe>> dic_grade_Recipe = new();

    // RecipeITEMEff_TYPE 으로 분류 
    static public Dictionary<RecipeITEMEff_TYPE , List<Item_Recipe>> dic_RecipeITEMEff_TYPE = new();

    // 위 복사본 , 메이킹때 분배용이다.
    static public Dictionary<RecipeITEMEff_TYPE , List<Item_Recipe>> dic_RecipeITEMEff_TYPE_Pop = new();


    // 모든 레시피 만들기
    // 현재 수집아이템 희소등급 기준으로 만들기
    // 규칙 1:
    // 제일 낮은 등급부터 시작 
    // 희소등급당 n 단계 : 예) 현재 4단계 희소등급 , 2단계씩 , 총 8단 레시피 등급
    // 기준 조합법 
    // 1. 종류정하기 : 일단 2개씩만 하자. 희소등급이랑 레시피 등급이랑 같은경우 같은 희소등급 재료 2개 , 중간이라면 양쪽 1개씩 가져오기
    // 2. 개수 정하기 : 1 ~ n개 
    // 3. 점수 계산 : 각 재료의 희소 등급 * 재료 갯수 

    // 위의 규칙대로 음식 , 전투 소모 아이템 만들기
    // 효과는 Item_MaterMixture 에서 만든다.
    static public void Make()
    {
        // 음식 , 소모 아이템 2파트 만든다.
        MakePart( RecipeITEMEff_TYPE.Defense_Recipe );
        MakePart( RecipeITEMEff_TYPE.Offense_Recipe );
    }

    // 0   1   2   3
    // 0 1 2 3 4 5 6 
    // 마지막은 제외
    static public int Total_RecipeGrade()
    {
        return GTF_CSV.csv_Config.making_item_collect_per.Count * MATTER_GRADE_TO_RECIPE_GRADE - 1;
    }

    static public void MakePart( RecipeITEMEff_TYPE recipeITEM )
    {
        Dictionary<int,List<CSV_Item>> dic_matter = null;

        if( recipeITEM == RecipeITEMEff_TYPE.Defense_Recipe )
        {
            dic_matter = Make_ItemUnique.G.dic_grade_Items_MATTER_COOKING;
        }
        else
        {
            dic_matter = Make_ItemUnique.G.dic_grade_Items_MATTER_DISPENSE;
        }

        // 총 레시피 등급 계산
        // 일단 고정으로 희소등급당 2개 , 일단 고정
        // 현재 재료 희소 등급 4개다.         
        int total_RecipeGrade = Total_RecipeGrade();

        // 정등급이면 동등급 재료 , 반 등급이면 양쪽 
        // 0   1   2   3
        // 0 1 2 3 4 5 6 
        // 마지막 등급은 1개 빼기 , 반등급 위가 없게.
        for( int i = 0 ; i < total_RecipeGrade  ; i++ )
        {
            Item_Recipe.MatterMixture materMixture = new();

            int cur_grade_matter = i / MATTER_GRADE_TO_RECIPE_GRADE;
            int next_grade_matter = cur_grade_matter+1;

            // 일단 지정개수만큼 시도하기
            // 중복되면 그냥 실패로 진행
            for( int j = 0 ;  j < GTF_CSV.csv_Config.making_recipe_grade_num ; i++ )
            {
                // 재료 등급 인덱스 0 ~ n (현재는 3)
                // 레시피 등급으로 나눠봐서 나머지 값 생기면 반등급
                if( (i % MATTER_GRADE_TO_RECIPE_GRADE) > 0 )
                {
                    // 윗 반등급
                    // 현등급 1 , 윗등급 1
                    CSV_Item csv_1 = GTF_Random.rd_make_common.RandomList( dic_matter[cur_grade_matter] );
                    CSV_Item csv_2 = GTF_Random.rd_make_common.RandomList( dic_matter[next_grade_matter] );

                    materMixture.AddCSV_RandomNum( GTF_Random.rd_make_common , csv_1 , GTF_CSV.csv_Config.making_recipe_matter_max );
                    materMixture.AddCSV_RandomNum( GTF_Random.rd_make_common , csv_2 , GTF_CSV.csv_Config.making_recipe_matter_max );
                }
                else
                {
                    // 현 등급 2
                    CSV_Item csv_1 = GTF_Random.rd_make_common.RandomList( dic_matter[cur_grade_matter] );
                    CSV_Item csv_2 = GTF_Random.rd_make_common.RandomList( dic_matter[cur_grade_matter] );

                    if( csv_1.ID_int == csv_2.ID_int ) continue; // 그냥 넘기기

                    materMixture.AddCSV_RandomNum( GTF_Random.rd_make_common , csv_1 , GTF_CSV.csv_Config.making_recipe_matter_max );
                    materMixture.AddCSV_RandomNum( GTF_Random.rd_make_common , csv_2 , GTF_CSV.csv_Config.making_recipe_matter_max );
                }                

                if( dic_Recipe.ContainsKey( materMixture.MakeTagEq() ) )
                {
                    continue;
                }

                Item_Recipe recipe = new();
                recipe.MakeItem( GTF_Random.rd_make_common , i , MakingMain.Make_UID( typeof(Item_Recipe) ) , materMixture , recipeITEM );

                // 유니크 태그로 정리
                dic_Recipe[materMixture.MakeTagEq()] = recipe;

                // 등급별로 정리
                List<Item_Recipe> grade_recipes = null;
                if( dic_grade_Recipe.TryGetValue( i , out grade_recipes ) == false )
                {
                    grade_recipes = new();
                    dic_grade_Recipe[i] = grade_recipes;
                }
                grade_recipes.Add( recipe );

                // 타입별로 정리
                List<Item_Recipe> type_recipes = null;
                if( dic_RecipeITEMEff_TYPE.TryGetValue( recipeITEM , out type_recipes ) == false )
                {
                    type_recipes = new();
                    dic_RecipeITEMEff_TYPE[recipeITEM] = type_recipes;
                }
                type_recipes.Add( recipe );

                // 위 복사본
                foreach( var s in dic_RecipeITEMEff_TYPE )
                {
                    type_recipes = new();
                    type_recipes.AddRange( s.Value );
                    dic_RecipeITEMEff_TYPE_Pop[ s.Key ] = type_recipes;
                }
            }
        }
    }

}