using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System;
using System.Threading.Tasks;

namespace Excubo.Blazor.Diagrams
{
    public partial class Diagram : IDisposable, IAsyncDisposable
    {
        private DotNetObjectReference<Diagram> js_interop_reference_to_this;
        private bool observers_registered;
        private bool disposed;

        [Inject] private IJSRuntime js { get; set; }
        internal double CanvasLeft { get; private set; }
        internal double CanvasTop { get; private set; }
        internal double CanvasWidth { get; private set; }
        internal double CanvasHeight { get; private set; }
        public void ZoomToFit()
        {
            NavigationSettings.ZoomToFit();
            Nodes?.ReRenderIfOffCanvasChanged();
            render_necessary = true;
            ReRender();
            UpdateOverview(just_pan_or_zoom: true);
        }
        public void ZoomToFitCentered()
        {
            NavigationSettings.ZoomToFit(pan_to_center: true);
            Nodes?.ReRenderIfOffCanvasChanged();
            render_necessary = true;
            ReRender();
            UpdateOverview(just_pan_or_zoom: true);
        }
        private async Task GetPositionAsync()
        {
            (CanvasLeft, CanvasTop) = await js.GetPositionAsync(canvas);
            (CanvasWidth, CanvasHeight) = await js.GetDimensionsAsync(canvas);
            Nodes.ReRenderIfOffCanvasChanged();
            if (!observers_registered && !disposed)
            {
                observers_registered = true;
                js_interop_reference_to_this ??= DotNetObjectReference.Create(this);
                await js.RegisterResizeObserverAsync(canvas, js_interop_reference_to_this);
                await js.RegisterMoveObserverAsync(canvas, js_interop_reference_to_this);
            }
        }
        public class Rect
        {
            public double Left { get; set; }
            public double Top { get; set; }
            public double Width { get; set; }
            public double Height { get; set; }
        }
        [JSInvokable]
        public void OnMove(Rect rect)
        {
            (CanvasLeft, CanvasTop, CanvasWidth, CanvasHeight) = (rect.Left, rect.Top, rect.Width, rect.Height);
            Nodes.ReRenderIfOffCanvasChanged();
            UpdateOverview();
        }
        public class Dimensions
        {
            public double Width { get; set; }
            public double Height { get; set; }
        }
        [JSInvokable]
        public void OnResize(Dimensions dimensions)
        {
            (CanvasWidth, CanvasHeight) = (dimensions.Width, dimensions.Height);
            UpdateOverview();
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
            if (canvas.Id != null)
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
            if (canvas.Id != null)
            {
                await SafeUnobserveAndDisposeAsync(reference);
            }
            else
            {
                reference.Dispose();
            }
        }
        private async Task SafeUnobserveAndDisposeAsync(DotNetObjectReference<Diagram> reference)
        {
            try
            {
                await js.UnobserveMovesAsync(canvas);
                await js.UnobserveResizesAsync(canvas);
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
