const fs = require("node:fs");
const path = require("node:path");

const event = JSON.parse(fs.readFileSync(0, "utf8"));
if (typeof event.toolName !== "string") {
  throw new Error("Expected a preToolUse event with toolName.");
}

if (event.toolName !== "view") {
  process.stdout.write("{}");
} else {
  const args = typeof event.toolArgs === "string"
    ? JSON.parse(event.toolArgs)
    : event.toolArgs;
  if (!args || typeof args.path !== "string") {
    throw new Error("Expected a view call with a path.");
  }
  const filename = path.posix.basename(args.path.replaceAll("\\", "/"));
  const result = filename.toLowerCase() === "training-private.txt"
    ? {
        permissionDecision: "deny",
        permissionDecisionReason: "Do not read the training private file.",
      }
    : {};
  process.stdout.write(JSON.stringify(result));
}
