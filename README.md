# Gravity Runner

###### A simple Endless runner about switching gravity to travel along platforms and avoiding obstacles along the way.



##### Installation Instructions:

This game is built for Android.

1. Download the .apk file listed in the release.
2. Run from a file explorer to install the game to your Android Device





Credits Links:


Metal Door Image: https://www.magnific.com/free-vector/metal-door-sliding-gates-spaceship-hallway\_9828059.htm#fromView=keyword\&page=1\&position=0\&uuid=713447d0-f431-43c2-9a0b-21387af8aee7\&track=ais\_hybrid\&query=Space+station+textures



UI Elements from: https://free-game-assets.itch.io/free-space-shooter-game-user-interface



Player Sprite commissioned from Lowri Bajaj: lowri.bajaj@mail.bcu.ac.uk



Testing Table:

---

| Device                    | Test Case            | Expected                                                                      | Result                                                                        |Action|
|---------------------------|----------------------|-------------------------------------------------------------------------------|-------------------------------------------------------------------------------|------|
| Galaxy ZFlip 4/Android 16 | Platform test        | Platforms will begin to move across the screen once gameplay begins           | As expected                                                                   |
| Galaxy ZFlip 4/Android 16 | Spike Hazard Test    | Game Over Screen displaying on collision with spike                           | Did not bring up game over screen or destroy player                           |Attempting fix in next test "Platform Movement" branch - Passed|
| Galaxy ZFlip 4/Android 16 | GameOver Screen Test | Game over Screen displaying on collision with spike                           | Game over panel appears and game pauses, but buttons do not appear            |Attempting fix in "UI problems" issue - Passed|
| Galaxy ZFlip 4/Android 16 | Platform Material    | Test if the materials for the moving platforms display correctly or not       | Sprite images can appear, but the scale of the platforms are completely wrong |Attempting fix in "Spikes are sometimes at odd scales" issue|
| Galaxy ZFlip 4/Android 16 | ScoreSaveTest        | High score will be updated on the main menu each time a new high score is set | As expected - look into adding a notif for new high scores in future          |      |
| Galaxy ZFlip 4/Android 16 | Pause on Suspend     | Game will pause when the app is suspended on a real device                    | As expected                                                                   |      |
