using System;
using Terraria;
using Terraria.ModLoader;

namespace NoAirDrag.Common.Players
{
    public class MomentumPlayer : ModPlayer
    {
        private float inertiaX; //The player's top speed that will be preserved as long as nothing is done to slow them down (basically Newton's first law)
        //negative values for movement to the left and positive for the right
        private bool preservingInertia; //Is the player going over the normal speed of running and jumping without any boosts?
        private bool airborne; //If the player's vertical velocity is or not 0. Not triggered by walking up stairs which is a bit disturbing

        public override void PostUpdateRunSpeeds() //Stuff that happens outside of air launches
        {
            if (Player.velocity.Y != 0f)
            {
                airborne = true;
            }
            else airborne = false;


            if (airborne == false || Player.grappling[0] >= 0f) //IF the player is NOT in the air OR has one or more hooks landed somewhere
            {
                preservingInertia = false;
                inertiaX = 0f;
                return; //begone
            }

            float currentSpeedX = MathF.Abs(Player.velocity.X);
            float baseSpeedCap = MathF.Max(Player.maxRunSpeed, Player.accRunSpeed); //Sets the player speed as the bigger option between the two so that the actual speed can be overriden by the top one 

            if (currentSpeedX > baseSpeedCap)
            {
                if (preservingInertia == false || currentSpeedX > MathF.Abs(inertiaX))
                {
                    inertiaX = Player.velocity.X; //Preserve the biggest speed that was reached during this jump
                }

                preservingInertia = true;
                Player.runSlowdown = 0f; 
            }
            else if (preservingInertia == true)
            {
                int moveDir = 0; //What direction keys the player is pressing; -1 for A, 0 for none, 1 for D
                if (Player.controlRight)
                {
                    moveDir += 1;
                }
                if (Player.controlLeft)
                {
                    moveDir -= 1;
                }
                int launchDir = MathF.Sign(inertiaX);

                if (moveDir == -launchDir)
                {
                    preservingInertia = false;
                    inertiaX = 0f;
                }
            }
        }

        public override void PostUpdate() //Stuff that happens during air launches
        {
            if (preservingInertia == false)
            {
                return;
            }

            if (Math.Abs(Player.velocity.X) < 0.05f)
            {
                preservingInertia = false;
                inertiaX = 0f;
                return;
            }

            int moveDir = 0;
            if (Player.controlRight)
            {
                moveDir += 1;
            }
            if (Player.controlLeft)
            {
                moveDir -= 1;
            }
            int launchDir = MathF.Sign(inertiaX);
            if (moveDir != -launchDir && MathF.Abs(Player.velocity.X) < MathF.Abs(inertiaX))
            {
                Player.velocity.X = inertiaX;
            }
        }
    }
}