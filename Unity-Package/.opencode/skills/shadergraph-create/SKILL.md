---
name: shadergraph-create
description: Create a new ShaderGraph asset. Returns the path of the created asset.
---

# Create Shader Graph

## How to Call

```bash
unity-mcp-cli run-tool shadergraph-create --input '{
  "graphName": "string_value",
  "directory": "string_value",
  "target": "string_value",
  "subTarget": "string_value"
}'
```

> For complex input (multi-line strings, code), save the JSON to a file and use:
> ```bash
> unity-mcp-cli run-tool shadergraph-create --input-file args.json
> ```
>
> Or pipe via stdin (recommended):
> ```bash
> unity-mcp-cli run-tool shadergraph-create --input-file - <<'EOF'
> {"param": "value"}
> EOF
> ```


### Troubleshooting

If `unity-mcp-cli` is not found, either install it globally (`npm install -g unity-mcp-cli`) or use `npx unity-mcp-cli` instead.
Read the /unity-initial-setup skill for detailed installation instructions.

## Input

| Name | Type | Required | Description |
|------|------|----------|-------------|
| `graphName` | `string` | Yes | The name for the new ShaderGraph (without extension). |
| `directory` | `string` | No | The directory where to create the ShaderGraph (e.g., 'Assets/Shaders'). Leave empty for 'Assets/Shaders'. |
| `target` | `string` | No | The render pipeline target: 'Universal' (URP), 'HD' (HDRP), or 'BuiltIn'. Default: 'Universal'. |
| `subTarget` | `string` | No | The sub-target type: 'Lit' or 'Unlit'. Default: 'Unlit'. |

### Input JSON Schema

```json
{
  "type": "object",
  "properties": {
    "graphName": {
      "type": "string"
    },
    "directory": {
      "type": "string"
    },
    "target": {
      "type": "string"
    },
    "subTarget": {
      "type": "string"
    }
  },
  "required": [
    "graphName"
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

