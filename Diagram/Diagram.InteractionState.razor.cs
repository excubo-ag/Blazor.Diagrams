using Microsoft.AspNetCore.Components.Web;
using System;

namespace Excubo.Blazor.Diagrams
{
    public partial class Diagram
    {
        private class InteractionState
        {
            protected readonly Diagram diagram;
            public InteractionState(Diagram diagram)
            {
                this.diagram = diagram;
            }
            public InteractionState(InteractionState previous)
            {
                diagram = previous.diagram;
            }

            public virtual InteractionState OnKeyPress(KeyboardEventArgs e)
            {
                if (this is Default or ModifyingLink)
                {
                    if (string.Equals(e.Key, "z", StringComparison.OrdinalIgnoreCase) && e.CtrlKey && !e.ShiftKey)
                    {
                        diagram.Changes.Undo();
                        diagram.Overview?.TriggerUpdate();
                    }
                    else if ((string.Equals(e.Key, "z", StringComparison.OrdinalIgnoreCase) && e.CtrlKey && e.ShiftKey)
                          || (string.Equals(e.Key, "y", StringComparison.OrdinalIgnoreCase) && e.CtrlKey && !e.ShiftKey))
                    {
                        diagram.Changes.Redo();
                        diagram.Overview?.TriggerUpdate();
                    }
                }
                return this;
            }

            public virtual InteractionState OnMouseMove(MouseEventArgs e) => this;
            public virtual InteractionState OnMouseUp(MouseEventArgs e) => this;
            public virtual InteractionState OnMouseDown(MouseEventArgs e) => this;
        }
    }
}
