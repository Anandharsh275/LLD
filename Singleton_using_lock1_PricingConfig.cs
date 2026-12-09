
//To stop two threads from entering at the same time, we put a bouncer (lock) at the door:
//when multiple user try to create object at single time so i don't want these two threads to enter at the same time, so we put a bouncer (lock) at the door. When one thread is inside, the other thread has to wait outside until the first thread leaves. This way, we ensure that only one thread can create the instance at a time, preventing multiple instances from being created in a multi-threaded environment.
//so when i use lock, it means that only one thread is allowed inside the block of code at a time. If another thread tries to enter while the first thread is still inside, it will have to wait until the first thread leaves. This ensures that only one instance of the class is created, even in a multi-threaded environment.
//but it is expensive because it has to check the lock every time, even after the instance is created. So we can use double-checked locking to avoid this overhead. In double-checked locking, we first check if the instance is null without acquiring the lock. If it is null, then we acquire the lock and check again if it is still null before creating the instance. This way, we only acquire the lock when necessary, reducing the overhead of locking.

/*
 * Checkpoint — What is the bottleneck here?
It is now 100% thread-safe. However, once _instance is created (which happens in the first millisecond of your app starting),
every single thread for the next 24 hours still has to wait in line at lock (_lock) just to read an already-created object.
Locking is expensive when 10,000 requests/second hit it.
 */
namespace ConsoleApp1
{
    public class Singleton_using_lock1_PricingConfig
    {
        private static Singleton_using_lock1_PricingConfig? _instance;
        private static readonly object _lock = new object();
        private Singleton_using_lock1_PricingConfig() { }
        public static Singleton_using_lock1_PricingConfig Instance
        {
            get
            {
                lock (_lock) // Only 1 thread allowed inside at a time
                {
                    if (_instance == null)
                    {
                        _instance = new Singleton_using_lock1_PricingConfig();
                    }
                    return _instance;
                }
            }
        }
    }
}