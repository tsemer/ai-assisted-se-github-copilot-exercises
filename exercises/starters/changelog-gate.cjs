const fs = require("node:fs");
const { execFileSync } = require("node:child_process");

const event = JSON.parse(fs.readFileSync(0, "utf8"));

if (event.stop_hook_active) {
  // A block already made this turn go on: let the agent stop.
  process.stdout.write("{}");
} else {
  const head = execFileSync("git", ["log", "-1", "--format=%h"], { encoding: "utf8" }).trim();
  const changelog = fs.existsSync("CHANGELOG.md")
    ? fs.readFileSync("CHANGELOG.md", "utf8")
    : "";
  const result = changelog.includes(head)
    ? {}
    : {
        decision: "block",
        reason: `CHANGELOG.md has no entry for commit ${head}. Add one line that names ${head}, then finish.`,
      };
  process.stdout.write(JSON.stringify(result));
}