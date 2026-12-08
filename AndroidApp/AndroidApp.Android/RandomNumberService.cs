using Android.App;
using Android.Content;
using Android.OS;
using System;

namespace AndroidApp.Android;

[Service(Exported = false)]
public class RandomNumberService : Service
{
    private readonly Random _random = new();
    private readonly LocalBinder _binder;

    public RandomNumberService()
    {
        _binder = new LocalBinder(this);
    }

    public int GenerateRandomNumber()
    {
        return _random.Next(100);
    }

    public override IBinder OnBind(Intent? intent)
    {
        return _binder;
    }

    public class LocalBinder : Binder
    {
        private readonly RandomNumberService _service;

        public LocalBinder(RandomNumberService service)
        {
            _service = service;
        }

        public RandomNumberService GetService()
        {
            return _service;
        }
    }
}
