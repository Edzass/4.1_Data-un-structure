using Godot;

public partial class Shooter : Enemy
{
	public Shooter()
	{
		EnemyName = "Shooter";
		Speed = 115.0f;
		Hp = 20;
		DetectRange = 480.0f;
		AttackRange = 240.0f;
		AttackDamage = 8;
		AttackInterval = 1.2f;
		ScoreValue = 150;
		BodyTexture = GD.Load<Texture2D>("res://images/gliemezis.png");
		BodyVisualScale = 0.19f;
	}

	protected override void PerformAttack(double delta)
	{
		if (player == null || !player.IsAlive) return;

		LookAt(player.GlobalPosition);
		attackCooldown -= delta;

		if (attackCooldown <= 0.0)
		{
			attackCooldown = AttackInterval;
			player.TakeDamage(AttackDamage);
			GD.Print($"[{EnemyName}] Izšāva no distances ({GlobalPosition.DistanceTo(player.GlobalPosition):F0} px)!");
		}
	}
}
