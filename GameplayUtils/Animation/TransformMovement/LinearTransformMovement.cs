using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace  AmoaebaUtils
{
public class LinearTransformMovement : TransformMovement
{
    [SerializeField]
    private Vector3 linearMovement;

    [SerializeField]
    private bool absoluteMovement = true;

    protected float _elapsedTime = 0;
    [SerializeField]
    protected float _maxTime = 0;

    protected override void Move()
    {
        Vector3 moveDir = Vector3.Scale(linearMovement, AxisMultipliers);
        moveDir =  absoluteMovement? moveDir :  transform.rotation *moveDir;
        transform.position +=  moveDir * GetDeltaTime();
        _elapsedTime += Time.deltaTime;
    }

    public override void SetElapsedTime(float elapsed)
    {
        _elapsedTime = elapsed;
    }

    public override float GetElapsedTime()
    {
        return _elapsedTime;
    }

    public override float GetMaxTime()
    {
        return _maxTime;
    }
}
}