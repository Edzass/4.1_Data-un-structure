using Godot;
using System;
using System.Collections.Generic;

public partial class Inventory : Node
{
	private Dictionary<string, int> inventory = new();
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	inventory["Health Potion"] = 5;
	inventory["Mana Potion"] = 3;
	inventory["Ammo Pack"] = 20;
		
		GD.Print("Health Potion: ", inventory["Health Potion"]);
	foreach (var pair in inventory)
	{
		GD.Print(pair.Key, " -> ", pair.Value);
	}
	

	
	GD.Print("Ammo Pack skaits: ", GetAmount("Ammo Pack")); // 20
	GD.Print("Shield skaits: ", GetAmount("Shield"));       // 0
	GD.Print("Vārdnīcas Count: ", inventory.Count);         // 3
	
	Godot.Collections.Dictionary saveData = new();
	saveData["player_name"] = "Anna";
	saveData["level"] = 5;
	
	if (saveData.ContainsKey("player_name"))
{
	GD.Print("Spēlētājs: ", saveData["player_name"], ", līmenis: ", saveData["level"]);
}
	}
	
		public int GetAmount(string name)
	{
	if (inventory.TryGetValue(name, out int amount))
		return amount;
	return 0;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
