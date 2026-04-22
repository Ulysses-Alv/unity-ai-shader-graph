/*
┌──────────────────────────────────────────────────────────────────┐
│  Author: Ulysses Alvarez (https://github.com/Ulysses-Alv)        │
│  Repository: GitHub (https://github.com/Ulysses-Alv/unity-ai-shader-graph)
│  Copyright (c) 2025 Ulysses Alvarez                              │
│  Licensed under the Apache License, Version 2.0.                 │
│  See the LICENSE file in the project root for more information.  │
└──────────────────────────────────────────────────────────────────┘
*/

#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using com.IvanMurzak.McpPlugin;
using com.IvanMurzak.ReflectorNet.Utils;
using com.IvanMurzak.Unity.MCP.Editor.Utils;
using UnityEditor;
using UnityEditor.ShaderGraph;
using UnityEngine;

namespace com.vlys.aishadergraph.Editor
{
    /// <summary>
    /// MCP Tools for AI-driven Shader Graph generation and manipulation.
    /// Uses reflection to access Unity's internal ShaderGraph API.
    /// </summary>
    [McpPluginToolType]
    public partial class Tool_ShaderGraph
    {
        // =====================================================================
        // REFLECTION CACHE - Internal ShaderGraph types
        // =====================================================================

        private static readonly Assembly SG =
            AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == "Unity.ShaderGraph.Editor");

        // Core types
        private static readonly Type? T_GraphData = SG?.GetType("UnityEditor.ShaderGraph.GraphData");
        private static readonly Type? T_AbstractMaterialNode = SG?.GetType("UnityEditor.ShaderGraph.AbstractMaterialNode");
        private static readonly Type? T_MaterialSlot = SG?.GetType("UnityEditor.ShaderGraph.MaterialSlot");
        private static readonly Type? T_Edge = SG?.GetType("UnityEditor.ShaderGraph.Edge");
        private static readonly Type? T_SlotReference = SG?.GetType("UnityEditor.ShaderGraph.SlotReference");
        private static readonly Type? T_DrawState = SG?.GetType("UnityEditor.ShaderGraph.DrawState");

        // Property types (Internal namespace)
        private static readonly Type? T_AbstractShaderProperty = SG?.GetType("UnityEditor.ShaderGraph.Internal.AbstractShaderProperty");
        private static readonly Type? T_ColorShaderProperty = SG?.GetType("UnityEditor.ShaderGraph.Internal.ColorShaderProperty");
        private static readonly Type? T_Vector1ShaderProperty = SG?.GetType("UnityEditor.ShaderGraph.Internal.Vector1ShaderProperty");
        private static readonly Type? T_Vector2ShaderProperty = SG?.GetType("UnityEditor.ShaderGraph.Internal.Vector2ShaderProperty");
        private static readonly Type? T_Vector3ShaderProperty = SG?.GetType("UnityEditor.ShaderGraph.Internal.Vector3ShaderProperty");
        private static readonly Type? T_Vector4ShaderProperty = SG?.GetType("UnityEditor.ShaderGraph.Internal.Vector4ShaderProperty");
        private static readonly Type? T_Texture2DShaderProperty = SG?.GetType("UnityEditor.ShaderGraph.Internal.Texture2DShaderProperty");
        private static readonly Type? T_Texture3DShaderProperty = SG?.GetType("UnityEditor.ShaderGraph.Internal.Texture3DShaderProperty");
        private static readonly Type? T_CubemapShaderProperty = SG?.GetType("UnityEditor.ShaderGraph.Internal.CubemapShaderProperty");
        private static readonly Type? T_SamplerStateShaderProperty = SG?.GetType("UnityEditor.ShaderGraph.Internal.SamplerStateShaderProperty");
        private static readonly Type? T_GradientShaderProperty = SG?.GetType("UnityEditor.ShaderGraph.Internal.GradientShaderProperty");
        private static readonly Type? T_BooleanShaderProperty = SG?.GetType("UnityEditor.ShaderGraph.Internal.BooleanShaderProperty");
        private static readonly Type? T_Matrix2ShaderProperty = SG?.GetType("UnityEditor.ShaderGraph.Internal.Matrix2ShaderProperty");
        private static readonly Type? T_Matrix3ShaderProperty = SG?.GetType("UnityEditor.ShaderGraph.Internal.Matrix3ShaderProperty");
        private static readonly Type? T_Matrix4ShaderProperty = SG?.GetType("UnityEditor.ShaderGraph.Internal.Matrix4ShaderProperty");

        // Utility types
        private static readonly Type? T_FileUtilities = SG?.GetType("UnityEditor.ShaderGraph.FileUtilities");
        private static readonly Type? T_GraphUtil = SG?.GetType("UnityEditor.ShaderGraph.GraphUtil");
        private static readonly Type? T_MultiJson = SG?.GetType("UnityEditor.ShaderGraph.Serialization.MultiJson");
        private static readonly Type? T_CategoryData = SG?.GetType("UnityEditor.ShaderGraph.CategoryData");
        private static readonly Type? T_PropertyNode = SG?.GetType("UnityEditor.ShaderGraph.PropertyNode");
        private static readonly Type? T_ShaderGraphImporter = SG?.GetType("UnityEditor.ShaderGraph.ShaderGraphImporter");
        private static readonly Type? T_SubGraphAsset = SG?.GetType("UnityEditor.ShaderGraph.SubGraphAsset");
        private static readonly Type? T_ModificationScope = SG?.GetType("UnityEditor.ShaderGraph.ModificationScope");

        // Enums
        private static readonly Type? T_SlotType = SG?.GetType("UnityEditor.ShaderGraph.SlotType");
        private static readonly Type? T_SlotValueType = SG?.GetType("UnityEditor.ShaderGraph.SlotValueType");
        private static readonly Type? T_ConcreteSlotValueType = SG?.GetType("UnityEditor.ShaderGraph.ConcreteSlotValueType");
        private static readonly Type? T_PropertyType = SG?.GetType("UnityEditor.ShaderGraph.PropertyType");

        // Node types cache (lazy loaded)
        private static Dictionary<string, Type>? _nodeTypesCache;

        private static Dictionary<string, Type> NodeTypesCache
        {
            get
            {
                if (_nodeTypesCache == null)
                {
                    _nodeTypesCache = new Dictionary<string, Type>();
                    if (SG != null && T_AbstractMaterialNode != null)
                    {
                        foreach (var type in SG.GetTypes())
                        {
                            if (type.IsSubclassOf(T_AbstractMaterialNode) && !type.IsAbstract)
                            {
                                _nodeTypesCache[type.Name] = type;
                            }
                        }
                    }
                }
                return _nodeTypesCache;
            }
        }

