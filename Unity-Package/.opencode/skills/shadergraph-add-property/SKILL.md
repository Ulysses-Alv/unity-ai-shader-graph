---
name: shadergraph-add-property
description: Add a new exposed property (uniform variable) to the ShaderGraph.
---

# Add Property to Shader Graph

## How to Call

```bash
unity-mcp-cli run-tool shadergraph-add-property --input '{
  "shaderGraphPath": "string_value",
  "referenceName": "string_value",
  "propertyType": "string_value",
  "displayName": "string_value"
}'
```

> For complex input (multi-line strings, code), save the JSON to a file and use:
> ```bash
> unity-mcp-cli run-tool shadergraph-add-property --input-file args.json
> ```
>
> Or pipe via stdin (recommended):
> ```bash
> unity-mcp-cli run-tool shadergraph-add-property --input-file - <<'EOF'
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
| `referenceName` | `string` | Yes | The reference name for the property (e.g., '_MainColor', '_MainTexture'). |
| `propertyType` | `string` | Yes | The type: 'Color', 'Float', 'Vector2', 'Vector3', 'Vector4', 'Texture2D', 'Texture3D', 'Cubemap', 'Boolean', 'Gradient', 'SamplerState', 'Matrix2', 'Matrix3', 'Matrix4'. |
| `displayName` | `string` | No | The display name shown in the Inspector. Defaults to referenceName without underscore. |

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
    },
    "propertyType": {
      "type": "string"
    },
    "displayName": {
      "type": "string"
    }
  },
  "required": [
    "shaderGraphPath",
    "referenceName",
    "propertyType"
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

