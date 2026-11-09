

using Godot;
using System;
using System.Collections.Generic;


public partial class EnemyListDemo : CharacterBody2D
{
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		
	List<Enemy> enemies = new();
	enemies.Add(new Enemy());
	foreach (Enemy enemy in enemies)
	{
  	  GD.Print(enemy.Name);
	}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
