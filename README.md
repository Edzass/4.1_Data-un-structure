
Spēle ir veidota Godot vidē scenas aktuālais scēcas fails atrodas -  `Scenes/Arena.tscn`. Spēlētājs pārvietojas četros virzienos ar WASD vai bultiņu taustiņiem, mērķē ar peli un šauj uz ienaidinieku ar peles kreiso pogu. Taustiņš *R* restartē ainu.

## 4.5. Object Pooling salīdzinājums
| Pieeja | FPS (Debugger -> Monitors) | Mezglu skaits (Object -> Nodes) | Vai rodas jauni mezgli šaušanas laikā? |
| :--- | :--- | :--- | :--- |
| `Instantiate` + `QueueFree` (`UsePooling = false`) | 60 | MAX 321 | Jā, katrs šāviens pievieno un dzēš mezglu |
| `BulletPool` (`UsePooling = true`) | 60 | Nemainīgs — tieši 50 `Bullet` | Nē, tiek pārslēgti tie paši 50 mezgli |

**Secinājums:** Objektu krātuve `BulletPool` ir efektīvāka, jo šaušanas laikā tā nezaudē laiku jaunu mezglu izveidei un dzēšanai.

## 4.6. 

`Dead` ir gala stāvoklis, jo uzveikts ienaidnieks nevar atsākt kustību vai uzbrukt. `Enemy` neļauj mainīt šo stāvokli un pārtrauc ienaidnieka apstrādi.

`Chase` stāvoklī `NavigationAgent2D.GetNextPathPosition()` dod nākamo punktu aprēķinātajā navigācijas ceļā, tādēļ ienaidnieks var apiet sienas. Tieša kustība aprēķina virzienu taisni uz spēlētāju. Ja starpā ir siena, ienaidnieks var iestrēgt.

Abus ienaidnieku tipus `WaveManager` glabā vienā `List<Enemy>` sarakstā, jo abi manto no `Enemy` un tiem ir kopīgās īpašības un metodes, ko izmanto viļņu pārvaldnieks. Tos var apstrādāt vienā ciklā, neveicot tipu pārbaudes vai pārveidošanu. Uzbrukuma laikā darbojas attiecīgā tipa `PerformAttack()` realizācija: `Chaser` izmanto bāzes klases metodi, bet `Shooter` — pārrakstīto metodi.

Spēles statistiku `WaveManager` glabā `Dictionary<string, int>` vārdnīcā: `"wave"` norāda pašreizējo vilni, `"score"` — punktu skaitu, bet `"defeated"` — uzveikto ienaidnieku skaitu. `activeEnemies` sarakstā atrodas `Chaser` un `Shooter` objekti (skudras un gliemeži). `defeatedBuffer` izmanto tāpēc, ka nedrīkst izņemt elementus no saraksta tā `foreach` laikā. Uzveiktos ienaidniekus vispirms ievieto buferī, bet pēc `activeEnemies` atsevišķā ciklā izņem no saraksta, pieskaita punktus un atbrīvo to mezglus.






