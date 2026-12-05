using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AmoaebaUtils
{
[Serializable]
public class PhysicsAnimationCurve
{
    public enum PhysicsType
    {
        None,
        Value, // Works as absolute value from evaluate
        Offset, // returns an offset to the prev position
        Velocity, // calculates value as velocity increment using delta time
    }

    public float Duration
    {
        get {
            return UnityEngineUtils.AnimationCurveDuration(Curve)*TimeMultiplier;
        }
    }

    public enum WrapMode 
    {
        Repeat, 
        Clamp,
    }

    public AnimationCurve Curve = new AnimationCurve();
    public PhysicsType CurveType = PhysicsType.None;

    public WrapMode wrapMode = WrapMode.Repeat;
    public float Offset = 0.0f;
    public float TimeOffset = 0.0f;
    public float AxisMultiplier = 1.0f;
    public float TimeMultiplier = 1.0f;

    public float Evaluate(float prevValue, float elapsedTime, float deltaTime = 0)
    {
        if(CurveType == PhysicsType.None)
        {
            return prevValue;
        }

        elapsedTime = (elapsedTime + TimeOffset) / TimeMultiplier;
        switch(wrapMode)
        {
            case WrapMode.Clamp:
                elapsedTime = Mathf.Clamp01(elapsedTime);
                break;
            case WrapMode.Repeat:
                break;
        }
        float evaluatedValue = Curve.Evaluate(elapsedTime);

        switch (CurveType)
        {
            case  PhysicsType.None:
                return prevValue;
            case  PhysicsType.Value:
                return evaluatedValue * AxisMultiplier + Offset;
            case  PhysicsType.Offset:
                return prevValue + evaluatedValue * AxisMultiplier + Offset;
            case  PhysicsType.Velocity:
                return prevValue + evaluatedValue * deltaTime * AxisMultiplier + Offset;
        }

        Debug.LogError("Fell through unexpected switch case at animation curve");
        return prevValue;
    }
}
}
