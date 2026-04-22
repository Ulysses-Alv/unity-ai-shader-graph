---
name: shadergraph-from-material
description: Create a new ShaderGraph based on a material's shader configuration.
---

# Create Shader Graph from Material

## How to Call

```bash
unity-mcp-cli run-tool shadergraph-from-material --input '{
  "materialPath": "string_value",
  "outputDirectory": "string_value"
}'
```

> For complex input (multi-line strings, code), save the JSON to a file and use:
> ```bash
> unity-mcp-cli run-tool shadergraph-from-material --input-file args.json
> ```
>
> Or pipe via stdin (recommended):
> ```bash
> unity-mcp-cli run-tool shadergraph-from-material --input-file - <<'EOF'
> {"param": "value"}
> EOF
> ```


### Troubleshooting

If `unity-mcp-cli` is not found, either install it globally (`npm install -g unity-mcp-cli`) or use `npx unity-mcp-cli` instead.
Read the /unity-initial-setup skill for detailed installation instructions.

## Input

| Name | Type | Required | Description |
|------|------|----------|-------------|
| `materialPath` | `string` | Yes | The path to the source Material asset. |
| `outputDirectory` | `string` | Yes | The directory where to create the new ShaderGraph. |

### Input JSON Schema

```json
{
  "type": "object",
  "properties": {
    "materialPath": {
      "type": "string"
    },
    "outputDirectory": {
      "type": "string"
    }
  },
  "required": [
    "materialPath",
    "outputDirectory"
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