        // =====================================================================
        // QUERY TOOLS
        // =====================================================================

        [McpPluginTool("shadergraph-list", Title = "List all Shader Graphs")]
        [Description("Returns a list of all ShaderGraph assets in the project with their paths.")]
        public static string ListShaderGraphs()
        {
            return MainThread.Instance.Run(() =>
            {
                var guids = AssetDatabase.FindAssets("t:Shader");
                var result = new List<string>();

                foreach (var guid in guids)
                {
                    var path = AssetDatabase.GUIDToAssetPath(guid);
                    if (path.EndsWith(".shadergraph", StringComparison.OrdinalIgnoreCase))
                    {
                        var shader = AssetDatabase.LoadAssetAtPath<Shader>(path);
                        var name = shader != null ? shader.name : Path.GetFileNameWithoutExtension(path);
                        result.Add($"- {name}: {path}");
                    }
                }

                if (result.Count == 0)
                    return "No ShaderGraph assets found in the project.";

                return $"Found {result.Count} ShaderGraph(s):\n" + string.Join("\n", result);
            });
        }

        [McpPluginTool("shadergraph-get-data", Title = "Get Shader Graph Data")]
        [Description("Get detailed information about a specific ShaderGraph including its nodes, properties, and connections.")]
        public static string GetShaderGraphData(
            [Description("The path to the ShaderGraph asset (e.g., 'Assets/Shaders/MyGraph.shadergraph').")]
            string shaderGraphPath)
        {
            return MainThread.Instance.Run(() =>
            {
                if (!File.Exists(shaderGraphPath))
                    return $"[ERROR] File not found: {shaderGraphPath}";

                var shader = AssetDatabase.LoadAssetAtPath<Shader>(shaderGraphPath);
                if (shader == null)
                    return $"[ERROR] Could not load Shader at: {shaderGraphPath}";

                var sb = new StringBuilder();
                sb.AppendLine($"ShaderGraph: {shader.name}");
                sb.AppendLine($"Path: {shaderGraphPath}");
                sb.AppendLine($"---");

                // Load graph data from file
                var graphData = LoadGraphData(shaderGraphPath);
                if (graphData == null)
                {
                    sb.AppendLine("Note: Could not load internal GraphData. File may be corrupted.");
                    return sb.ToString();
                }

                // Nodes
                var nodes = GetNodes(graphData);
                sb.AppendLine($"\nNodes ({nodes.Count}):");
                foreach (var node in nodes)
                {
                    var name = GetNodeName(node);
                    var type = node.GetType().Name;
                    var pos = GetNodePosition(node);
                    sb.AppendLine($"  - {name} ({type}) at ({pos.x:F0}, {pos.y:F0})");

                    // Show slots
                    var inputSlots = GetInputSlots(node);
                    var outputSlots = GetOutputSlots(node);
                    if (inputSlots.Count > 0)
                        sb.AppendLine($"    Inputs: {string.Join(", ", inputSlots.Select(s => GetSlotDisplayName(s)))}");
                    if (outputSlots.Count > 0)
                        sb.AppendLine($"    Outputs: {string.Join(", ", outputSlots.Select(s => GetSlotDisplayName(s)))}");
                }

                // Properties
                var properties = GetGraphProperties(graphData);
                sb.AppendLine($"\nProperties ({properties.Count}):");
                foreach (var prop in properties)
                {
                    var propName = GetPropertyDisplayName(prop);
                    var refName = GetPropertyReferenceName(prop);
                    var propType = GetPropertyTypeName(prop);
                    sb.AppendLine($"  - {propName} ({propType}) Reference: {refName}");
                }

                // Edges
                var edges = GetEdges(graphData);
                sb.AppendLine($"\nConnections ({edges.Count}):");
                foreach (var edge in edges)
                {
                    var info = GetEdgeInfo(edge);
                    sb.AppendLine($"  - {info}");
                }

                return sb.ToString();
            });
        }

        [McpPluginTool("shadergraph-node-types", Title = "List Node Types")]
        [Description("Returns all available ShaderGraph node types that can be created. Use this before adding nodes to know what types are available.")]
        public static string GetAvailableNodeTypes()
        {
            return MainThread.Instance.Run(() =>
            {
                if (SG == null)
                    return "[ERROR] ShaderGraph Editor assembly not found.";

                var nodeTypes = new List<string>();
                var cache = NodeTypesCache;

                foreach (var kvp in cache.OrderBy(k => k.Key))
                {
                    var type = kvp.Value;
                    var title = GetNodeTitle(type);
                    nodeTypes.Add($"{type.Name} | {title}");
                }

                if (nodeTypes.Count == 0)
                    return "No node types found. Make sure ShaderGraph package is installed.";

                return $"Available ShaderGraph Node Types ({nodeTypes.Count}):\n" + string.Join("\n", nodeTypes);
            });
        }

        [McpPluginTool("shadergraph-list-properties", Title = "List Shader Properties")]
        [Description("Get all exposed properties (uniforms) of a ShaderGraph.")]
        public static string GetShaderGraphProperties(
            [Description("The path to the ShaderGraph asset.")]
            string shaderGraphPath)
        {
            return MainThread.Instance.Run(() =>
            {
                if (!File.Exists(shaderGraphPath))
                    return $"[ERROR] File not found: {shaderGraphPath}";

                var graphData = LoadGraphData(shaderGraphPath);
                if (graphData == null)
                    return $"[ERROR] Could not load GraphData from: {shaderGraphPath}";

                var sb = new StringBuilder();
                var properties = GetGraphProperties(graphData);
                sb.AppendLine($"Properties in '{Path.GetFileNameWithoutExtension(shaderGraphPath)}':");

                if (properties.Count == 0)
                {
                    sb.AppendLine("  (no exposed properties)");
                }
                else
                {
                    foreach (var prop in properties)
                    {
                        var propName = GetPropertyDisplayName(prop);
                        var refName = GetPropertyReferenceName(prop);
                        var propType = GetPropertyTypeName(prop);
                        sb.AppendLine($"  - {propName} ({propType}) Reference: {refName}");
                    }
                }

                return sb.ToString();
            });
        }

        // =====================================================================
        // CREATE TOOLS
        // =====================================================================

