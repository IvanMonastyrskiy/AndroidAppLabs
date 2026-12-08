using Android.App;
using Android.Content;
using Android.OS;
using AndroidApp.Services;
using System;

namespace AndroidApp.Android;

public class RandomNumberServiceClient : Java.Lang.Object, IRandomNumberServiceClient
{
    private readonly Activity _activity;
    private readonly ServiceConnectionHandler _connection;
    private RandomNumberService? _service;
    private bool _isBound;

    public bool IsBound => _isBound;

    public event Action<bool>? ConnectionChanged;

    public RandomNumberServiceClient(Activity activity)
    {
        _activity = activity;
        _connection = new ServiceConnectionHandler(this);
    }

    public void Bind()
    {
        if (_isBound)
            return;

        var intent = new Intent(_activity, typeof(RandomNumberService));
        _isBound = _activity.BindService(intent, _connection, Android.Content.Bind.AutoCreate);
        if (!_isBound)
            ConnectionChanged?.Invoke(false);
    }

    public void Unbind()
    {
        if (!_isBound)
            return;

        _activity.UnbindService(_connection);
        _isBound = false;
        _service = null;
        ConnectionChanged?.Invoke(false);
    }

    public int GenerateRandomNumber()
    {
        if (_service == null)
            throw new InvalidOperationException("Сервис не подключён.");

        return _service.GenerateRandomNumber();
    }

    private void SetService(RandomNumberService? service)
    {
        _service = service;
        ConnectionChanged?.Invoke(_service != null);
    }

    private sealed class ServiceConnectionHandler : ServiceConnection
    {
        private readonly RandomNumberServiceClient _client;

        public ServiceConnectionHandler(RandomNumberServiceClient client)
        {
            _client = client;
        }

        public override void OnServiceConnected(ComponentName? name, IBinder? service)
        {
            var binder = service as RandomNumberService.LocalBinder;
            _client.SetService(binder?.GetService());
        }

        public override void OnServiceDisconnected(ComponentName? name)
        {
            _client.SetService(null);
        }
    }
}