---
agent: 'ask'
description: 'Explain how a request flows through the code'
---
<!-- About this file: A prompt file you run with /explain-code. agent: 'ask' means it answers without changing any file. -->
Explain how ${input:request:GET /api/tasks/summary} is handled in this repo.

Answer in three parts:
1. **Steps.** A numbered list from the endpoint to the data, naming each file and method.
2. **Rules.** Every business rule on the way, quoted from the code.
3. **Risks.** Anything that looks wrong, most serious first.

Do not change any file.
