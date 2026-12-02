#if !DEBUG
using Authi.App.Logic.Services;
using Authi.App.WinUI.UI;
using Microsoft.UI.Dispatching;
using SharpHook;
using SharpHook.Data;
using System.Threading.Tasks;
#endif

namespace Authi.App.WinUI
{
    public partial class App
    {
#if !DEBUG
        private SimpleGlobalHook? _hook;
        private bool _isMetaPressed;
#endif

        private void ShortcutsEnable()
        {
#if !DEBUG
            if (_hook != null)
            {
                return;
            }

            _hook = new SimpleGlobalHook(runAsyncOnBackgroundThread: true);
            _hook.MousePressed += OnMousePressed;
            _hook.KeyPressed += OnKeyPressed;
            _hook.KeyReleased += OnKeyReleased;
            _ = RunHookAsync(_hook);
#endif
        }

        private void ShortcutsDisable()
        {
#if !DEBUG
            if (_hook != null)
            {
                _hook.MousePressed -= OnMousePressed;
                _hook.KeyPressed -= OnKeyPressed;
                _hook.KeyReleased -= OnKeyReleased;
                _hook.Dispose();
                _hook = null;
            }
#endif
        }

#if !DEBUG
        private static async Task RunHookAsync(SimpleGlobalHook hook)
        {
            try
            {
                await hook.RunAsync();
            }
            catch (System.Exception exception)
            {
                AotServiceProvider.Services.Current.Get<ILogger>().Write(exception);
            }
        }

        private void OnBackShortcut()
        {
            _mainWindow?.DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Normal, () =>
            {
                if (_mainWindow?.WindowContent is MainPage mainPage)
                {
                    mainPage.OnBackButtonPressed();
                }
            });
        }

        private void OnMousePressed(object? sender, MouseHookEventArgs e)
        {
            if (e.Data.Button == MouseButton.Button4)
            {
                OnBackShortcut();
            }
        }

        private void OnKeyPressed(object? sender, KeyboardHookEventArgs e)
        {
            if (e.Data.KeyCode == KeyCode.VcLeftMeta || e.Data.KeyCode == KeyCode.VcRightMeta)
            {
                _isMetaPressed = true;
            }

            if (e.Data.KeyCode == KeyCode.VcBackspace && _isMetaPressed)
            {
                OnBackShortcut();
            }
        }

        private void OnKeyReleased(object? sender, KeyboardHookEventArgs e)
        {
            if (e.Data.KeyCode == KeyCode.VcLeftMeta || e.Data.KeyCode == KeyCode.VcRightMeta)
            {
                _isMetaPressed = false;
            }
        }
#endif
    }
}
