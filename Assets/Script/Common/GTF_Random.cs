using UnityEngine;

public class GTF_Random 
{
    static public Mng_X128SS rd_make_common;
    static public Mng_X128SS rd_make_stroy;
    static public Mng_X128SS rd_make_item;
    static public Mng_X128SS rd_make_char;
    static public Mng_X128SS rd_game;

    static public void Make( uint seed )
    {
        // 일단 단순하게 증가 값
        rd_make_common = new Mng_X128SS( seed++ );
        rd_make_stroy = new Mng_X128SS( seed++ );
        rd_make_item = new Mng_X128SS( seed++ );
        rd_make_char = new Mng_X128SS( seed++ );
        rd_game = new Mng_X128SS( seed++ );
    }
}
