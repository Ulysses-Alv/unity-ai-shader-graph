---
name: shadergraph-add-node
description: Add a new node to an existing ShaderGraph. Returns the node GUID for future reference.
---

# Add Node to Shader Graph

## How to Call

```bash
unity-mcp-cli run-tool shadergraph-add-node --input '{
  "shaderGraphPath": "string_value",
  "nodeTypeName": "string_value",
  "x": "string_value",
  "y": "string_value"
}'
```

> For complex input (multi-line strings, code), save the JSON to a file and use:
> ```bash
> unity-mcp-cli run-tool shadergraph-add-node --input-file args.json
> ```
>
> Or pipe via stdin (recommended):
> ```bash
> unity-mcp-cli run-tool shadergraph-add-node --input-file - <<'EOF'
> {"param": "value"}
> EOF
> ```


### Troubleshooting

If `unity-mcp-cli` is not found, either install it globally (`npm install -g unity-mcp-cli`) or use `npx unity-mcp-cli` instead.
Read the /unity-initial-setup skill for detailed installation instructions.

## Input

| Name | Type | Required | Description |
|------|------|----------|-------------|
| `shaderGraphPath` | `string` | Yes | The path to the ShaderGraph asset. |
| `nodeTypeName` | `string` | Yes | The type name of the node (e.g., 'SampleTexture2DNode', 'ColorNode', 'MultiplyNode'). Use shadergraph-node-types to see options. |
| `x` | `any` | No | Optional: X position in the graph canvas. |
| `y` | `any` | No | Optional: Y position in the graph canvas. |

### Input JSON Schema

```json
{
  "type": "object",
  "properties": {
    "shaderGraphPath": {
      "type": "string"
    },
    "nodeTypeName": {
      "type": "string"
    },
    "x": {
      "$ref": "#/$defs/System.Single"
    },
    "y": {
      "$ref": "#/$defs/System.Single"
    }
  },
  "$defs": {
    "System.Single": {
      "type": "number"
    }
  },
  "required": [
    "shaderGraphPath",
    "nodeTypeName"
  ]
}
```

## Output

### Output JSON Schema

```json
{
  "type": "object",
  "properties": {
    "result": {
      "type": "string"
    }
  },
  "required": [
    "result"
  ]
}
```

