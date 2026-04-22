---
name: shadergraph-connect-nodes
description: Connect two nodes in a ShaderGraph by linking an output slot to an input slot.
---

# Connect Nodes

## How to Call

```bash
unity-mcp-cli run-tool shadergraph-connect-nodes --input '{
  "shaderGraphPath": "string_value",
  "fromNodeGuid": "string_value",
  "fromSlot": "string_value",
  "toNodeGuid": "string_value",
  "toSlot": "string_value"
}'
```

> For complex input (multi-line strings, code), save the JSON to a file and use:
> ```bash
> unity-mcp-cli run-tool shadergraph-connect-nodes --input-file args.json
> ```
>
> Or pipe via stdin (recommended):
> ```bash
> unity-mcp-cli run-tool shadergraph-connect-nodes --input-file - <<'EOF'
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
| `fromNodeGuid` | `string` | Yes | The GUID of the source node (output). |
| `fromSlot` | `string` | Yes | The slot ID or name of the output slot on the source node. |
| `toNodeGuid` | `string` | Yes | The GUID of the target node (input). |
| `toSlot` | `string` | Yes | The slot ID or name of the input slot on the target node. |

### Input JSON Schema

```json
{
  "type": "object",
  "properties": {
    "shaderGraphPath": {
      "type": "string"
    },
    "fromNodeGuid": {
      "type": "string"
    },
    "fromSlot": {
      "type": "string"
    },
    "toNodeGuid": {
      "type": "string"
    },
    "toSlot": {
      "type": "string"
    }
  },
  "required": [
    "shaderGraphPath",
    "fromNodeGuid",
    "fromSlot",
    "toNodeGuid",
    "toSlot"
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

