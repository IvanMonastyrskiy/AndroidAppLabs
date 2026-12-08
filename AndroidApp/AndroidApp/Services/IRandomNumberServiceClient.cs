using System;

namespace AndroidApp.Services;

public interface IRandomNumberServiceClient
{
    bool IsBound { get; }
    event Action<bool>? ConnectionChanged;
    void Bind();
    void Unbind();
    int GenerateRandomNumber();
}
