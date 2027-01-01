using Microsoft.AspNetCore.Components.Web;

namespace Excubo.Blazor.Diagrams
{
    public partial class Diagram
    {
        private sealed class CreatingNewNode : InteractionState
        {
            private MouseEventArgs latestMove;
            private bool cancelled;

            public CreatingNewNode(InteractionState previous, NodeBase templateNode) : base(previous)
            {
                diagram.Nodes.AddNewNode(templateNode, (new_node) =>
                {
                    if (cancelled)
                    {
                        diagram.Nodes.CancelNewNode(new_node);
                        return;
                    }
                    InteractionState nextState = new NewNode(diagram.State, new_node);
                    if (latestMove != null)
                    {
                        nextState = nextState.OnMouseMove(latestMove);
                    }
                    diagram.State = nextState;
                });
            }
            public override InteractionState OnMouseMove(MouseEventArgs e)
            {
                if ((e.Buttons & 1) == 0)
                {
                    cancelled = true;
                    return new Default(this);
                }
                latestMove = e;
                return this;
            }
            public override InteractionState OnMouseUp(MouseEventArgs e)
            {
                cancelled = true;
                return new Default(this);
            }
        }
    }
}