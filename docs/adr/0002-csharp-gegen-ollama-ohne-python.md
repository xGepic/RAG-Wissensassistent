# Backend komplett in C#, LLM und Embeddings lokal über Ollama, kein Python im Laufzeitpfad

Die meisten RAG-Projekte nutzen Python mit LangChain oder LlamaIndex. Wir bauen die Pipeline bewusst schlank selbst in C#/.NET und sprechen Chat- und Embedding-Modell per HTTP über Ollama an, das lokal auf einer RTX 4090 (24 GB) läuft. Gründe: Der Stack des Autors ist .NET. Frameworks würden genau die Teile verstecken, die das Projekt zeigen soll (Rechtefilter, Enthaltung, Quellenprüfung). Und lokal fließen keine Daten nach außen. Python kommt nur dazu, wenn ein benötigtes Werkzeug ausschließlich dort existiert.

## Consequences

Wer die Eval nachrechnen will, braucht eine GPU mit Ollama. Deshalb liegen die Ergebnisse jedes Eval-Laufs im Repo.
