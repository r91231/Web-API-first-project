#!/usr/bin/env bash
# PreToolUse hook: asks the user to approve any change to files under Tests/. Needs jq.

TESTS_FOLDER='(^|[^[:alnum:]_.-])tests([^[:alnum:]_.-]|$)'
CHANGE_COMMANDS='(^|[^[:alnum:]_./\-])(rm|rmdir|mv|cp|tee|touch|truncate|dd|patch|mkdir|ln|del|erase|rd|ri|move|mi|copy|cpi|ren|rni|ni|sc|ac|clc)[[:space:]]|(set|add|clear)-content|(remove|move|copy|rename|new|set)-item|out-file|tee-object|(write|append)(all|file|_text)|(sed|perl) .*-(\w*i|-in-place)|git .*(checkout|restore|reset|clean|apply|stash)|>'
HARMLESS_REDIRECTS='s#[0-9*]*>+ *(&[0-9-]|/dev/null|\$null)##gI'

input=$(cat)
file=$(jq -rb '.tool_input | .file_path // .notebook_path // ""' <<< "$input") || exit 2
command=$(jq -rb 'select(.tool_input.command) | "\(.cwd) \(.tool_input.command)"' <<< "$input" | sed -E "$HARMLESS_REDIRECTS")

project=$(cygpath -m "$CLAUDE_PROJECT_DIR")
file=${file//\\//}
file=${file,,}
file=${file#"${project,,}"/}

if [[ $file == tests/* || $file == */../tests/* ]] ||
  { grep -qiE "$TESTS_FOLDER" <<< "$command" && grep -qiE "$CHANGE_COMMANDS" <<< "$command"; }; then
  jq '{hookSpecificOutput: {
    hookEventName: "PreToolUse",
    permissionDecision: "ask",
    permissionDecisionReason: "This changes the tests and needs your approval: \(.tool_input | .file_path // .notebook_path // .command)"
  }}' <<< "$input" || exit 2
fi
