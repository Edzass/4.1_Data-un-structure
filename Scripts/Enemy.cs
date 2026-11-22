using Godot;

public enum EnemyState
{
	Idle,   // gaida
	Patrol, // patrulē
	Chase,  // dzenas pakaļ
	Attack, // uzbrūk	
	Dead    // gala stāvoklis
}

public partial class Enemy : CharacterBody2D
{
	public string EnemyName = "Pretinieks";
	[Export] public float Speed = 150.0f;
	[Export] public int Hp = 30;
	[Export] public bool UsePathfinding = true;

	protected EnemyState state = EnemyState.Patrol;
	protected Node2D player;
	protected NavigationAgent2D navAgent;
	private double stateTime = 0.0;

	public bool IsAlive => state != EnemyState.Dead;

	public override void _Ready()
	{
		player = GetParent()?.GetNodeOrNull<Node2D>("Player");
		navAgent = GetNodeOrNull<NavigationAgent2D>("NavigationAgent2D");
		GD.Print("Sākuma stāvoklis: ", state);
	}

	protected void ChangeState(EnemyState newState)
	{
		if (state == EnemyState.Dead || state == newState) return;
		if (newState != EnemyState.Dead && stateTime < 0.3) return;
		GD.Print("Stāvokļa maiņa: ", state, " -> ", newState);
		state = newState;
		stateTime = 0.0;
	}

	protected void ChasePlayer()
	{
		Vector2 direction;

		if (UsePathfinding && navAgent != null)
		{
			navAgent.TargetPosition = player.GlobalPosition;
			Vector2 nextPosition = navAgent.GetNextPathPosition();
			direction = (nextPosition - GlobalPosition).Normalized();
		}
		else
		{
			direction = (player.GlobalPosition - GlobalPosition).Normalized();
		}

		Velocity = direction * Speed;
		MoveAndSlide();
	}

	public void TakeDamage(int amount)
	{
		if (!IsAlive || amount <= 0) return;
		Hp -= amount;
		GD.Print("Ienaidnieks saņēma ", amount, " bojājumus. HP: ", Hp);
		if (Hp <= 0)
		{
			Hp = 0;
			ChangeState(EnemyState.Dead);
			Velocity = Vector2.Zero;
			Modulate = new Color(0.5f, 0.5f, 0.5f, 0.6f);
		}
	}

	public override void _PhysicsProcess(double delta)
	{
		stateTime += delta;

		if (Input.IsKeyPressed(Key.K))
			TakeDamage(30);

		if (player == null || !IsAlive) return;

		float dist = GlobalPosition.DistanceTo(player.GlobalPosition);

		switch (state)
		{
			case EnemyState.Idle:
			case EnemyState.Patrol:
				Velocity = Vector2.Zero;
				if (dist < 600.0f) ChangeState(EnemyState.Chase);
				break;

			case EnemyState.Chase:
				ChasePlayer();
				if (dist < 60.0f) ChangeState(EnemyState.Attack);
				else if (dist > 700.0f) ChangeState(EnemyState.Patrol);
				break;

			case EnemyState.Attack:
				Velocity = Vector2.Zero;
				if (dist >= 80.0f) ChangeState(EnemyState.Chase);
				break;

			case EnemyState.Dead:
				break; // Gala stāvoklis — izejošu pāreju nav.
		}
	}
}
