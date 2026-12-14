# Workspace coding preferences

- Keep code neatly formatted with consistent indentation and clear, consistent names.
- Before editing, inspect the surrounding code and preserve intended behavior; fix the root cause without unrelated changes.
- For Unity gameplay settings that should be tunable in the Inspector, prefer `[SerializeField] private` fields. Preserve existing Inspector data and Unity asset references when renaming fields or files.
- Use the correct Unity and Input System APIs, and handle missing references or input devices safely.
- After code changes, explain in clear, simple Indonesian what was wrong, what changed, and how the relevant code or Inspector settings work. The user is learning, so explain the reasoning, not only the result.
- Run the smallest relevant validation available and state clearly when Unity Editor validation could not be run.
