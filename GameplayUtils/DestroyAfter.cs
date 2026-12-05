using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AmoaebaUtils
{
public class DestroyAfter : TimedOperation
{
    [SerializeField]
    protected float _timeToDestroy;

    void Awake()
    {
        if(_timeToDestroy == 0)
        {
            DestroySelf();
        }
    }

    protected override void OnEndTime()
    {
        DestroySelf();
    }

    protected virtual void DestroySelf()
    {
        Destroy(this.gameObject);
    }

    protected override float GetDeltaTime()
    {
        return Time.deltaTime;
    }

    protected override void SetOnElapsed(float elapsed)
    {

    }

    protected override float GetEndTime()
    {
        return _timeToDestroy;
    }
}
}