        [McpPluginTool("shadergraph-create", Title = "Create Shader Graph")]
        [Description("Create a new ShaderGraph asset. Returns the path of the created asset.")]
        public static string CreateShaderGraph(
            [Description("The name for the new ShaderGraph (without extension).")]
            string graphName,
            [Description("The directory where to create the ShaderGraph (e.g., 'Assets/Shaders'). Leave empty for 'Assets/Shaders'.")]
            string? directory = null,
            [Description("The render pipeline target: 'Universal' (URP), 'HD' (HDRP), or 'BuiltIn'. Default: 'Universal'.")]
            string? target = null,
            [Description("The sub-target type: 'Lit' or 'Unlit'. Default: 'Unlit'.")]
            string? subTarget = null)
        {
            return MainThread.Instance.Run(() =>
            {
                if (string.IsNullOrEmpty(directory))
                    directory = "Assets/Shaders";

                if (!Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                var path = $"{directory}/{graphName}.shadergraph";

                if (AssetDatabase.LoadAssetAtPath<Shader>(path) != null)
                    return $"[ERROR] ShaderGraph already exists at: {path}";

                try
                {
                    var graphData = CreateGraphData(target ?? "Universal", subTarget ?? "Unlit");
                    if (graphData == null)
                        return "[ERROR] Failed to create GraphData. Check that the target/subTarget is valid.";

                    WriteGraphToDisk(path, graphData);
                    AssetDatabase.Refresh();

                    var createdShader = AssetDatabase.LoadAssetAtPath<Shader>(path);
                    if (createdShader != null)
                        return $"[SUCCESS] Created ShaderGraph: {path}";
                    else
                        return $"[ERROR] File created but Shader import failed: {path}";
                }
                catch (Exception ex)
                {
                    return $"[ERROR] Failed to create ShaderGraph: {ex.Message}\n{ex.StackTrace}";
                }
            });
        }

        [McpPluginTool("shadergraph-add-node", Title = "Add Node to Shader Graph")]
        [Description("Add a new node to an existing ShaderGraph. Returns the node GUID for future reference.")]
        public static string AddNode(
            [Description("The path to the ShaderGraph asset.")]
            string shaderGraphPath,
            [Description("The type name of the node (e.g., 'SampleTexture2DNode', 'ColorNode', 'MultiplyNode'). Use shadergraph-node-types to see options.")]
            string nodeTypeName,
            [Description("Optional: X position in the graph canvas.")]
            float? x = null,
            [Description("Optional: Y position in the graph canvas.")]
            float? y = null)
        {
            return MainThread.Instance.Run(() =>
            {
                if (!NodeTypesCache.ContainsKey(nodeTypeName))
                    return $"[ERROR] Unknown node type: {nodeTypeName}. Use shadergraph-node-types to see available types.";

                var graphData = LoadAndPrepareGraph(shaderGraphPath);
                if (graphData == null)
                    return $"[ERROR] Could not load GraphData from: {shaderGraphPath}";

                try
                {
                    var nodeType = NodeTypesCache[nodeTypeName];
                    var node = Activator.CreateInstance(nodeType);
                    if (node == null)
                        return $"[ERROR] Failed to instantiate node of type: {nodeTypeName}";

                    // Set position
                    if (x.HasValue && y.HasValue)
                    {
                        SetNodePosition(node, x.Value, y.Value);
                    }

                    // Add to graph
                    AddNodeToGraph(graphData, node);

                    // Get node GUID
                    var nodeGuid = GetNodeObjectId(node);

                    // Save
                    WriteGraphToDisk(shaderGraphPath, graphData);
                    AssetDatabase.Refresh();

                    var nodeInfo = GetNodeInfo(node);
                    return $"[SUCCESS] Added node '{nodeInfo}' (GUID: {nodeGuid}) to graph.";
                }
                catch (Exception ex)
                {
                    return $"[ERROR] Failed to add node: {ex.Message}";
                }
            });
        }

        [McpPluginTool("shadergraph-connect-nodes", Title = "Connect Nodes")]
        [Description("Connect two nodes in a ShaderGraph by linking an output slot to an input slot.")]
        public static string ConnectNodes(
            [Description("The path to the ShaderGraph asset.")]
            string shaderGraphPath,
            [Description("The GUID of the source node (output).")]
            string fromNodeGuid,
            [Description("The slot ID or name of the output slot on the source node.")]
            string fromSlot,
            [Description("The GUID of the target node (input).")]
            string toNodeGuid,
            [Description("The slot ID or name of the input slot on the target node.")]
            string toSlot)
        {
            return MainThread.Instance.Run(() =>
            {
                var graphData = LoadAndPrepareGraph(shaderGraphPath);
                if (graphData == null)
                    return $"[ERROR] Could not load GraphData from: {shaderGraphPath}";

                try
                {
                    var nodes = GetNodes(graphData);
                    var fromNode = nodes.FirstOrDefault(n => GetNodeObjectId(n) == fromNodeGuid);
                    var toNode = nodes.FirstOrDefault(n => GetNodeObjectId(n) == toNodeGuid);

                    if (fromNode == null)
                        return $"[ERROR] Source node not found with GUID: {fromNodeGuid}";
                    if (toNode == null)
                        return $"[ERROR] Target node not found with GUID: {toNodeGuid}";

                    var outputSlot = FindSlot(fromNode, fromSlot, isOutput: true);
                    var inputSlot = FindSlot(toNode, toSlot, isOutput: false);

                    if (outputSlot == null)
                        return $"[ERROR] Output slot '{fromSlot}' not found on node '{GetNodeName(fromNode)}'. Available: {string.Join(", ", GetOutputSlots(fromNode).Select(s => $"{GetSlotDisplayName(s)}(ID:{GetSlotId(s)})"))}";
                    if (inputSlot == null)
                        return $"[ERROR] Input slot '{toSlot}' not found on node '{GetNodeName(toNode)}'. Available: {string.Join(", ", GetInputSlots(toNode).Select(s => $"{GetSlotDisplayName(s)}(ID:{GetSlotId(s)})"))}";

                    var outputSlotRef = CreateSlotReference(fromNode, GetSlotId(outputSlot));
                    var inputSlotRef = CreateSlotReference(toNode, GetSlotId(inputSlot));

                    ConnectSlots(graphData, outputSlotRef, inputSlotRef);

                    WriteGraphToDisk(shaderGraphPath, graphData);
                    AssetDatabase.Refresh();

                    return $"[SUCCESS] Connected {GetNodeName(fromNode)}.{GetSlotDisplayName(outputSlot)} -> {GetNodeName(toNode)}.{GetSlotDisplayName(inputSlot)}";
                }
                catch (Exception ex)
                {
                    return $"[ERROR] Failed to connect nodes: {ex.Message}";
                }
            });
        }

        [McpPluginTool("shadergraph-set-node-property", Title = "Set Node Property")]
        [Description("Set a property value on a node in the ShaderGraph.")]
        public static string SetNodeProperty(
            [Description("The path to the ShaderGraph asset.")]
            string shaderGraphPath,
            [Description("The GUID of the node to modify.")]
            string nodeGuid,
            [Description("The property name to set (e.g., 'color', 'texture', 'textureType').")]
            string propertyName,
            [Description("The value to set. For colors use 'r,g,b,a' format. For enums use the name.")]
            string value)
        {
            return MainThread.Instance.Run(() =>
            {
                var graphData = LoadAndPrepareGraph(shaderGraphPath);
                if (graphData == null)
                    return $"[ERROR] Could not load GraphData from: {shaderGraphPath}";

                try
                {
                    var nodes = GetNodes(graphData);
                    var node = nodes.FirstOrDefault(n => GetNodeObjectId(n) == nodeGuid);
                    if (node == null)
                        return $"[ERROR] Node not found with GUID: {nodeGuid}";

                    // Find the property/field on the node
                    var prop = node.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);
                    var field = node.GetType().GetField(propertyName, BindingFlags.Public | BindingFlags.Instance | BindingFlags.NonPublic);

                    if (prop != null)
                    {
                        var convertedValue = ConvertValue(value, prop.PropertyType);
                        prop.SetValue(node, convertedValue);
                    }
                    else if (field != null)
                    {
                        var convertedValue = ConvertValue(value, field.FieldType);
                        field.SetValue(node, convertedValue);
                    }
                    else
                    {
                        return $"[ERROR] Property '{propertyName}' not found on node type '{node.GetType().Name}'. Available: {string.Join(", ", node.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance).Select(p => p.Name))}";
                    }

                    // Mark node as dirty
                    DirtyNode(node);

                    WriteGraphToDisk(shaderGraphPath, graphData);
                    AssetDatabase.Refresh();

                    return $"[SUCCESS] Set {propertyName} = {value} on node {GetNodeName(node)}";
                }
                catch (Exception ex)
                {
                    return $"[ERROR] Failed to set property: {ex.Message}";
                }
            });
        }

