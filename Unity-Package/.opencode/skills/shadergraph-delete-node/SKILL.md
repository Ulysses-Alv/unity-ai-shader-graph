---
name: shadergraph-delete-node
description: Remove a node from the ShaderGraph by its GUID.
---

# Delete Node

## How to Call

```bash
unity-mcp-cli run-tool shadergraph-delete-node --input '{
  "shaderGraphPath": "string_value",
  "nodeGuid": "string_value"
}'
```

> For complex input (multi-line strings, code), save the JSON to a file and use:
> ```bash
> unity-mcp-cli run-tool shadergraph-delete-node --input-file args.json
> ```
>
> Or pipe via stdin (recommended):
> ```bash
> unity-mcp-cli run-tool shadergraph-delete-node --input-file - <<'EOF'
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
| `nodeGuid` | `string` | Yes | The GUID of the node to remove. |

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
    }
  },
  "required": [
    "shaderGraphPath",
    "nodeGuid"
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

