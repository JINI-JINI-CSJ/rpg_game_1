using System.Collections.Generic;
using UnityEngine;

public class PanelPopup_ManpowerList : MonoBehaviour
{
    static public List<CharBase> chars;

    public SJ_UIListItem sJ_UIListItem;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OpenPopup_StartAni()
    {
        if( chars == null ) return;
        sJ_UIListItem.Listing( chars );
    }

    static public void Open( List<CharBase> _chars )
    {
        chars = _chars;
        SJ_UnityUIMng_Curve.Open( "PanelPopup_ManpowerList" );
    }

    public void OnClickItem( GameObject go )
    {
        
    }
}
