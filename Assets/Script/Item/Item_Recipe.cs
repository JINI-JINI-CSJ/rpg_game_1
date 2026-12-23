using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 레시피 전용 클래스
/// 아이템 취급하기 위한 클래스
/// </summary>

public class Item_Recipe : ItemBase
{

    // 재료 클래스   
    public class MatterMixture
    {
        public class PairMatter
        {
            public int num;
            public CSV_Item csv_obj; // csv 객체를 넣는다.
            public override int GetHashCode()
            {
                return num.GetHashCode() + csv_obj.GetHashCode();
            }

            public override bool Equals(object obj)
            {
                PairMatter o = obj as PairMatter;
                return o != null && (o.num == this.num || o.csv_obj == this.csv_obj); 
            } 

            public string TagEq()
            {
                return csv_obj.ID_int.ToString() + "_" + num.ToString() + "-";
            }

            public int ScoreMatter()
            {
                return csv_obj.matter_grade * GTF_CSV.csv_Config.making_recipe_matter_grade_score * num;
            }
        }

        public List<PairMatter> pairMaters = new();
        bool hashCode_have = false;
        int hashCode = 0;

        public override int GetHashCode()
        {
            if( hashCode_have == false )
            {
                hashCode_have = true;
                hashCode = 0;
                foreach( var s in pairMaters )hashCode += s.GetHashCode();
            }
            return hashCode;
        }

    
        public string tag_eq = "";

        public string MakeTagEq()
        {
            if( string.IsNullOrEmpty(tag_eq) )
            {
                foreach( var s in pairMaters ) tag_eq += s.TagEq();
            }
            return tag_eq;
        }

        public override bool Equals(object obj)
        {
            MatterMixture o = obj as MatterMixture;
            if( MakeTagEq() == o.MakeTagEq() ) return true;
            return false;
        }


        public void AddCSV_RandomNum( Mng_X128SS rd , CSV_Item csv , int max_num )
        {
            PairMatter s = new();
            s.csv_obj = csv;
            s.num = rd.NextInt( 1 , max_num );
            pairMaters.Add(s);
        }

        // 점수계산
        // 전체 레시피 점수 범위
        // 최소 : 최소 등급재료 2개의 1씩
        // 최대 : 최대 등급재료 2개의 최대개수 (5)
        // 등급 재료 점수 : 등급당 n 점수 , 좀 크게 잡는다.

        public int TotalMatterScore()
        {
            int t = 0;
            foreach( var s in pairMaters ) t += s.ScoreMatter();
            return t;
        }

        public int TotalPrice()
        {
            int t = 0;
            foreach( var s in pairMaters )
            {
                t += Make_ItemUnique.Price_ItemMatter( s.csv_obj.matter_grade );
            }
            return t;
        }

        public float TotalMatterScore_Ratio()
        {
            return (float)TotalMatterScore() / (float)GTF_CSV.csv_Config.MaxRecipeMatterScore();
        }
    }

    public uint ID;
    // 레시피 등급
    public int grade_recipe;


    // 재료들
    public MatterMixture materMixture;

    public RecipeITEMEff_TYPE recipeITEM;

    // 선택된 스킬 csv
    public CSV_Skill csv_skill;

    // 효과 , 아이템을 만들자.
    // 실제효과는 Item_MaterMixture 에서 하낟.
    public void MakeItem( Mng_X128SS rd , int _grade_recipe , uint id , MatterMixture _materMixture , RecipeITEMEff_TYPE _recipeITEM )
    {
        ID = id;
        grade_recipe = _grade_recipe;
        materMixture = _materMixture;
        recipeITEM = _recipeITEM;

        // 스킬 추가 효과 , 또는 레시피 전용 스킬 csv 에서 골라온다.
        // csv 에서 RecipeITEMEff_TYPE 태그 문자열 그대로 가져오자.
        csv_skill = GTF_CSV.csv_SkillPage_ADD_EFF.GetTag_Contain_One( rd , _recipeITEM.ToString() );
        skillBaseGroup.AddCSV( csv_skill );
    }
    
    override public _ITEM_TYPE OnGet_ITEM_TYPE()
    {
        return _ITEM_TYPE.Recipe;
    }

    // 이 레시피로 만드는 아이템
    public ItemBase MakeItemByRecipe()
    {
        ItemBase item = new();
        item.skillBaseGroup.Copy( skillBaseGroup );
        item.price = materMixture.TotalPrice() * GTF_CSV.csv_Config.making_recipe_cook_buy_price_ratio;
        return item;
    }

}
