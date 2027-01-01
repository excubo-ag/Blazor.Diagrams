using Excubo.Blazor.Diagrams.Extensions;
using Microsoft.AspNetCore.Components.Web;
using System.Collections.Generic;
using System.Linq;

namespace Excubo.Blazor.Diagrams
{
    public partial class Diagram
    {
        private sealed class MovingNodeOrNodeGroup : InteractionState
        {
            private readonly Point referencePoint;
            private readonly List<(NodeBase Node, double X, double Y)> originalPositions;
            private readonly NodeBase grabbedNode;

            public MovingNodeOrNodeGroup(InteractionState previous, NodeBase node, MouseEventArgs e) : base(previous)
            {
                referencePoint = new Point(e.ClientX, e.ClientY);
                originalPositions = diagram.Group.Nodes.Where(n => n.Movable).Select(n => (n, n.X, n.Y)).ToList();
                grabbedNode = node;
            }
            public override InteractionState OnMouseMove(MouseEventArgs e)
            {
                if ((e.Buttons & 1) == 0)
                {
                    StopMove(diagram);
                    return new Default(this);
                }
                MoveGroup(diagram, e);
                return this;
            }
            public override InteractionState OnMouseUp(MouseEventArgs e)
            {
                StopMove(diagram);
                return new Default(this);
            }
            private void MoveGroup(Diagram diagram, MouseEventArgs e)
            {
                var delta_x = e.RelativeXTo(referencePoint) / diagram.NavigationSettings.Zoom;
                var delta_y = e.RelativeYTo(referencePoint) / diagram.NavigationSettings.Zoom;
                foreach (var node in diagram.Group.Nodes)
                {
                    node.MoveTo(node.X + delta_x, node.Y + delta_y);
                }
                (referencePoint.X, referencePoint.Y) = (e.ClientX, e.ClientY);
                diagram.Overview?.TriggerUpdate();
            }
            private void StopMove(Diagram diagram)
            {
                if (originalPositions.Any(p => p.Node.X != p.X || p.Node.Y != p.Y))
                {
                    var moved_nodes = originalPositions.Where(p => p.Node.X != p.X || p.Node.Y != p.Y).ToList();
                    var new_positions = moved_nodes.Select(p => (p.Node, X: p.Node.X, Y: p.Node.Y)).ToList();
                    diagram.Changes.New(new ChangeAction(() =>
                    {
                        foreach (var (node, x, y) in new_positions)
                        {
                            node.MoveTo(x, y);
                            node.TriggerStateHasChanged();
                        }
                    }, () =>
                    {
                        foreach (var (node, x, y) in moved_nodes)
                        {
                            node.MoveTo(x, y);
                            node.TriggerStateHasChanged();
                        }
                    }));
                    foreach (var (node, _, _) in moved_nodes)
                    {
                        diagram.Nodes.OnModified?.Invoke(node);
                    }
                }
                if (diagram.Group.Nodes.Count == 1)
                {
                    grabbedNode.Deselect();
                    diagram.Group.Clear();
                }
                if (diagram.node_library_wrapper != null)
                {
                    diagram.node_library_wrapper.NewNodeAddingInProgress = false;
                }
                diagram.Overview?.TriggerUpdate();
            }
        }
    }
}