---
name: shadergraph-delete-property
description: Remove a property from the ShaderGraph by its reference name.
---

# Delete Property

## How to Call

```bash
unity-mcp-cli run-tool shadergraph-delete-property --input '{
  "shaderGraphPath": "string_value",
  "referenceName": "string_value"
}'
```

> For complex input (multi-line strings, code), save the JSON to a file and use:
> ```bash
> unity-mcp-cli run-tool shadergraph-delete-property --input-file args.json
> ```
>
> Or pipe via stdin (recommended):
> ```bash
> unity-mcp-cli run-tool shadergraph-delete-property --input-file - <<'EOF'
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
| `referenceName` | `string` | Yes | The reference name of the property to remove (e.g., '_MainColor'). |

### Input JSON Schema

```json
{
  "type": "object",
  "properties": {
    "shaderGraphPath": {
      "type": "string"
    },
    "referenceName": {
      "type": "string"
    }
  },
  "required": [
    "shaderGraphPath",
    "referenceName"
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

