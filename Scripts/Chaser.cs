using Godot;

public partial class Chaser : Enemy
{
	public Chaser()
	{
		EnemyName = "Chaser";
		Speed = 175.0f;
		Hp = 30;
		DetectRange = 420.0f;
		AttackRange = 48.0f;
		AttackDamage = 10;
		AttackInterval = 0.8f;
		ScoreValue = 100;
		BodyTexture = GD.Load<Texture2D>("res://images/skudra.png");
		BodyVisualScale = 0.19f;
		BodyModulate = new Color(1.65f, 1.65f, 1.65f);
	}
}
