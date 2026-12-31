using Microsoft.AspNetCore.Components.Web;
using System.Collections.Generic;
using System.Linq;

namespace Excubo.Blazor.Diagrams
{
    public partial class Diagram
    {
        private sealed class NewNode : InteractionState
        {
            private readonly NodeBase node;
            private readonly List<NodeBase> previousGroup;

            public NewNode(InteractionState previous, NodeBase node) : base(previous)
            {
                this.node = node;
                previousGroup = diagram.Group.Nodes.ToList();
                diagram.Group.Clear();
                diagram.Group.Add(node);
                node.Select();
                if (diagram.node_library_wrapper != null)
                {
                    diagram.node_library_wrapper.NewNodeAddingInProgress = true;
                }
                diagram.Overview?.TriggerUpdate();
            }
            public override InteractionState OnMouseMove(MouseEventArgs e)
            {
                if ((e.Buttons & 1) == 0)
                {
                    return OnMouseUp(e);
                }
                diagram.Changes.New(new ChangeAction(() => diagram.Nodes.Add(node), () => diagram.Nodes.Remove(node)));
                return new MovingNodeOrNodeGroup(this, node, e);
            }
            public override InteractionState OnMouseUp(MouseEventArgs e)
            {
                node.Deselect();
                diagram.Group.Clear();
                foreach (var prev in previousGroup.Where(n => !n.Deleted))
                {
                    prev.Select();
                    diagram.Group.Add(prev);
                }
                diagram.Nodes.CancelNewNode(node);
                if (diagram.node_library_wrapper != null)
                {
                    diagram.node_library_wrapper.NewNodeAddingInProgress = false;
                }
                diagram.Overview?.TriggerUpdate();
                return new Default(this);
            }
        }
    }
}