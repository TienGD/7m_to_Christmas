using UnityEngine;

public class PlayerIdleState : PlayerBaseState
{

    public override void EnterState(PlayerStateManager player)
    {
        Debug.Log("Player Idle");
        player.movement.Stop();

    }

    public override void UpdateState(PlayerStateManager player)
    {
        if (player.MoveInput != Vector2.zero)
        {
            if (player.IsRunning && !player.stamina.IsExhausted)
            {
                player.SwitchState(player.RunState);
            }
            else
            {
                player.SwitchState(player.WalkState);
            }
        }
    }

    public override void FixedUpdateState(PlayerStateManager state)
    {
        
    }

    public override void ExitState(PlayerStateManager player)
    {
        Debug.Log("Exit Idle");
    }
}
