using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace  AmoaebaUtils
{
    public class CurveTransformMove : TransformMovement
    {
        [SerializeField]
        private PhysicsAnimationCurve XCurve = new PhysicsAnimationCurve();
        
        [SerializeField]
        private PhysicsAnimationCurve YCurve = new PhysicsAnimationCurve();

        [SerializeField]
        private PhysicsAnimationCurve ZCurve = new PhysicsAnimationCurve();

        [SerializeField]
        private BoolVector3 inheritRotations = new BoolVector3(false, false, false);
        
        [SerializeField]
        public BoolVector3 overrideAxisMultipliers = new BoolVector3(false,false,false);

        protected float _elapsedTime = 0;
        protected float _maxTime;

        private void Awake()
        {
            _maxTime = Mathf.Max(XCurve.Duration,
                                YCurve.Duration,
                                ZCurve.Duration);
            SetAxisMultiplier(this.AxisMultipliers);
        }

        public override void SetAxisMultiplier(Vector3 axis)
        {
            this.axisMultipliers = axis;
            XCurve.AxisMultiplier = overrideAxisMultipliers.x? this.AxisMultipliers.x : XCurve.AxisMultiplier;
            YCurve.AxisMultiplier = overrideAxisMultipliers.y? this.AxisMultipliers.y : YCurve.AxisMultiplier;
            ZCurve.AxisMultiplier = overrideAxisMultipliers.z? this.AxisMultipliers.z : ZCurve.AxisMultiplier;
        }
        
        protected override void Move()
        {
            float deltaTime = GetDeltaTime();
            float actualTime = Time.deltaTime;
            
            _elapsedTime = (_elapsedTime + deltaTime) % _maxTime;
            Vector3 position = CalculatePosition();
                                           
            Quaternion rotation = CalculateRotation();

            transform.position = transform.position + rotation * (position - transform.position);
        }

        protected Vector3 CalculatePosition()
        {
            float deltaTime = GetDeltaTime();
            return new Vector3(XCurve.Evaluate(transform.position.x,_elapsedTime, deltaTime),
                                           YCurve.Evaluate(transform.position.y,_elapsedTime, deltaTime),
                                           ZCurve.Evaluate(transform.position.z,_elapsedTime, deltaTime));
        }

        protected Quaternion CalculateRotation()
        {
            return Quaternion.Euler(inheritRotations.x? transform.localRotation.eulerAngles.x : 0,
                                    inheritRotations.y? transform.localRotation.eulerAngles.y : 0,
                                    inheritRotations.z? transform.localRotation.eulerAngles.z : 0);
        }

        public override void SetElapsedTime(float elapsed) 
        {
            _elapsedTime = elapsed % _maxTime;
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
