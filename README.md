This is a mod for Terraria, reworking status effects and introducing a range of items to complement and interact with them. 

# How are Status Effects Different

The main issue holding this back is that status effects are very simple in the base game. It's simply a timer and an effect for a creature. There's no identity of who applied it. 

In terms of hooks for tModLoader, there are limited options in terms of status effects. 

To unlock some much needed flexibility, when status effects are applied, instead a 'marker' is attached to them. This operates similarly to javelins, which stick to a creature and apply a debuff. This is the logic that has been used. 

Now, there is an identity of who 'owns' the debuff, as well as a clearer expiration and application phase. 

## Some Issues

When a debuff is applied, I instantly remove it and apply the marker based on who just dealt damage. Now this should be ok a lot of the time, but in multiplayer could definitely cause some issues. 

Also, this spawns a projectile for each debuff. Hence, it contributes to the projectile limit. Hopefully that is not too much of an issue. 

## Further Work

Whilst the marker system works very nicely for items and coding right now, I would like to make a more fundamental change to debuffs. However, that is a much deeper dive into tModLoader and C#. 