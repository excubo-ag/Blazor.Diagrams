using Excubo.Blazor.Diagrams.Extensions;
using Microsoft.AspNetCore.Components.Web;

namespace Excubo.Blazor.Diagrams
{
    public partial class Diagram
    {
        private sealed class MovingAnchor : InteractionState
        {
            private readonly LinkBase link;
            private readonly NodeAnchor anchor;
            private readonly NodeBase originalNode;
            private readonly string originalNodeId;
            private readonly Position originalPort;
            private readonly Point originalCoordinates;

            public MovingAnchor(InteractionState previous, LinkBase link, NodeAnchor anchor, MouseEventArgs e) : base(previous)
            {
                this.link = link;
                this.anchor = anchor;
                originalNode = anchor.Node;
                originalNodeId = anchor.NodeId;
                originalPort = anchor.Port;
                originalCoordinates = new Point(anchor.RelativeX, anchor.RelativeY);
                anchor.Port = Position.Any;
                anchor.Node = null;
                anchor.NodeId = null;
                anchor.RelativeX = e.RelativeXToOrigin(diagram);
                anchor.RelativeY = e.RelativeYToOrigin(diagram);
            }
            public override InteractionState OnKeyPress(KeyboardEventArgs e)
            {
                if (e.Key == "Escape")
                {
                    RevertAnchor();
                    return new Default(this);
                }
                return this;
            }
            public override InteractionState OnMouseMove(MouseEventArgs e)
            {
                if ((e.Buttons & 1) == 0)
                {
                    return OnMouseUp(e);
                }
                MoveNodeAnchor(e);
                return this;
            }
            public override InteractionState OnMouseUp(MouseEventArgs e)
            {
                var node = diagram.ActiveElement as NodeBase;
                if (node == null && !diagram.Links.AllowFreeFloatingLinks)
                {
                    RevertAnchor();
                    return new Default(this);
                }
                FixNodeAnchor(e, node);
                return new Default(this);
            }
            private void RevertAnchor()
            {
                anchor.Node = originalNode;
                anchor.NodeId = originalNodeId;
                anchor.Port = originalPort;
                anchor.RelativeX = originalCoordinates.X;
                anchor.RelativeY = originalCoordinates.Y;
                link.Deselect();
                link.TriggerStateHasChanged();
                diagram.Overview?.TriggerUpdate();
            }
            private void MoveNodeAnchor(MouseEventArgs e)
            {
                anchor.RelativeX = e.RelativeXToOrigin(diagram);
                anchor.RelativeY = e.RelativeYToOrigin(diagram);
                diagram.Overview?.TriggerUpdate();
            }
            private void FixNodeAnchor(MouseEventArgs e, NodeBase node)
            {
                var (x, y) = (node != null) ? e.RelativeTo(node) : e.RelativeToOrigin(diagram);
                diagram.Changes.NewAndDo(new ChangeAction(() =>
                {
                    anchor.Port = Position.Any;
                    anchor.Node = node;
                    anchor.NodeId = node?.Id;
                    anchor.RelativeX = x;
                    anchor.RelativeY = y;
                    link.TriggerStateHasChanged();
                }, () =>
                {
                    anchor.Node = originalNode;
                    anchor.NodeId = originalNodeId;
                    anchor.Port = originalPort;
                    anchor.RelativeX = originalCoordinates.X;
                    anchor.RelativeY = originalCoordinates.Y;
                    link.TriggerStateHasChanged();
                }));
                diagram.Overview?.TriggerUpdate();
                link.Deselect();
                link.TriggerStateHasChanged();
                link.Links.OnModified?.Invoke(link);
            }
        }
    }
}