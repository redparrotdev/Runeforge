using Runeforge.Editor.Modals;
using System;

namespace Runeforge.Editor.Services;

public interface IModalService
{
    void OpenModal<TModal, TResult>(Action<TResult> onCompleted) where TModal : ModalBase<TResult>, new();
    void OpenModal<TResult>(ModalBase<TResult> modal, Action<TResult> onCompleted);
}
