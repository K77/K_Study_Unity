// /// 
// /// 
// /// 
// /// 
// /// 
// ///  
//
// using System.Collections;
// using System.Collections.Generic;
// using UnityEngine;
//
// namespace MF.Art.Game
// {
//     public class FrameFSM : MonoBehaviour
//     {
//         public enum E_FrameState
//         {
//             Slow,
//             Normal,
//             Accelerate,
//         }
//
//         public enum E_OptType
//         {
//             Touch,
//             Move
//         }
//         
// /*
//         public abstract class FrameState
//         {
//             protected float coolTime;
//             protected float countTime;
//
//             public abstract E_FrameState OnTouched();
//
//             public abstract E_FrameState OnMoveOrScaled();
//
//             public abstract E_FrameState OnTick(float deltaTime);
//
//         }
//
//         public class SlowFrameState : FrameState
//         {
//             public override E_FrameState OnTouched()
//             {
//                 throw new System.NotImplementedException();
//             }
//
//             public override E_FrameState OnMoveOrScaled()
//             {
//                 throw new System.NotImplementedException();
//             }
//
//             public override E_FrameState OnTick(float deltaTime)
//             {
//                 throw new System.NotImplementedException();
//             }
//         }
//
//         public class NormalFrameState : FrameState
//         {
//             public override E_FrameState OnTouched()
//             {
//                 throw new System.NotImplementedException();
//             }
//
//             public override E_FrameState OnMoveOrScaled()
//             {
//                 throw new System.NotImplementedException();
//             }
//
//             public override E_FrameState OnTick(float deltaTime)
//             {
//                 throw new System.NotImplementedException();
//             }
//         }
//
//         public class AccelerateFrameState : FrameState
//         {
//             public override E_FrameState OnTouched()
//             {
//                 throw new System.NotImplementedException();
//             }
//
//             public override E_FrameState OnMoveOrScaled()
//             {
//                 throw new System.NotImplementedException();
//             }
//
//             public override E_FrameState OnTick(float deltaTime)
//             {
//                 throw new System.NotImplementedException();
//             }
//         }
//         
//         */
//         private float _timeCount;
//
//         private E_FrameState _frameState;
//         
//         // Start is called before the first frame update
//         void Awake()
//         {
//             _timeCount = ConstValue.NOTOUCH_TIME_SCECOND;
//             _frameState = E_FrameState.Slow;
//             Application.targetFrameRate = ConstValue.MIN_TARGET_FRAME_RATE;
//         }
//         
//         // Update is called once per frame
//         void Update()
//         {
//             _CoolDown(Time.deltaTime);
//         }
//
//         public void HandleInput(E_OptType optType)
//         {
//             switch (_frameState)
//             {
//                 case E_FrameState.Slow:
//                     Application.targetFrameRate = ConstValue.BASIC_TARGET_FRAME_RATE;
//                     _frameState = E_FrameState.Normal;
//                     _timeCount = ConstValue.NOTOUCH_TIME_SCECOND;
//                     break;
//                 case E_FrameState.Normal:
//                     
//                     if (optType == E_OptType.Move)
//                     {
//                         _timeCount = ConstValue.MOVE_OR_SCALE_COOLDOWN_SCECOND;
//                         Application.targetFrameRate = ConstValue.MAX_TARGET_FRAME_RATE;
//                         _frameState = E_FrameState.Accelerate;
//                     }
//                     else
//                     {
//                         _timeCount = ConstValue.NOTOUCH_TIME_SCECOND;
//                     }
//                     break;
//                 case E_FrameState.Accelerate:
//                     _timeCount = ConstValue.MOVE_OR_SCALE_COOLDOWN_SCECOND;
//                     
//                     break;
//                 default:
//                     _timeCount = -1;
//                     break;
//             }
//         }
//
//         void _CoolDown(float t)
//         {
//             if (_timeCount < 0)
//                 return;
//
//             _timeCount -= t;
//             if (_timeCount < 0)
//             {
//                 switch (_frameState)
//                 {
//                     case E_FrameState.Accelerate:
//                         Application.targetFrameRate = ConstValue.BASIC_TARGET_FRAME_RATE;
//                         _frameState = E_FrameState.Normal;
//                         _timeCount = ConstValue.NOTOUCH_TIME_SCECOND;
//                         break;
//                     case E_FrameState.Normal:
//                         Application.targetFrameRate = ConstValue.MIN_TARGET_FRAME_RATE;
//                         _frameState = E_FrameState.Slow;
//                         break;
//                     case E_FrameState.Slow:
//                     default:
//                         break;
//                 }
//             }
//         }
//
//         public static FrameFSM Create()
//         {
//             GameObject obj = new GameObject("FrameFSM");
//             return obj.AddComponent<FrameFSM>();
//         }
//
//         public void Close()
//         {
//             GameObject.Destroy(gameObject);
//         }
//     }
// }