        [McpPluginTool("shadergraph-add-property", Title = "Add Property to Shader Graph")]
        [Description("Add a new exposed property (uniform variable) to the ShaderGraph.")]
        public static string AddProperty(
            [Description("The path to the ShaderGraph asset.")]
            string shaderGraphPath,
            [Description("The reference name for the property (e.g., '_MainColor', '_MainTexture').")]
            string referenceName,
            [Description("The type: 'Color', 'Float', 'Vector2', 'Vector3', 'Vector4', 'Texture2D', 'Texture3D', 'Cubemap', 'Boolean', 'Gradient', 'SamplerState', 'Matrix2', 'Matrix3', 'Matrix4'.")]
            string propertyType,
            [Description("The display name shown in the Inspector. Defaults to referenceName without underscore.")]
            string? displayName = null)
        {
            return MainThread.Instance.Run(() =>
            {
                var graphData = LoadAndPrepareGraph(shaderGraphPath);
                if (graphData == null)
                    return $"[ERROR] Could not load GraphData from: {shaderGraphPath}";

                if (displayName == null)
                    displayName = referenceName.StartsWith("_") ? referenceName.Substring(1) : referenceName;

                try
                {
                    var prop = CreateShaderProperty(propertyType, referenceName, displayName);
                    if (prop == null)
                        return $"[ERROR] Unknown property type: {propertyType}. Valid types: Color, Float, Vector2, Vector3, Vector4, Texture2D, Texture3D, Cubemap, Boolean, Gradient, SamplerState, Matrix2, Matrix3, Matrix4";

                    AddPropertyToGraph(graphData, prop);

                    WriteGraphToDisk(shaderGraphPath, graphData);
                    AssetDatabase.Refresh();

                    return $"[SUCCESS] Added property '{displayName}' ({propertyType}) with reference '{referenceName}' to graph.";
                }
                catch (Exception ex)
                {
                    return $"[ERROR] Failed to add property: {ex.Message}";
                }
            });
        }

        // =====================================================================
        // DELETE TOOLS
        // =====================================================================

        [McpPluginTool("shadergraph-delete-node", Title = "Delete Node")]
        [Description("Remove a node from the ShaderGraph by its GUID.")]
        public static string DeleteNode(
            [Description("The path to the ShaderGraph asset.")]
            string shaderGraphPath,
            [Description("The GUID of the node to remove.")]
            string nodeGuid)
        {
            return MainThread.Instance.Run(() =>
            {
                var graphData = LoadAndPrepareGraph(shaderGraphPath);
                if (graphData == null)
                    return $"[ERROR] Could not load GraphData from: {shaderGraphPath}";

                try
                {
                    var nodes = GetNodes(graphData);
                    var node = nodes.FirstOrDefault(n => GetNodeObjectId(n) == nodeGuid);
                    if (node == null)
                        return $"[ERROR] Node not found with GUID: {nodeGuid}";

                    // Check if node can be deleted (output node cannot be deleted)
                    if (!CanDeleteNode(node))
                        return $"[ERROR] Cannot delete node '{GetNodeName(node)}' - it is the output/master node.";

                    RemoveNodeFromGraph(graphData, node);

                    WriteGraphToDisk(shaderGraphPath, graphData);
                    AssetDatabase.Refresh();

                    return $"[SUCCESS] Deleted node with GUID: {nodeGuid}";
                }
                catch (Exception ex)
                {
                    return $"[ERROR] Failed to delete node: {ex.Message}";
                }
            });
        }

        [McpPluginTool("shadergraph-delete", Title = "Delete Shader Graph")]
        [Description("Delete a ShaderGraph asset from the project.")]
        public static string DeleteShaderGraph(
            [Description("The path to the ShaderGraph asset to delete.")]
            string shaderGraphPath)
        {
            return MainThread.Instance.Run(() =>
            {
                if (!File.Exists(shaderGraphPath))
                    return $"[ERROR] File not found: {shaderGraphPath}";

                try
                {
                    AssetDatabase.DeleteAsset(shaderGraphPath);
                    AssetDatabase.SaveAssets();
                    return $"[SUCCESS] Deleted ShaderGraph: {shaderGraphPath}";
                }
                catch (Exception ex)
                {
                    return $"[ERROR] Failed to delete ShaderGraph: {ex.Message}";
                }
            });
        }

