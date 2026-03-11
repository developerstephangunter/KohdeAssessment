using System;
using System.Linq;

namespace Kohde.Assessment.Models;
public delegate void MyEventHandler(string foo);

public class DisposableObject : IDisposable
{
    public event MyEventHandler SomethingHappened;

    public int Counter { get; private set; }

    /*
        * ============================================
        *  This triggers the event multiple times.
        *  Better to initiate the event  once.
        * ============================================
        */
    public void PerformSomeLongRunningOperation()
    {
        this.SomethingHappened += HandleSomethingHappened;
    }

    public void RaiseEvent(string data)
    {
        this.SomethingHappened?.Invoke(data);
    }
    /*
        * ============================================
        *  Move the Enumeration to handle event
        *  and dispose the event afterwards
        * ============================================
        */
    private void HandleSomethingHappened(string foo)
    {
        this.Counter = this.Counter + 1;

        foreach (var i in Enumerable.Range(1, 10))
        {
            Console.WriteLine("Assessment E: +HIT {0} => HandleSomethingHappened. Data: {1}", this.Counter, foo);
        }
    }

    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            this.SomethingHappened -= HandleSomethingHappened;
        }

        // Free native resources
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    ~DisposableObject()
    {
        Dispose(false);
    }
}