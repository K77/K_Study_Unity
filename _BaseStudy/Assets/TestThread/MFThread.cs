using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using UnityEngine;

namespace MF.Lib
{

    public class MFLoop
    {
        private List<Action> _messageQueues;
        private ManualResetEvent _semEvent;

        private static MFLoop mainLoop;
        public static MFLoop getMainLoop()
        {
            if (mainLoop == null)
            {
                mainLoop = new MFLoop();
            }

            return mainLoop;
        }

        public MFLoop()
        {
            _semEvent = new ManualResetEvent(false);
            _messageQueues = new List<Action>();
        }

        public void AddAction(Action action)
        {
            lock (_messageQueues)
            {
                _messageQueues.Add(action);
            }
            this._semEvent.Set();
        }

        public void prepare()
        {
            _semEvent.WaitOne();
            _semEvent.Reset();
        }

        public bool Execute()
        {
            Action callback;
            lock (_messageQueues)
            {

                if (_messageQueues.Count == 0)
                {
                    return false;
                }
                callback = _messageQueues[0];
                _messageQueues.RemoveAt(0);
            }

            try
            {
                callback();
            }
            catch (Exception e)
            {
                Debug.LogError($"temp_error LoopThread Execute Failed : {e.Message}");
//                MFLog.LogFatal(MFErrorDomain.MFErrorDomain_DPLogger, $"LoopThread Execute Failed : {e.Message}" + "\n" + e.StackTrace);
            }
            
            return true;
        }
    }

    public class MFLoopThread
    {
        public int ThreadId;
        
        private bool _needExit;
        public MFHandler _handler;
        private MFLoop _loop;
        private Thread _thread;
        
        public void Start()
        {
            _needExit = false;
            _loop = new MFLoop();
            _handler = new MFHandler(_loop);
//            _thread = new Thread(Run);
            _thread = new Thread(new ThreadStart(Run));
            _thread.Start();
        }

        public void Exit()
        {
            _needExit = true;
            if (_thread != null)
            {
                _thread.Abort();
            }
        }
        

        void Run()
        {
            ThreadId = Thread.CurrentThread.ManagedThreadId;
            while (!_needExit)
            {
                _loop.prepare();
                while (true)
                {
                    try
                    {
                        if (!_loop.Execute())
                        {
                            break;
                        }
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"temp_error Looper里产生了未捕获异常，但我们仍需继续Loop : {e.Message}");
//                        MFLog.LogFatal(MFErrorDomain.MFErrorDomain_DPLogger,"Looper里产生了未捕获异常，但我们仍需继续Loop" + "\n" + e.StackTrace);
                    }
                }
            }
        }
    }
    
    public class MFHandler
    {
        private MFLoop _loop;

        public MFHandler(MFLoop mnLoop)
        {
            this._loop = mnLoop;
        }

        public void Post(Action action)
        {
           _loop.AddAction(action);
        }
    }
}