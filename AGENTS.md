# Commit messages

Use Conventional Commits for commit messages. Follow this format:

```text
<type>[optional scope][!]: <description>

[optional body]

[optional footer(s)]
```

Use a concise, imperative description. Common types include `feat` for a new
feature, `fix` for a bug fix, `docs` for documentation, `refactor` for code
changes that are neither features nor fixes, `test` for tests, `build` for
build-system or dependency changes, `ci` for CI changes, and `chore` for other
maintenance.

Examples:

```text
feat(api): add pagination
fix: handle empty configuration
docs: clarify deployment steps
```

Use `!` to mark a breaking change, and explain it in the commit body or a
`BREAKING CHANGE:` footer. Do not create a commit unless asked.
