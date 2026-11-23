using Godot;

public partial class Player : CharacterBody2D
{
	[Export] public float Speed { get; set; } = 240.0f;
	[Export] public int MaxHp { get; set; } = 100;
	[Export] public PackedScene BulletScene { get; set; } = GD.Load<PackedScene>("res://Scenes/Bullet.tscn");
	[Export] public bool UsePooling { get; set; } = true;
	[Export] public int PoolSize { get; set; } = 50;
	[Export] public float FireCooldown { get; set; } = 0.18f;

	public int Hp { get; private set; } = 100;
	public bool IsAlive => Hp > 0;

	private readonly BulletPool bulletPool = new();
	private double cooldownTimer = 0.0;

	public override void _Ready()
	{
		Hp = MaxHp;
		CallDeferred(nameof(SetupPool));
	}

	private void SetupPool()
	{
		bulletPool.Initialize(GetParent(), BulletScene, PoolSize);
	}

	public override void _PhysicsProcess(double delta)
	{
		if (!IsAlive)
		{
			Velocity = Vector2.Zero;
			return;
		}

		Vector2 inputDir = new Vector2(
			Input.GetAxis("move_left", "move_right"),
			Input.GetAxis("move_up", "move_down")
		);

		if (inputDir != Vector2.Zero)
		{
			inputDir = inputDir.Normalized();
		}

		Velocity = inputDir * Speed;
		MoveAndSlide();

		LookAt(GetGlobalMousePosition());

		cooldownTimer -= delta;
		if (Input.IsActionPressed("shoot") && cooldownTimer <= 0.0)
		{
			Shoot();
			cooldownTimer = FireCooldown;
		}
	}

	private void Shoot()
	{
		if (BulletScene == null) return;

		if (UsePooling)
		{
			Bullet pooledBullet = bulletPool.GetBullet();
			if (pooledBullet == null) return;

			pooledBullet.Fire(GlobalPosition, Transform.X, true);
		}
		else
		{
			Bullet newBullet = BulletScene.Instantiate<Bullet>();
			GetParent().AddChild(newBullet);
			newBullet.Fire(GlobalPosition, Transform.X, false);
		}
	}

	public void TakeDamage(int amount)
	{
		if (!IsAlive || amount <= 0) return;

		Hp = Mathf.Max(0, Hp - amount);
		GD.Print($"[Player] -{amount} HP (atlicis {Hp}/{MaxHp})");

		if (Hp == 0)
		{
			Modulate = new Color(0.4f, 0.4f, 0.4f, 0.7f);
			GD.Print("[Player] Spēlētājs ir uzveikts!");
		}
	}

	public void Heal(int amount)
	{
		if (!IsAlive || amount <= 0) return;
		Hp = Mathf.Min(MaxHp, Hp + amount);
	}
}
