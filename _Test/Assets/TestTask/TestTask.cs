 using System.Collections;
using System.Collections.Generic;
 using System.Threading;
 using System.Threading.Tasks;
 using UnityEngine;

public class TestTask : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("000000000000000~~~~~~~~~``"+Thread.CurrentThread.ManagedThreadId);
        Test();

        Task.Run(() =>
        {
            Debug.Log("4444444444444~~~~~~~~~``"+Thread.CurrentThread.ManagedThreadId);
        });

        Test001();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    private async void Test()
    {
        Debug.Log("111111111111111~~~~~~~~"+Thread.CurrentThread.ManagedThreadId);
        await DoSomething();
        Debug.Log("222222222222222~~~~~~~~"+Thread.CurrentThread.ManagedThreadId);
//        Console.WriteLine("xxx");
    }
    private Task DoSomething()
    {
        
        Debug.Log("3333333333333333~~~~~~~~"+Thread.CurrentThread.ManagedThreadId);
        //do something
        return Task.CompletedTask;
    }

    private void Test001()
    {
        Debug.Log("3333333333333333~~~~2~~~~"+Thread.CurrentThread.ManagedThreadId);
        var task = AsyncTest();
//        Debug.Log("3333333333333333~~~~~3~~~"+Thread.CurrentThread.ManagedThreadId + "  sss" + task.Result) ;
//        Debug.Log("VAR");
    }

    private async Task<int> AsyncTest()
    {
        Debug.Log("3333333333333333~~~~~~4~~"+Thread.CurrentThread.ManagedThreadId);
        await Task.Delay(1);
        Debug.Log("3333333333333333~~~~~~~5~"+Thread.CurrentThread.ManagedThreadId);
        return 11212;
    }
}
