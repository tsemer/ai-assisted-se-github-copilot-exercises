# Team rules for the review gate

1. A new endpoint rejects an invalid numeric ID with HTTP 400.
2. A change only touches files needed for the task.
3. If `headless/gate-example.txt` is changed, `validation` must be `on`.
   The example file represents a service configuration for this exercise.
