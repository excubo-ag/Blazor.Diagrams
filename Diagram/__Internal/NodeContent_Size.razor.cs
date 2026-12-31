using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

namespace Excubo.Blazor.Diagrams.__Internal
{
    public partial class NodeContent : IDisposable, IAsyncDisposable
    {
        [Inject] private IJSRuntime js { get; set; }
        private DotNetObjectReference<NodeContent> js_interop_reference_to_this;
        private bool disposed;
        protected override async Task OnAfterRenderAsync(bool first_render)
        {
            if (first_render && !disposed)
            {
                if (Node is ContentSizedNodeBase)
                {
                    js_interop_reference_to_this ??= DotNetObjectReference.Create(this);
                    await js.RegisterResizeObserverAsync(element, js_interop_reference_to_this);
                }
            }
            await base.OnAfterRenderAsync(first_render);
        }
        public class Dimensions
        {
            public double Width { get; set; }
            public double Height { get; set; }
        }
        [JSInvokable]
        public void OnResize(Dimensions dimensions)
        {
            if (disposed)
            {
                return;
            }
            (Node as ContentSizedNodeBase)?.GetSize((dimensions.Width, dimensions.Height));
        }
        public void Dispose()
        {
            if (disposed)
            {
                return;
            }
            disposed = true;
            if (js_interop_reference_to_this == null)
            {
                return;
            }
            var reference = js_interop_reference_to_this;
            js_interop_reference_to_this = null;
            if (element.Id != null)
            {
                _ = SafeUnobserveAndDisposeAsync(reference);
            }
            else
            {
                reference.Dispose();
            }
        }
        public async ValueTask DisposeAsync()
        {
            if (disposed)
            {
                return;
            }
            disposed = true;
            if (js_interop_reference_to_this == null)
            {
                return;
            }
            var reference = js_interop_reference_to_this;
            js_interop_reference_to_this = null;
            if (element.Id != null)
            {
                await SafeUnobserveAndDisposeAsync(reference);
            }
            else
            {
                reference.Dispose();
            }
        }
        private async Task SafeUnobserveAndDisposeAsync(DotNetObjectReference<NodeContent> reference)
        {
            try
            {
                await js.UnobserveResizesAsync(element);
            }
            catch (Exception ex) when (ex is JSDisconnectedException or TaskCanceledException or ObjectDisposedException or InvalidOperationException)
            {
            }
            finally
            {
                reference.Dispose();
            }
        }
    }
}