using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using AmoaebaUtils;
using Codice.Client.Common.GameUI;

namespace AmoaebaUtils
{
public class FadeDestroyAfter : TimedOperation
{
    [SerializeField]
    private Graphic[] _graphics;

    [SerializeField]
    private PhysicsAnimationCurve fadeCurve;

    [SerializeField]
    private bool _destroyOnEnd = true;

    private void Awake()
    {
        if(GetEndTime() == 0)
        {
            DestroySelf();
        }
    }

    protected override void OnEndTime()
    {
        if(_destroyOnEnd)
        {
            DestroySelf();        
        }
        
    }

    protected override float GetDeltaTime()
    {
        return Time.deltaTime;
    }


    protected override float GetEndTime()
    {
        return fadeCurve.Duration;
    }

    protected override void SetOnElapsed(float elapsed)
    {
        foreach(Graphic graphic in _graphics)
        {
            if(graphic == null)
            {
                continue;
            }    
            Color color = graphic.color;

            float alpha = fadeCurve.Evaluate(color.a, elapsed, GetDeltaTime());
        
            color.a = alpha;
            graphic.color = color;
        }
    }

    protected virtual void DestroySelf()
    {
        Destroy(this.gameObject);
    }

}
}