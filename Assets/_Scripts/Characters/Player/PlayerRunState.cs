using UnityEngine;

public class PlayerRunState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager player)
    {
        Debug.Log("Player Run");

        player.stamina.SetRunning(true);
    }

    public override void UpdateState(PlayerStateManager player)
    {
        if (player.MoveInput == Vector2.zero)
        {
            player.SwitchState(player.IdleState);
        }
        else if (player.stamina.IsExhausted)
        {
            player.StopRunning();
            player.SwitchState(player.WalkState);
        }
    }

    public override void FixedUpdateState(PlayerStateManager player)
    {
        float speed = player.stamina.GetRunSpeed(
            player.movement.runSpeed,
            player.movement.exhaustedSpeed
        );

        player.movement.Move(player.MoveInput, speed);
    }

    public override void ExitState(PlayerStateManager player)
    {
        player.stamina.SetRunning(false);

        Debug.Log("Exit Run");
    }
}