using Microsoft.AspNetCore.Components.Web;

namespace Excubo.Blazor.Diagrams
{
    public partial class Diagram
    {
        private sealed class CreatingLink : InteractionState
        {
            private MouseEventArgs latestMove;
            private MouseEventArgs pendingMouseUp;
            private bool cancelled;

            public CreatingLink(InteractionState previous, NodeBase node, MouseEventArgs e) : base(previous)
            {
                diagram.Links.AddNewLink(node, e, (generated_link) =>
                {
                    if (cancelled)
                    {
                        diagram.Links.CancelNewLink(generated_link);
                        return;
                    }
                    var nextState = new UpdatingLinkTarget(diagram.State, generated_link, e);
                    generated_link.Select();
                    diagram.Overview?.TriggerUpdate();
                    InteractionState finalState = nextState;
                    if (latestMove != null)
                    {
                        finalState = finalState.OnMouseMove(latestMove);
                    }
                    if (pendingMouseUp != null)
                    {
                        finalState = finalState.OnMouseUp(pendingMouseUp);
                    }
                    diagram.State = finalState;
                });
            }
            public override InteractionState OnMouseMove(MouseEventArgs e)
            {
                latestMove = e;
                return this;
            }
            public override InteractionState OnMouseUp(MouseEventArgs e)
            {
                pendingMouseUp = e;
                return this;
            }
            public override InteractionState OnKeyPress(KeyboardEventArgs e)
            {
                if (e.Key == "Escape")
                {
                    cancelled = true;
                    return new Default(this);
                }
                return this;
            }
        }
    }
}