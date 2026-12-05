using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AmoaebaUtils
{
public abstract class TimedOperation : MonoBehaviour
{
    protected float elapsed = 0;

    protected void Update()
    {
        elapsed += GetDeltaTime();
        if(GetEndTime() <= elapsed)
        {
            OnEndTime();
        }
        SetOnElapsed(elapsed);
    }

    protected virtual float GetDeltaTime()
    {
        return Time.deltaTime;
    }

    protected abstract void SetOnElapsed(float elapsed);
    protected abstract float GetEndTime();
    protected abstract void OnEndTime();
}
}