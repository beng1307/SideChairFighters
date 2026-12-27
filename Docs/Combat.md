# Kontakt, Schaden und Halten

## Soll – vom Nutzer editierbar

- CMB-001 · Der Host wertet pro Versuch höchstens einen tatsächlichen Treffer. Nur das freigegebene Körperteil darf im aktiven Fenster mit Vorwärtsbewegung die passende Zone berühren. Kein Schaden durch Nähe, Boden, Seil oder Eigenkontakt.
- CMB-002 · Frontal gedeckte Schläge haben rund 70 Prozent weniger Wirkung. Ein Schritt zurück kann einen echten Fehlschlag erzeugen.
- CMB-003 · Eine Hand an Schulter oder Oberkörper darf für bis zu 1,2 s halten, auch durch Deckung. Das Halten kostet laufend Ausdauer, verursacht keinen Schaden und endet bei Freigabe, Befreiung, Erschöpfung, Überdehnung, Sturz, K. o. oder beim Verlassen.
- CMB-004 · Zwei gleichzeitige gültige Griffe stoßen beide zurück. Ein gleichzeitiges K. o. endet unentschieden. Eine neue Runde beginnt ohne Reste der alten.
- CMB-005 · Treffer, Deckung, Griffe und Rückstoß richten sich auch nach einem Seitenwechsel oder am Seil nach den Körpern im Ring. Eine Bewegung aus der Angriffsrichtung kann einen Treffer vermeiden.

## Ist – aktueller Stand

| Anforderung | Stand | Beobachtbares Verhalten | Abweichung vom Soll |
|---|---|---|---|
| CMB-001 | geprüft im PlayMode | Haken, Gerade und Fußkontakt von beiden Seiten, doppelte Kopf-Collider und Fehlschlag am Rand. | Weitere Winkel und Kontaktfolgen im Freundestest offen. |
| CMB-002 | geprüft im PlayMode | 2,4 statt 8 Schaden bei Deckung. Abstandsschritt lässt Schlag verfehlen. | Schutz wird durch die aktive Haltung bestimmt. |
| CMB-003 | geprüft im PlayMode | Beide können lösen. Zeit, Ausdauer, Überdehnung, Sturz und Abbruch der Verbindung im Testtransport beenden den Halt. Ein Griff überwindet die Deckung. | Abbruch über zwei Steam-Konten offen. |
| CMB-004 | geprüft im PlayMode | Gleichzeitige Griffe prallen ab, beidseitiges K. o. liefert Unentschieden, drei Folgepartien starten frisch. | Zwei echte Steam-Konten offen. |
| CMB-005 | geprüft im PlayMode | Treffer, Deckung und Griff nach Drehung, Rückstoß in Schlagrichtung, Angriff aus allen Ecken und Ausweichen während des Ausholens. | Spielprobe über zwei Steam-Konten offen. |

## Technische Umsetzung

[MatchSession](../My%20project/Assets/SideChairFighters/Scripts/Match/MatchSession.cs) prüft Runde und Befehlsnummer. [FightWorld.TryMove](../My%20project/Assets/SideChairFighters/Scripts/Combat/FightWorld.cs) prüft Rolle, Spielerseite, Move-ID und Zustand. [FighterState](../My%20project/Assets/SideChairFighters/Scripts/Combat/FighterState.cs) führt von Ready über Windup mit Annäherung, Active und Recovery zurück zur Grundhaltung. Ein Angriff lässt sich während dieser Phasen auch mit einem [Stopp- oder Drehbefehl](Moves.md) nicht abbrechen. Holding und Held erlauben nur die Auflösung. Beim Sturz folgt auf Down die Phase Rising. KnockedOut ist endgültig.

[ContactSensor](../My%20project/Assets/SideChairFighters/Scripts/Physics/ContactSensor.cs) meldet Berührung aus dem Physikschritt. [FighterRig](../My%20project/Assets/SideChairFighters/Scripts/Physics/FighterRig.cs) berücksichtigt die freigegebene Faust oder den Fuß. Der Host projiziert Geschwindigkeit und Weg auf die beim Ausholen festgelegte Angriffsachse. Die Faust muss entweder vor der Physiksimulation mindestens 0,25 m/s vorwärts geflogen sein oder im Schritt mindestens 3 mm vorwärts zurückgelegt haben. Dasselbe gilt für den Fuß. So bleibt ein Aufprall gültig, wenn der Solver die Faust schon zurückgestoßen hat. Die Bewegung des Getroffenen allein reicht nicht. Gültige Ziele sind Kopf, Torso, Becken und beide Oberarme. Für den Griff reichen Handkontakt und aktives Greiffenster an Torso oder Oberarm.

