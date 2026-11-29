using Godot;
using System.Collections.Generic;

public record WavePlan(int ChaserCount, int ShooterCount);

public partial class WaveManager : Node
{
	private readonly List<Enemy> activeEnemies = new();
	private readonly List<Enemy> defeatedBuffer = new();

	private readonly Dictionary<string, int> stats = new()
	{
		["wave"] = 0,
		["score"] = 0,
		["defeated"] = 0
	};

	private readonly List<WavePlan> waves = new()
	{
		new WavePlan(2, 1), // 1. vilnis: 3 ienaidnieki
		new WavePlan(3, 2), // 2. vilnis: 5 ienaidnieki
		new WavePlan(4, 3)  // 3. vilnis: 7 ienaidnieki
	};

	private readonly Vector2[] spawnPoints = new Vector2[]
	{
		new(140, 120),
		new(980, 120),
		new(140, 520),
		new(980, 520),
		new(560, 100),
		new(560, 540)
	};

	private Player player;
	private Label statusLabel;
	private Label messageLabel;
	private bool gameEnded = false;

	public override void _Ready()
	{
		player = GetParent().GetNodeOrNull<Player>("Player");
		statusLabel = GetParent().GetNodeOrNull<Label>("HUD/StatusLabel");
		messageLabel = GetParent().GetNodeOrNull<Label>("HUD/MessageLabel");

		CallDeferred(nameof(StartNextWave));
	}

	public override void _Process(double delta)
	{
		if (Input.IsActionJustPressed("restart"))
		{
			GetTree().ReloadCurrentScene();
			return;
		}

		if (gameEnded) return;

		if (player != null && !player.IsAlive)
		{
			gameEnded = true;
			SetMessage("SPĒLE BEIGUSIES! Nospied R, lai mēģinātu vēlreiz.");
			UpdateHud();
			return;
		}

		RemoveDefeatedEnemies();

		if (activeEnemies.Count == 0)
		{
			StartNextWave();
		}

		UpdateHud();
	}

	private void RemoveDefeatedEnemies()
	{
		defeatedBuffer.Clear();

		foreach (Enemy enemy in activeEnemies)
		{
			if (!IsInstanceValid(enemy) || !enemy.IsAlive)
			{
				defeatedBuffer.Add(enemy);
			}
		}

		foreach (Enemy defeated in defeatedBuffer)
		{
			activeEnemies.Remove(defeated);
			if (IsInstanceValid(defeated))
			{
				stats["score"] += defeated.ScoreValue;
				stats["defeated"] += 1;
				defeated.QueueFree();
			}
		}
	}

	private void StartNextWave()
	{
		int nextWaveIndex = stats["wave"];
		if (nextWaveIndex >= waves.Count)
		{
			gameEnded = true;
			SetMessage($"UZVARA! Visi {waves.Count} viļņi pieveikti! Punkti: {stats["score"]} (R — sākt no jauna)");
			UpdateHud();
			return;
		}

		WavePlan plan = waves[nextWaveIndex];
		stats["wave"] = nextWaveIndex + 1;

		if (stats["wave"] == 2 || stats["wave"] == 3)
		{
			SpawnMedkit(new Vector2(576, 320));
		}

		int spawnIndex = 0;
		for (int i = 0; i < plan.ChaserCount; i++)
		{
			SpawnEnemy(new Chaser(), spawnPoints[spawnIndex % spawnPoints.Length]);
			spawnIndex++;
		}

		for (int i = 0; i < plan.ShooterCount; i++)
		{
			SpawnEnemy(new Shooter(), spawnPoints[spawnIndex % spawnPoints.Length]);
			spawnIndex++;
		}

		SetMessage($"Vilnis {stats["wave"]}/{waves.Count} — Ienaidnieki: {activeEnemies.Count}");
		UpdateHud();
	}

	private void SpawnEnemy(Enemy enemy, Vector2 pos)
	{
		GetParent().AddChild(enemy);
		enemy.Setup(player, pos);
		activeEnemies.Add(enemy);
	}

	private void SpawnMedkit(Vector2 pos)
	{
		Area2D medkit = new()
		{
			Name = "Medkit",
			Position = pos
		};

		medkit.AddChild(new CollisionShape2D
		{
			Shape = new CircleShape2D { Radius = 18.0f }
		});
		medkit.AddChild(new Polygon2D
		{
			Polygon = new Vector2[]
			{
				new(-10, -5), new(-5, -5), new(-5, -10), new(5, -10),
				new(5, -5), new(10, -5), new(10, 5), new(5, 5),
				new(5, 10), new(-5, 10), new(-5, 5), new(-10, 5)
			},
			Color = Colors.Green
		});

		medkit.BodyEntered += body =>
		{
			if (body is Player p && p.IsAlive)
			{
				p.Heal(25);
				UpdateHud();
				medkit.QueueFree();
			}
		};

		GetParent().AddChild(medkit);
	}

	private void UpdateHud()
	{
		if (statusLabel == null) return;

		int hp = player != null ? player.Hp : 0;
		int maxHp = player != null ? player.MaxHp : 100;

		statusLabel.Text =
			$"Vilnis: {stats["wave"]}/{waves.Count} | " +
			$"Aktīvie ienaidnieki: {activeEnemies.Count} | " +
			$"Uzveikti: {stats["defeated"]} | " +
			$"Punkti: {stats["score"]} | " +
			$"HP: {hp}/{maxHp}";
	}

	private void SetMessage(string text)
	{
		if (messageLabel != null)
		{
			messageLabel.Text = text;
		}
		GD.Print($"[WaveManager] {text}");
	}
}
