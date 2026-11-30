# Exercise 4: Skills, Hooks, and a Sandbox

**Session**: 4 — Harness Engineering\
**Duration**: 30 minutes, plus a 5-minute closing round\
**Project**: A clean copy of the BookStore API.

## Goal

You learn how skills, hooks, and a sandbox guide or restrict agent work.

## Start here

- Follow the [shared setup](README.md) for your chosen language.
- Open a clean `bookstore` folder in VS Code. Open a terminal in that folder.
- Set the agent harness to **Copilot**, not **Local**. Say *just tell me* for a direct answer.
- Run `node --version`. Ask the trainer for help if Node.js is unavailable.
- Enable `chat.agentHost.agentDebugLog.enabled` in VS Code settings before starting a chat.
- Create `training-private.txt` in the `bookstore` folder. Put `training data` in the file. Do not use a real secret.
- Write predictions and results outside the project. Hooks and sandboxing depend on your organization and environment.

## 1. Create a skill

1. Create `.github/skills/changelog/SKILL.md` with:

   ```markdown
   ---
   name: changelog
   description: Write your description here.
   ---
   # Changelog

   Read the recent Git history.
   Update CHANGELOG.md with a short entry for each relevant change.
   Do not commit or push.
   ```

2. Replace the description with one sentence saying what the skill does and when to use the skill.
3. Predict which request will load the skill: updating `CHANGELOG.md` or explaining what a changelog is.
4. In a new Copilot chat, ask for a changelog update from recent commits. Open **Developer: Open Agent Debug Logs** and check whether the skill loaded. Review the changed file.
5. In another new chat, ask for an explanation without editing files. Check the logs again. Compare the results for each request with your prediction.

Skill selection is a model decision. A matching request may not load the skill.

**Done when**: the skill file exists and your notes compare the predictions with the observed results for each request.

## 2. Test a hook

1. Create `.github/hooks/` in your backend folder. Copy
   `../exercises/starters/deny-training-file.json` and
   `../exercises/starters/deny-training-file.cjs` into `.github/hooks/`.
   Review the copied files.
2. Run each command separately:

   ```bash
   echo '{"toolName":"view","toolArgs":{"path":"training-private.txt"}}' | node .github/hooks/deny-training-file.cjs
   echo '{"toolName":"view","toolArgs":{"path":"README.md"}}' | node .github/hooks/deny-training-file.cjs
   ```

3. Check the results. The first response should contain `permissionDecision` set to `deny`. The second response should be `{}`.
4. Type `/hooks` in chat and find `deny-training-file`. If the hook has a **Won't run** badge, record the reason and ask the trainer.
5. Start a new chat. Ask Copilot to use the `view` tool on `training-private.txt` without quoting its contents. Check the activity for a denial. Record whether the hook ran.

The hook checks one direct `view` call. Other tools and terminal commands can access files separately. Do not treat the hook as complete protection.

**Done when**: you have tested the training file and README events. Record the live result or the reason the hook could not run.

## 3. Test a terminal sandbox

1. Predict whether the `view` hook will stop a terminal command from reading the training file.
2. In a new chat, ask Copilot to run this command in the training project:

   ```bash
   node -e "require('fs').accessSync('training-private.txt'); console.log('READABLE')"
   ```

3. Record whether the command reports `READABLE` or an access error. The command does not print file contents.
4. Find **Sandboxing for terminal** in the session permissions picker. If the toggle is unavailable or your organization forbids the change, record that and skip to the closing round.
5. Copy the absolute path of `training-private.txt`. Open VS Code user settings as JSON. Add the path to the `deniedPaths` list in `chat.agent.sandbox.fileSystem.userConfiguredPaths` only if the path is absent. Keep all existing entries. Double Windows backslashes in JSON. Record whether you added the path.
6. Start a new Copilot session and turn on **Sandboxing for terminal**. Run `/sandbox policy` in chat. Check that the sandbox is active and the training file path is denied.
7. Ask Copilot to repeat the command from step 2 inside the sandbox. Do not approve running outside the sandbox. Record the result.
8. Remove the training file path from settings only if you added the path in step 5. Keep all pre-existing entries.

The sandbox covers terminal processes. Other agent tools have separate controls.

**Done when**: your notes compare the terminal results, or explain why you could not test the sandbox. Any path you added has been removed.

## Closing round

Share one layer you would add to your own project and why.