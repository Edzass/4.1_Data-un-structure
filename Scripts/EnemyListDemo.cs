

using Godot;
using System;
using System.Collections.Generic;


public partial class EnemyListDemo : Node
{
	[Export] public Godot.Collections.Array<string> WaveNames = new();
	private List<Enemy> enemies = new();

	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
enemies.Add(new Enemy { EnemyName = "Skauts" });
enemies.Add(new Enemy { EnemyName = "Sargs" });
enemies.Add(new Enemy { EnemyName = "Snaiperis" });
enemies.Add(new Enemy { EnemyName = "Smagais" });

GD.Print("Sākuma skaits: ", enemies.Count);
foreach (Enemy enemy in enemies)
{
	
	GD.Print("Ienaidnieks: ", enemy.EnemyName);
	}
enemies.RemoveAt(1);
GD.Print("Skaits pēc RemoveAt(1): ", enemies.Count);

int index = 10;
if (index >= 0 && index < enemies.Count)
	GD.Print(enemies[index].EnemyName);
else
	GD.Print("Indekss ", index, " ir ārpus robežām (Count = ", enemies.Count, ")");

List<Enemy> toRemove = new();
foreach (Enemy enemy in enemies)
{
	if (enemy.EnemyName == "Skauts")
		toRemove.Add(enemy);
}
foreach (Enemy enemy in toRemove)
{
	enemies.Remove(enemy);
}
GD.Print("Skaits pēc drošas dzēšanas: ", enemies.Count);

Godot.Collections.Array bullets = new();
bullets.Add(12);
bullets.Add("plazma");
GD.Print("Godot Array skaits: ", bullets.Count);

List<int> ammoCounts = new();
ammoCounts.Add(12);
GD.Print("List<int> skaits: ", ammoCounts.Count);

}
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
