using UnityEngine;

public class PlayerWalkState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager player)
    {
        Debug.Log("Player Walk");

    }

    public override void ExitState(PlayerStateManager player)
    {
        Debug.Log("Exit Walk");
    }

    public override void FixedUpdateState(PlayerStateManager player)
    {
        float speed;

        if (player.stamina.IsExhausted)
        {
            speed = player.movement.exhaustedSpeed;
        }
        else
        {
            speed = player.movement.walkSpeed;
        }

        player.movement.Move(player.MoveInput, speed);
    }

    public override void UpdateState(PlayerStateManager player)
    {
        if (player.MoveInput == Vector2.zero)
        {
            player.SwitchState(player.IdleState);
        }
        else if (player.IsRunning && !player.stamina.IsExhausted)
        {
            player.SwitchState(player.RunState);
        }
    }

}
