# Step U672: the reef of the prototype lies in the lagoon of the coral atoll; the island U455 has no lagoon, so there the reef lies in
# the cove by the Smoking Hill (CoralReef.Cove). «лагуна» and «бухта» have the same endings.
import re


def cove(text):
    def place(m):
        return ('Б' if m[1] == 'Л' else 'б') + 'ухт' + m[2] + (' у Дымной горы' if m[3] else '')
    return re.sub(r'([Лл])агун([аеуы]|ой)\b((?: [Кк]ораллового)? атолла\b)?', place, text)
