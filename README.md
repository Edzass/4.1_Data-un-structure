# 4.1_Data un structure

## 4.5. Object Pooling salīdzinājums
| Pieeja | FPS (Debugger -> Monitors) | Mezglu skaits (Object -> Nodes) | Vai rodas jauni mezgli šaušanas laikā? |
| :--- | :--- | :--- | :--- |
| `Instantiate` + `QueueFree` (`UsePooling = false`) | 60 | MAX 321 | Jā, katrs šāviens pievieno un dzēš mezglu |
| `BulletPool` (`UsePooling = true`) | 60 | Nemainīgs — tieši 50 `Bullet` | Nē, tiek pārslēgti tie paši 50 mezgli |

**Secinājums:** Objektu krātuve (`BulletPool`) ir efektīvāka, jo šaušanas laikā tā nezaudē laiku jaunu mezglu izveidei un dzēšanai.