Der Host sammelt pro Seite eine passende Berührung. Im nächsten Tick setzt er beide Wirkungen vor der Siegerermittlung um. `scored` verhindert weitere Treffer derselben Ausführung. Schaden und Impuls verwenden denselben Faktor aus [Profil und Erschöpfung](Fighters.md). Die hohe Deckung wirkt auf Faustschläge aus einem Bereich von ±65° vor dem tatsächlich gedrehten Torso. In der Bodenebene vergleicht der Host dessen lokale X-Achse mit der Richtung zum angreifenden Oberkörper. Frontal gedeckte Schläge multiplizieren Schaden und Impuls mit 0,30.

Der Rückstoß folgt der Angriffsachse mit zusätzlichem Aufwärtsanteil. Der Impuls wirkt zu 64 Prozent am Kontaktpunkt und zu 36 Prozent auf den Torso. Der Host verschiebt das Standziel des Opfers in Angriffsrichtung um bis zu 23 cm. Bei zwei gleichzeitigen Griffen weichen beide entlang ihrer eigenen Achse zurück. Ein Fehlschlag löst das Luftgeräusch aus. Ein verfehlter Tritt erhöht zusätzlich den Gleichgewichtsverlust um 9, bei Müdigkeit um 26.

Ein Griff erzeugt genau ein temporäres `ConfigurableJoint` zwischen Hand und getroffenem Körper am Berührpunkt. Die drei freien Linearachsen arbeiten mit Feder 870, Dämpfung 57 und maximal 145 N mal Griffkraft je Achse. Die Winkel bleiben frei. Während des Haltens gehen 13 Ausdauer pro Sekunde verloren. Bei 45 cm Dehnung oder nach maximal 1,2 s wird gelöst. `EndGrip` schaltet die Antriebe ab, entfernt das Gelenk und startet Erholung. Auch `Dispose` benutzt diesen Pfad. Der Gast bekommt nur [Posen und Ereignisse](Networking.md).

## Ändern und erweitern

Der halbe Öffnungswinkel der Deckung ist über `rules.guardHalfAngle` von 15° bis 90° einstellbar. Nach einer Änderung die Deckung auch nach einem Positionswechsel testen.

Für kürzere Haltezeiten im [Katalog](../My%20project/Assets/SideChairFighters/Data/Rules/FightCatalog.asset) unter `rules.maxHold` z. B. 1,0 s setzen. Zulässig sind Werte über 0 bis 4 s. Entsprechend Ausdauerverbrauch und Freigabe testen. Für neue Trefferzonen `FighterRig.Collect` und die Zuordnung in [Ragdolls](Ragdolls.md) zusammen ändern. Reine [Schlagvarianten](Moves.md) benötigen keine neue Wertungsfunktion.

## Prüfung

Am 27.12.2026 auf Windows mit Unity 6000.7.0f1 bestanden die 51 Fälle in [CombatPhysicsTests](../My%20project/Assets/SideChairFighters/Tests/PlayMode/CombatPhysicsTests.cs) und die sieben Fälle in [NetworkPlayTests](../My%20project/Assets/SideChairFighters/Tests/PlayMode/NetworkPlayTests.cs). PhysX lief mit 20 ms je Schritt. In allen neun Profilpaarungen erreichten Gerade, Haken, Fuß und Griff das Gegenüber aus dem Startabstand.

Nach einem Kreisbogen trafen Gerade und Haken annähernd entlang der Z-Achse des Rings, auch die hohe Deckung wirkte. Nach zwei Bögen und Seitenwechsel gelangen Fußtreffer und Griff. Aus jeder Ecke traf eine Gerade entlang der Ringgrenze. Zum Nachspielen Toni auf beiden Seiten wählen, gleichzeitig greifen und nach der Erholung getrennt angreifen. Die Abbruchprobe mit zwei Konten ist in [Testing](Testing.md) beschrieben.

## Offene Punkte und spätere Ideen

Die Haltekraft bei sehr unterschiedlichen Profilen und die Darstellung am Gast unter echter Netzlast bleiben Spieltestthemen. Würfe und Bodenkampf sind zurückgestellt.
