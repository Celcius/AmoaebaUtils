using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace  AmoaebaUtils
{
public abstract class TransformMovement : MonoBehaviour
{

    [SerializeField]
    private bool _canMove = true;

    [SerializeField]
    private bool _destroyOnEnd = false;

    public  bool CanMove 
    { 
        get { return _canMove; }
        set { _canMove = value; }
    } 

    protected Vector3 axisMultipliers = Vector3.one;
    
    public Vector3 AxisMultipliers
    {
        get { return axisMultipliers;}
        set { SetAxisMultiplier(value); }
    }
    
    public virtual void SetAxisMultiplier(Vector3 axis)
    {
        axisMultipliers = axis;
    }

    private void Update()
    {
        if(!CanMove)
        {
            return;
        }    
        Move();

        if(_destroyOnEnd && IsEnd())
        {
            Destroy(gameObject);
        }
    }

    protected abstract void Move();
    public abstract void SetElapsedTime(float elapsed);
    public virtual float GetDeltaTime()
    {
         return Time.deltaTime;
    }

    public bool IsEnd()
    {
        return GetElapsedTime() >= GetMaxTime();
    }

    public abstract float GetElapsedTime();
    public abstract float GetMaxTime();
}
}