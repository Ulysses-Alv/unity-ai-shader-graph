---
name: shadergraph-get-data
description: Get detailed information about a specific ShaderGraph including its nodes, properties, and connections.
---

# Get Shader Graph Data

## How to Call

```bash
unity-mcp-cli run-tool shadergraph-get-data --input '{
  "shaderGraphPath": "string_value"
}'
```

> For complex input (multi-line strings, code), save the JSON to a file and use:
> ```bash
> unity-mcp-cli run-tool shadergraph-get-data --input-file args.json
> ```
>
> Or pipe via stdin (recommended):
> ```bash
> unity-mcp-cli run-tool shadergraph-get-data --input-file - <<'EOF'
> {"param": "value"}
> EOF
> ```


### Troubleshooting

If `unity-mcp-cli` is not found, either install it globally (`npm install -g unity-mcp-cli`) or use `npx unity-mcp-cli` instead.
Read the /unity-initial-setup skill for detailed installation instructions.

## Input

| Name | Type | Required | Description |
|------|------|----------|-------------|
| `shaderGraphPath` | `string` | Yes | The path to the ShaderGraph asset (e.g., 'Assets/Shaders/MyGraph.shadergraph'). |

### Input JSON Schema

```json
{
  "type": "object",
  "properties": {
    "shaderGraphPath": {
      "type": "string"
    }
  },
  "required": [
    "shaderGraphPath"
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

