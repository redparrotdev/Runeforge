using ImGuiNET;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Runeforge.Editor.Modals;

public sealed class BlockingTaskModal<T> : ModalBase<T>, IDisposable
{
    public event Action OnCancelled;
    public event Action<Exception> OnError;

    private readonly CancellationTokenSource _cts;
    private readonly Task<T> _backgroundJob;
    private readonly string _message;

    public BlockingTaskModal(
        string message
        , Func<CancellationToken, T> func)
    {
        _cts = new CancellationTokenSource();

        _message = message;
        _backgroundJob = Task.Run(() => func(_cts.Token), _cts.Token);
    }

    public override void Draw()
    {
        ImGui.Text(_message);

        if (ImGui.Button("Cancel"))
        {
            _cts.Cancel();
        }

        if (_backgroundJob.IsCompletedSuccessfully)
        {
            Complete(_backgroundJob.Result);
        }
        else if (_backgroundJob.IsCanceled)
        {
            OnCancelled?.Invoke();
            Close();
        }
        else if (_backgroundJob.IsFaulted)
        {
            OnError?.Invoke(_backgroundJob.Exception);
            Close();
        }
    }

    public void Dispose()
    {
        _cts.Dispose();
    }
}
