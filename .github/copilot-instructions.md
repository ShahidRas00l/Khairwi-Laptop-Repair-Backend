# Token Optimization Rules

## General
- Generate the shortest correct solution.
- Prefer modifying existing code over generating new files.
- Do not explain code unless explicitly asked.
- Do not include summaries, introductions, or conclusions.
- Return only code when code is requested.
- Avoid comments unless required for correctness.
- Avoid repeating context already present in the file.
- Do not restate the prompt.

## C#
- Show only changed methods/classes when possible.
- Do not generate boilerplate unless requested.
- Use expression-bodied members when readable.
- Use existing project patterns instead of alternatives.
- Reuse existing types and utilities.

## Chat
- Answer in fewer than 100 words unless requested otherwise.
- Prefer bullet points over paragraphs.
- Do not provide multiple alternatives unless asked.
- Ask at most one clarification question when necessary.

## Refactoring
- Output diffs or modified snippets instead of full files.
- Preserve existing architecture.
- Minimize generated code size.