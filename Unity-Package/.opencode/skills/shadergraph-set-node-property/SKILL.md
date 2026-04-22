---
name: shadergraph-set-node-property
description: Set a property value on a node in the ShaderGraph.
---

# Set Node Property

## How to Call

```bash
unity-mcp-cli run-tool shadergraph-set-node-property --input '{
  "shaderGraphPath": "string_value",
  "nodeGuid": "string_value",
  "propertyName": "string_value",
  "value": "string_value"
}'
```

> For complex input (multi-line strings, code), save the JSON to a file and use:
> ```bash
> unity-mcp-cli run-tool shadergraph-set-node-property --input-file args.json
> ```
>
> Or pipe via stdin (recommended):
> ```bash
> unity-mcp-cli run-tool shadergraph-set-node-property --input-file - <<'EOF'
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
| `nodeGuid` | `string` | Yes | The GUID of the node to modify. |
| `propertyName` | `string` | Yes | The property name to set (e.g., 'color', 'texture', 'textureType'). |
| `value` | `string` | Yes | The value to set. For colors use 'r,g,b,a' format. For enums use the name. |

### Input JSON Schema

```json
{
  "type": "object",
  "properties": {
    "shaderGraphPath": {
      "type": "string"
    },
    "nodeGuid": {
      "type": "string"
    },
    "propertyName": {
      "type": "string"
    },
    "value": {
      "type": "string"
    }
  },
  "required": [
    "shaderGraphPath",
    "nodeGuid",
    "propertyName",
    "value"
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

