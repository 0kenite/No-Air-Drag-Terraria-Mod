# No Air Drag
[Description copypasted from the Steam workshop page, because why would I?]

No Air Drag on Steam workshop (TModLoader): https://steamcommunity.com/sharedfiles/filedetails/?id=3859585000

By default, no matter how fast you are going, Terraria is going to constantly reset your character's speed to their maximum running speed, closing the door for prolonged bunny-hop, hook boosting and other badass transportation methods.

Now it doesn't. **"A moving Terrarian will not come to a stop unless acted upon by a force."**

This is a lightweight, 94-line long mod that prevents the game from slowing you down midair for no good reason, pretty much integrating Newton's First Law into the physics and allowing for INCREDIBLY CRACKED movement, closer to that of games on Source or Quake engine.

Basically:
Go above your basic sprinting speed by doing dashes, throwing hooks, launching yourself with slopes or whatever else, and your horizontal speed will stay the same as long as you don't touch the ground. The friction is still the same and you will slow down normally when sliding on the ground or hitting a wall.
Once you are moving, you can still steer yourself away midair with A and D, it will just be harder because there is nothing else slowing you down.
As I found out, the game will count a dash from an accessory as ongoing as long as you keep up the general speed that it starts with, which means, for example, The Shield of Cthulhu will stay in its bashing state and Tabi will keep emitting particles until you slow down.
This mod doesn't add any items, new UI or sound effects, you'll have to turn on Thé à la Menthe by yourself.

(I hope this isn't taken as a mod that disrespects the vanilla movement or implies it's boring, I just thought that this kind of change would be extremely funny AND fun to play with. It hasn't been tested too much because I am one person, but if you spot anything weird - feel free to report it.)

**The actual code of the mod is in Common/Players/MomentumPlayer.cs.**
