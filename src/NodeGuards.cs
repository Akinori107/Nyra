using Nyra.Internal;

namespace Nyra;

internal static class NodeGuards
{
    internal const string LavaLyricsPlugin = "lavalyrics-plugin";

    internal const string LavaSrcPlugin = "lavasrc-plugin";

    internal static void RequireNodeLink(Node node, string feature) =>
        RequireNodeLink(node.ServerInfo, node, feature);

    internal static void RequireNodeLink(ServerInfo? info, Node node, string feature)
    {
        if (info is { IsNodeLink: false })
            throw new NotSupportedException(
                $"{feature} requires NodeLink, the node '{node.Name}' is Lavalink."
            );
    }

    internal static void RequireNodeLinkOrPlugin(Node node, string pluginName, string feature)
    {
        var info = node.ServerInfo;

        if (info?.IsNodeLink is true)
            return;

        if (info is { } held && !held.HasPlugin(pluginName))
            throw new NotSupportedException(
                $"{feature} requires NodeLink or the '{pluginName}' Lavalink plugin, the node '{node.Name}' has neither."
            );
    }

    internal static void RequireLavalink(Node node, string feature)
    {
        if (node.IsNodeLink)
            throw new NotSupportedException(
                $"{feature} requires Lavalink, the node '{node.Name}' is NodeLink."
            );
    }
}