        [McpPluginTool("shadergraph-delete-property", Title = "Delete Property")]
        [Description("Remove a property from the ShaderGraph by its reference name.")]
        public static string DeleteProperty(
            [Description("The path to the ShaderGraph asset.")]
            string shaderGraphPath,
            [Description("The reference name of the property to remove (e.g., '_MainColor').")]
            string referenceName)
        {
            return MainThread.Instance.Run(() =>
            {
                var graphData = LoadAndPrepareGraph(shaderGraphPath);
                if (graphData == null)
                    return $"[ERROR] Could not load GraphData from: {shaderGraphPath}";

                try
                {
                    var properties = GetGraphProperties(graphData);
                    var prop = properties.FirstOrDefault(p => GetPropertyReferenceName(p) == referenceName);
                    if (prop == null)
                        return $"[ERROR] Property '{referenceName}' not found. Available: {string.Join(", ", properties.Select(p => GetPropertyReferenceName(p)))}";

                    RemovePropertyFromGraph(graphData, prop);

                    WriteGraphToDisk(shaderGraphPath, graphData);
                    AssetDatabase.Refresh();

                    return $"[SUCCESS] Deleted property '{referenceName}' from graph.";
                }
                catch (Exception ex)
                {
                    return $"[ERROR] Failed to delete property: {ex.Message}";
                }
            });
        }

        // =====================================================================
        // BUILD TOOL
        // =====================================================================

        [McpPluginTool("shadergraph-compile-preview", Title = "Compile Shader Graph Preview")]
        [Description("Check if the ShaderGraph compiles successfully and report any errors.")]
        public static string CompilePreview(
            [Description("The path to the ShaderGraph asset.")]
            string shaderGraphPath)
        {
            return MainThread.Instance.Run(() =>
            {
                var shader = AssetDatabase.LoadAssetAtPath<Shader>(shaderGraphPath);
                if (shader == null)
                    return $"[ERROR] ShaderGraph not found at path: {shaderGraphPath}";

                var messages = ShaderUtil.GetShaderMessages(shader);
                if (messages.Length > 0)
                {
                    var errorList = string.Join("\n", messages.Select(m => m.message));
                    return $"[ERROR] Shader compilation errors:\n{errorList}";
                }

                // Check for output node
                var graphData = LoadGraphData(shaderGraphPath);
                if (graphData != null)
                {
                    var outputNode = GetOutputNode(graphData);
                    if (outputNode == null)
                        return "[WARNING] No output/master node found in graph.";

                    var nodes = GetNodes(graphData);
                    return $"[SUCCESS] ShaderGraph '{shader.name}' compiled successfully.\n  Nodes: {nodes.Count}";
                }

                return $"[SUCCESS] ShaderGraph '{shader.name}' compiled successfully.";
            });
        }

        // =====================================================================
        // CONVERSION TOOLS
        // =====================================================================

