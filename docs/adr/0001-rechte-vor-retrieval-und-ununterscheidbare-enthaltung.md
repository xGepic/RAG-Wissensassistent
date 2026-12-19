# Zugriffsrechte vor dem Retrieval, verbotene Fragen sind von unbeantwortbaren nicht unterscheidbar

Zugriffsrechte werden als Filter im Retrieval durchgesetzt: Dokumente außerhalb des sichtbaren Korpus erreichen das LLM nie. Eine Anweisung im Prompt ist keine Sicherheitsgrenze, weil sie sich per Prompt-Injection oder Modellfehler umgehen lässt. Bei verbotenen Fragen antwortet der Assistent wortgleich wie bei unbeantwortbaren Fragen, damit er die Existenz von Dokumenten nicht verrät. Das ist bewusst weniger hilfreich als „dafür fehlt dir die Berechtigung“.

## Consequences

Das Testset muss verbotene und unbeantwortbare Fragen getrennt labeln. Sonst lässt sich nicht messen, ob bei verbotenen Fragen Inhalte durchsickern.

Der Enthaltungstext ist eine feste Zeichenkette im Backend und wird nicht vom LLM formuliert. Das LLM meldet nur „Enthaltung ja/nein“, damit keine „hilfreiche Begründung“ etwas verrät.
