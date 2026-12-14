# AI guide integration status

This phase depends on validating the physical AR interaction loop. No backend service or API credentials are needed to run the current museum. The exhibit label, its source and the quiz remain available offline.

For the next integration, use a reviewed passage collection keyed by stable exhibit IDs. A replaceable Unity guide client will submit an ID and a bounded question to a backend. Validate the exhibit and request limits before retrieval. Return concise answers with references to retrieved passages, and an explicit uncertainty response if the collection cannot answer. A local retrieval demo must identify itself in the interface. A live provider, if selected, will use a backend environment variable.

Acceptance cases include an empty question, an unknown exhibit, an unrelated question, a missing credential, malformed response, timeout and offline fallback. Keep questions and identifiers out of persistent logs by default. Backend installation commands, provider credentials and an environment template will accompany the implemented service.