        [McpPluginTool("shadergraph-from-material", Title = "Create Shader Graph from Material")]
        [Description("Create a new ShaderGraph based on a material's shader configuration.")]
        public static string CreateFromMaterial(
            [Description("The path to the source Material asset.")]
            string materialPath,
            [Description("The directory where to create the new ShaderGraph.")]
            string outputDirectory)
        {
            return MainThread.Instance.Run(() =>
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
                if (material == null)
                    return $"[ERROR] Material not found at path: {materialPath}";

                var shader = material.shader;
                if (shader == null)
                    return $"[ERROR] Material has no shader assigned.";

                var graphName = $"{shader.name.Replace("Hidden/", "").Replace("/", "_")}_FromMaterial";

                try
                {
                    if (!Directory.Exists(outputDirectory))
                        Directory.CreateDirectory(outputDirectory);

                    var path = $"{outputDirectory}/{graphName}.shadergraph";

                    var graphData = CreateGraphData("Universal", "Unlit");
                    if (graphData == null)
                        return "[ERROR] Failed to create GraphData.";

                    // Add a color property matching the material's color
                    var colorProp = CreateShaderProperty("Color", "_Color", "Color");
                    if (colorProp != null)
                    {
                        SetPropertyValue(colorProp, "value", material.color);
                        AddPropertyToGraph(graphData, colorProp);
                    }

                    WriteGraphToDisk(path, graphData);
                    AssetDatabase.Refresh();

                    return $"[SUCCESS] Created ShaderGraph '{graphName}' at {path}\n  Note: Basic conversion from material. Manual refinement may be needed.";
                }
                catch (Exception ex)
                {
                    return $"[ERROR] Failed to create ShaderGraph from material: {ex.Message}";
                }
            });
        }

        // =====================================================================
        // INTERNAL HELPER METHODS
        // =====================================================================

        // --- GraphData creation and loading ---

        private static object? CreateGraphData(string target, string subTarget)
        {
            if (T_GraphData == null) return null;

            var graphData = Activator.CreateInstance(T_GraphData);
            if (graphData == null) return null;

            // AddContexts()
            var addContexts = T_GraphData.GetMethod("AddContexts", BindingFlags.Public | BindingFlags.Instance);
            addContexts?.Invoke(graphData, null);

            // InitializeOutputs(targets, blocks) - SKIP
            // This method requires internal types (Target[], BlockFieldDescriptor[]) that
            // can't be created via reflection easily. The method returns early if targets
            // is null, and the graph works fine without explicit target initialization.
            // The target can be configured later in the ShaderGraph editor.

            // AddCategory(CategoryData.DefaultCategory())
            var addCategory = T_GraphData.GetMethod("AddCategory", BindingFlags.Public | BindingFlags.Instance);
            if (addCategory != null && T_CategoryData != null)
            {
                var defaultCategory = T_CategoryData.GetMethod("DefaultCategory", BindingFlags.Public | BindingFlags.Static);
                if (defaultCategory != null)
                {
                    var category = defaultCategory.Invoke(null, null);
                    addCategory.Invoke(graphData, new[] { category });
                }
            }

            return graphData;
        }

        private static Type? FindTargetType(string target)
        {
            if (SG == null) return null;
            var typeName = target.ToLower() switch
            {
                "universal" or "urp" => "UnityEditor.ShaderGraph.UniversalSubTarget",
                "hd" or "hdrp" => "UnityEditor.ShaderGraph.HDLitSubTarget",
                "builtin" or "built-in" => "UnityEditor.ShaderGraph.BuiltInTarget",
                _ => null
            };
            return typeName != null ? SG.GetType(typeName) : null;
        }

        private static object? LoadGraphData(string path)
        {
            if (T_GraphData == null) return null;
            if (!File.Exists(path)) return null;

            try
            {
                var graphData = Activator.CreateInstance(T_GraphData);
                if (graphData == null) return null;

                // Read JSON from file
                var json = File.ReadAllText(path);

                // Use OnAfterDeserialize to load from JSON
                var onAfterDeserialize = T_GraphData.GetMethod("OnAfterDeserialize", BindingFlags.Public | BindingFlags.Instance);
                if (onAfterDeserialize != null)
                {
                    // The method takes a string parameter in some versions
                    var parameters = onAfterDeserialize.GetParameters();
                    if (parameters.Length == 1 && parameters[0].ParameterType == typeof(string))
                    {
                        onAfterDeserialize.Invoke(graphData, new object[] { json });
                    }
                    else if (parameters.Length == 0)
                    {
                        onAfterDeserialize.Invoke(graphData, null);
                    }
                }

                return graphData;
            }
            catch (Exception ex)
            {
                Debug.LogError($"Failed to load GraphData: {ex.Message}");
                return null;
            }
        }

        private static object? LoadAndPrepareGraph(string path)
        {
            var graphData = LoadGraphData(path);
            if (graphData == null) return null;

            // AddContexts if not already present
            var addContexts = T_GraphData?.GetMethod("AddContexts", BindingFlags.Public | BindingFlags.Instance);
            if (addContexts != null)
            {
                try
                {
                    addContexts.Invoke(graphData, null);
                }
                catch
                {
                    // Contexts may already exist
                }
            }

            return graphData;
        }

        private static void WriteGraphToDisk(string path, object graphData)
        {
            if (T_FileUtilities == null)
            {
                // Fallback: write JSON manually
                var json = SerializeGraphData(graphData);
                File.WriteAllText(path, json);
                return;
            }

            var writeMethod = T_FileUtilities.GetMethod("WriteShaderGraphToDisk", BindingFlags.Public | BindingFlags.Static);
            if (writeMethod != null)
            {
                writeMethod.Invoke(null, new object[] { path, graphData });
            }
            else
            {
                // Fallback
                var json = SerializeGraphData(graphData);
                File.WriteAllText(path, json);
            }
        }

        private static string SerializeGraphData(object graphData)
        {
            if (T_MultiJson != null)
            {
                var serializeMethod = T_MultiJson.GetMethod("Serialize", BindingFlags.Public | BindingFlags.Static);
                if (serializeMethod != null)
                {
                    var result = serializeMethod.Invoke(null, new object[] { graphData });
                    return result?.ToString() ?? "{}";
                }
            }

            // Fallback: use Unity's JsonUtility (won't be perfect but better than nothing)
            return JsonUtility.ToJson(graphData, true);
        }

        // --- Node operations ---

        private static List<object> GetNodes(object graphData)
        {
            var nodes = new List<object>();
            if (T_GraphData == null || T_AbstractMaterialNode == null) return nodes;

            try
            {
                var getNodes = T_GraphData.GetMethod("GetNodes", BindingFlags.Public | BindingFlags.Instance);
                if (getNodes != null)
                {
                    var generic = getNodes.MakeGenericMethod(T_AbstractMaterialNode);
                    var result = generic.Invoke(graphData, null);
                    if (result is IEnumerable enumerable)
                    {
                        foreach (var item in enumerable)
                        {
                            if (item != null) nodes.Add(item);
                        }
                    }
                }
            }
            catch { }

            return nodes;
        }

        private static void AddNodeToGraph(object graphData, object node)
        {
            var addNode = T_GraphData?.GetMethod("AddNode", BindingFlags.Public | BindingFlags.Instance);
            addNode?.Invoke(graphData, new object[] { node });
        }

        private static void RemoveNodeFromGraph(object graphData, object node)
        {
            var removeNode = T_GraphData?.GetMethod("RemoveNode", BindingFlags.Public | BindingFlags.Instance);
            removeNode?.Invoke(graphData, new object[] { node });
        }

        private static string GetNodeName(object node)
        {
            try
            {
                var nameProp = node.GetType().GetProperty("name", BindingFlags.Public | BindingFlags.Instance);
                return nameProp?.GetValue(node)?.ToString() ?? node.GetType().Name;
            }
            catch { return node.GetType().Name; }
        }

        private static string GetNodeObjectId(object node)
        {
            try
            {
                var objectIdProp = node.GetType().GetProperty("objectId", BindingFlags.Public | BindingFlags.Instance);
                return objectIdProp?.GetValue(node)?.ToString() ?? "unknown";
            }
            catch { return "unknown"; }
        }

        private static string GetNodeTitle(Type nodeType)
        {
            try
            {
                var titleAttrType = SG?.GetType("UnityEditor.ShaderGraph.TitleAttribute");
                if (titleAttrType != null)
                {
                    var titleAttr = nodeType.GetCustomAttributes(titleAttrType, false).FirstOrDefault();
                    if (titleAttr != null)
                    {
                        var titleField = titleAttrType.GetField("title");
                        var titles = titleField?.GetValue(titleAttr) as string[];
                        if (titles != null && titles.Length > 0)
                            return string.Join(" / ", titles);
                    }
                }
            }
            catch { }

            return nodeType.Name;
        }

        private static string GetNodeInfo(object node)
        {
            return $"{GetNodeName(node)} ({node.GetType().Name})";
        }

        private static Vector2 GetNodePosition(object node)
        {
            try
            {
                var drawStateProp = node.GetType().GetProperty("drawState", BindingFlags.Public | BindingFlags.Instance);
                if (drawStateProp != null)
                {
                    var drawState = drawStateProp.GetValue(node);
                    if (drawState != null)
                    {
                        var positionProp = drawState.GetType().GetProperty("position");
                        if (positionProp != null)
                        {
                            var rect = (Rect)positionProp.GetValue(drawState)!;
                            return new Vector2(rect.x, rect.y);
                        }
                    }
                }
            }
            catch { }
            return Vector2.zero;
        }

        private static void SetNodePosition(object node, float x, float y)
        {
            try
            {
                var drawStateProp = node.GetType().GetProperty("drawState", BindingFlags.Public | BindingFlags.Instance);
                if (drawStateProp != null)
                {
                    var drawState = drawStateProp.GetValue(node);
                    if (drawState != null)
                    {
                        var positionProp = drawState.GetType().GetProperty("position");
                        if (positionProp != null)
                        {
                            var rect = new Rect(x, y, 200, 150);
                            positionProp.SetValue(drawState, rect);
                        }
                    }
                }
            }
            catch { }
        }

        private static bool CanDeleteNode(object node)
        {
            try
            {
                var canDeleteProp = node.GetType().GetProperty("canDeleteNode", BindingFlags.Public | BindingFlags.Instance);
                return (bool)(canDeleteProp?.GetValue(node) ?? true);
            }
            catch { return true; }
        }

        private static void DirtyNode(object node)
        {
            try
            {
                var dirtyMethod = node.GetType().GetMethod("Dirty", BindingFlags.Public | BindingFlags.Instance);
                if (dirtyMethod != null && T_ModificationScope != null)
                {
                    var graphScope = Enum.Parse(T_ModificationScope, "Graph");
                    dirtyMethod.Invoke(node, new object[] { graphScope });
                }
            }
            catch { }
        }

        // --- Slot operations ---

        private static List<object> GetInputSlots(object node)
        {
            var slots = new List<object>();
            try
            {
                var method = node.GetType().GetMethod("GetInputSlots", BindingFlags.Public | BindingFlags.Instance);
                if (method != null && T_MaterialSlot != null)
                {
                    var generic = method.MakeGenericMethod(T_MaterialSlot);
                    var listType = typeof(List<>).MakeGenericType(T_MaterialSlot);
                    var list = Activator.CreateInstance(listType);
                    generic.Invoke(node, new object[] { list });
                    if (list is IEnumerable enumerable)
                    {
                        foreach (var item in enumerable)
                        {
                            if (item != null) slots.Add(item);
                        }
                    }
                }
            }
            catch { }
            return slots;
        }

        private static List<object> GetOutputSlots(object node)
        {
            var slots = new List<object>();
            try
            {
                var method = node.GetType().GetMethod("GetOutputSlots", BindingFlags.Public | BindingFlags.Instance);
                if (method != null && T_MaterialSlot != null)
                {
                    var generic = method.MakeGenericMethod(T_MaterialSlot);
                    var listType = typeof(List<>).MakeGenericType(T_MaterialSlot);
                    var list = Activator.CreateInstance(listType);
                    generic.Invoke(node, new object[] { list });
                    if (list is IEnumerable enumerable)
                    {
                        foreach (var item in enumerable)
                        {
                            if (item != null) slots.Add(item);
                        }
                    }
                }
            }
            catch { }
            return slots;
        }

        private static object? FindSlot(object node, string slotIdentifier, bool isOutput)
        {
            var slots = isOutput ? GetOutputSlots(node) : GetInputSlots(node);

            // Try by ID first
            if (int.TryParse(slotIdentifier, out int slotId))
            {
                var slot = slots.FirstOrDefault(s => GetSlotId(s) == slotId);
                if (slot != null) return slot;
            }

            // Try by display name
            var byName = slots.FirstOrDefault(s => GetSlotDisplayName(s).Equals(slotIdentifier, StringComparison.OrdinalIgnoreCase));
            if (byName != null) return byName;

            // Try by shader output name
            var byShaderName = slots.FirstOrDefault(s => GetSlotShaderName(s).Equals(slotIdentifier, StringComparison.OrdinalIgnoreCase));
            return byShaderName;
        }

        private static int GetSlotId(object slot)
        {
            try
            {
                var idProp = slot.GetType().GetProperty("id", BindingFlags.Public | BindingFlags.Instance);
                return (int)(idProp?.GetValue(slot) ?? -1);
            }
            catch { return -1; }
        }

        private static string GetSlotDisplayName(object slot)
        {
            try
            {
                var nameProp = slot.GetType().GetProperty("displayName", BindingFlags.Public | BindingFlags.Instance);
                return nameProp?.GetValue(slot)?.ToString() ?? "Unknown";
            }
            catch { return "Unknown"; }
        }

        private static string GetSlotShaderName(object slot)
        {
            try
            {
                var nameProp = slot.GetType().GetProperty("shaderOutputName", BindingFlags.Public | BindingFlags.Instance);
                return nameProp?.GetValue(slot)?.ToString() ?? "";
            }
            catch { return ""; }
        }

        // --- Edge operations ---

        private static List<object> GetEdges(object graphData)
        {
            var edges = new List<object>();
            try
            {
                var edgesProp = T_GraphData?.GetProperty("edges", BindingFlags.Public | BindingFlags.Instance);
                if (edgesProp != null)
                {
                    var value = edgesProp.GetValue(graphData);
                    if (value is IEnumerable enumerable)
                    {
                        foreach (var item in enumerable)
                        {
                            if (item != null) edges.Add(item);
                        }
                    }
                }
            }
            catch { }
            return edges;
        }

        private static object? CreateSlotReference(object node, int slotId)
        {
            if (T_SlotReference == null) return null;
            try
            {
                // SlotReference has a constructor that takes (AbstractMaterialNode, int)
                var constructors = T_SlotReference.GetConstructors(BindingFlags.Public | BindingFlags.Instance);
                foreach (var ctor in constructors)
                {
                    var parameters = ctor.GetParameters();
                    if (parameters.Length == 2 && parameters[0].ParameterType == T_AbstractMaterialNode && parameters[1].ParameterType == typeof(int))
                    {
                        return ctor.Invoke(new object[] { node, slotId });
                    }
                }
            }
            catch { }
            return null;
        }

        private static void ConnectSlots(object graphData, object outputSlotRef, object inputSlotRef)
        {
            var connectMethod = T_GraphData?.GetMethod("Connect", BindingFlags.Public | BindingFlags.Instance);
            if (connectMethod != null)
            {
                connectMethod.Invoke(graphData, new object[] { outputSlotRef, inputSlotRef });
            }
            else
            {
                // Fallback: ConnectNoValidate
                var connectNoValidate = T_GraphData?.GetMethod("ConnectNoValidate", BindingFlags.Public | BindingFlags.Instance);
                connectNoValidate?.Invoke(graphData, new object[] { outputSlotRef, inputSlotRef, false });
            }
        }

        private static string GetEdgeInfo(object edge)
        {
            try
            {
                var outputSlotProp = edge.GetType().GetProperty("outputSlot", BindingFlags.Public | BindingFlags.Instance);
                var inputSlotProp = edge.GetType().GetProperty("inputSlot", BindingFlags.Public | BindingFlags.Instance);

                var outputSlot = outputSlotProp?.GetValue(edge);
                var inputSlot = inputSlotProp?.GetValue(edge);

                var outputNode = GetSlotReferenceNode(outputSlot);
                var inputNode = GetSlotReferenceNode(inputSlot);
                var outputSlotId = GetSlotReferenceSlotId(outputSlot);
                var inputSlotId = GetSlotReferenceSlotId(inputSlot);

                return $"{GetNodeName(outputNode)}[slot:{outputSlotId}] -> {GetNodeName(inputNode)}[slot:{inputSlotId}]";
            }
            catch { return "Unknown edge"; }
        }

        private static object? GetSlotReferenceNode(object? slotRef)
        {
            if (slotRef == null) return null;
            try
            {
                var nodeProp = slotRef.GetType().GetProperty("node", BindingFlags.Public | BindingFlags.Instance);
                return nodeProp?.GetValue(slotRef);
            }
            catch { return null; }
        }

        private static int GetSlotReferenceSlotId(object? slotRef)
        {
            if (slotRef == null) return -1;
            try
            {
                var slotIdProp = slotRef.GetType().GetProperty("slotId", BindingFlags.Public | BindingFlags.Instance);
                return (int)(slotIdProp?.GetValue(slotRef) ?? -1);
            }
            catch { return -1; }
        }

        // --- Property operations ---

        private static List<object> GetGraphProperties(object graphData)
        {
            var properties = new List<object>();
            try
            {
                var prop = T_GraphData?.GetProperty("properties", BindingFlags.Public | BindingFlags.Instance);
                if (prop != null)
                {
                    var value = prop.GetValue(graphData);
                    if (value is IEnumerable enumerable)
                    {
                        foreach (var item in enumerable)
                        {
                            if (item != null) properties.Add(item);
                        }
                    }
                }
            }
            catch { }
            return properties;
        }

        private static object? CreateShaderProperty(string type, string referenceName, string displayName)
        {
            var propertyType = type.ToLower() switch
            {
                "color" => T_ColorShaderProperty,
                "float" or "vector1" => T_Vector1ShaderProperty,
                "vector2" => T_Vector2ShaderProperty,
                "vector3" => T_Vector3ShaderProperty,
                "vector4" => T_Vector4ShaderProperty,
                "texture2d" => T_Texture2DShaderProperty,
                "texture3d" => T_Texture3DShaderProperty,
                "cubemap" => T_CubemapShaderProperty,
                "samplerstate" => T_SamplerStateShaderProperty,
                "gradient" => T_GradientShaderProperty,
                "boolean" or "bool" => T_BooleanShaderProperty,
                "matrix2" => T_Matrix2ShaderProperty,
                "matrix3" => T_Matrix3ShaderProperty,
                "matrix4" => T_Matrix4ShaderProperty,
                _ => null
            };

            if (propertyType == null) return null;

            var prop = Activator.CreateInstance(propertyType);
            if (prop == null) return null;

            // Set common properties
            SetPropertyValue(prop, "displayName", displayName);
            SetPropertyValue(prop, "referenceName", referenceName);
            SetPropertyValue(prop, "generatePropertyBlock", true);

            return prop;
        }

        private static void SetPropertyValue(object obj, string propertyName, object? value)
        {
            if (value == null) return;
            var prop = obj.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
            prop?.SetValue(obj, value);
        }

        private static void AddPropertyToGraph(object graphData, object property)
        {
            // Try AddGraphInputNoSanitization
            var addMethod = T_GraphData?.GetMethod("AddGraphInputNoSanitization", BindingFlags.Public | BindingFlags.Instance);
            if (addMethod != null)
            {
                var parameters = addMethod.GetParameters();
                if (parameters.Length == 1)
                {
                    addMethod.Invoke(graphData, new object[] { property });
                }
                else if (parameters.Length >= 2)
                {
                    addMethod.Invoke(graphData, new object[] { property, -1 });
                }
            }
        }

        private static void RemovePropertyFromGraph(object graphData, object property)
        {
            var removeMethod = T_GraphData?.GetMethod("RemoveGraphInput", BindingFlags.Public | BindingFlags.Instance);
            removeMethod?.Invoke(graphData, new object[] { property });
        }

        private static string GetPropertyDisplayName(object prop)
        {
            try
            {
                var nameProp = prop.GetType().GetProperty("displayName", BindingFlags.Public | BindingFlags.Instance);
                return nameProp?.GetValue(prop)?.ToString() ?? "Unknown";
            }
            catch { return "Unknown"; }
        }

        private static string GetPropertyReferenceName(object prop)
        {
            try
            {
                var nameProp = prop.GetType().GetProperty("referenceName", BindingFlags.Public | BindingFlags.Instance);
                return nameProp?.GetValue(prop)?.ToString() ?? "Unknown";
            }
            catch { return "Unknown"; }
        }

        private static string GetPropertyTypeName(object prop)
        {
            try
            {
                var typeProp = prop.GetType().GetProperty("propertyType", BindingFlags.Public | BindingFlags.Instance);
                return typeProp?.GetValue(prop)?.ToString() ?? prop.GetType().Name;
            }
            catch { return prop.GetType().Name; }
        }

        // --- Output node ---

        private static object? GetOutputNode(object graphData)
        {
            try
            {
                var outputProp = T_GraphData?.GetProperty("outputNode", BindingFlags.Public | BindingFlags.Instance);
                return outputProp?.GetValue(graphData);
            }
            catch { return null; }
        }

        // --- Value conversion ---

        private static object? ConvertValue(string value, Type targetType)
        {
            if (targetType == typeof(string)) return value;
            if (targetType == typeof(int)) return int.Parse(value);
            if (targetType == typeof(float)) return float.Parse(value);
            if (targetType == typeof(bool)) return bool.Parse(value);
            if (targetType == typeof(double)) return double.Parse(value);

            if (targetType == typeof(Color))
            {
                var parts = value.Split(',');
                if (parts.Length >= 3)
                {
                    var r = float.Parse(parts[0]);
                    var g = float.Parse(parts[1]);
                    var b = float.Parse(parts[2]);
                    var a = parts.Length > 3 ? float.Parse(parts[3]) : 1f;
                    return new Color(r, g, b, a);
                }
            }

            if (targetType == typeof(Vector2))
            {
                var parts = value.Split(',');
                if (parts.Length >= 2)
                    return new Vector2(float.Parse(parts[0]), float.Parse(parts[1]));
            }

            if (targetType == typeof(Vector3))
            {
                var parts = value.Split(',');
                if (parts.Length >= 3)
                    return new Vector3(float.Parse(parts[0]), float.Parse(parts[1]), float.Parse(parts[2]));
            }

            if (targetType == typeof(Vector4))
            {
                var parts = value.Split(',');
                if (parts.Length >= 4)
                    return new Vector4(float.Parse(parts[0]), float.Parse(parts[1]), float.Parse(parts[2]), float.Parse(parts[3]));
            }

            if (targetType.IsEnum)
            {
                return Enum.Parse(targetType, value, true);
            }

            if (targetType == typeof(Texture2D))
            {
                return AssetDatabase.LoadAssetAtPath<Texture2D>(value);
            }

            return value;
        }
    }
}
