using UnityEngine;

public class PlayerDeadState : PlayerBaseState
{
    public override void EnterState(PlayerStateManager player)
    {
        Debug.LogWarning("Player Dead - Jimmy đã ngạt thở quá 10 giây!");

        player.StopRunning();

        if (player.movement != null)
        {
            player.movement.Stop();
        }

        if (player.stamina != null)
        {
            player.stamina.SetRunning(false);
        }
    }

    public override void UpdateState(PlayerStateManager player)
    {
    }

    public override void FixedUpdateState(PlayerStateManager player)
    {
        if (player.movement != null)
        {
            player.movement.Stop();
        }
    }

    public override void ExitState(PlayerStateManager player)
    {
    }
}